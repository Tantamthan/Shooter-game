using UnityEngine;

public class Player : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    public SpriteRenderer spriteMap;
    public PlayerStarsData starData;
    private float speed;

    // --- CODE MỚI: Biến cho hiệu ứng nhún ---
    [Header("Animation Settings")]
    [SerializeField] private float bounceSpeed = 15f;  // Tốc độ nhún (càng cao nhún càng nhanh)
    [SerializeField] private float bounceAmount = 0.1f; // Độ biến dạng (càng cao càng méo)
    private Vector3 originalScale; // Lưu kích thước gốc
    // ----------------------------------------

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // --- CODE MỚI: Lưu kích thước gốc ban đầu ---
        originalScale = transform.localScale;
        // -------------------------------------------

        if (GameManager.Instance != null && GameManager.Instance.SelectedCharacter != null)
        {
            Sprite tex = GameManager.Instance.SelectedCharacter.Icon;
            starData = GameManager.Instance.SelectedCharacter;
            PlayerStats.Instance.LoadStatsFromData(starData);
            spriteRenderer.sprite = tex;
            if (animator != null && starData.animatorOverride != null)
            {
                animator.runtimeAnimatorController = starData.animatorOverride;
            }
            Debug.Log("Player load sprite từ Texture2D: " + GameManager.Instance.SelectedCharacter.name);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy Texture2D trong GameManager!");
        }

        // Kiểm tra null để tránh lỗi nếu không load được data
        if (starData != null) speed = starData.moveSpeed;
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector2 dir = new Vector2(x, y).normalized;

        // --- Xử lý giới hạn bản đồ (Giữ nguyên code cũ) ---
        float xplayer = spriteRenderer.bounds.size.x / 2f;
        float yplayer = spriteRenderer.bounds.size.y / 2f;

        float minX = spriteMap.bounds.min.x + xplayer;
        float maxX = spriteMap.bounds.max.x - xplayer;
        float minY = spriteMap.bounds.min.y + yplayer;
        float maxY = spriteMap.bounds.max.y - yplayer;

        Vector3 newpos = transform.position + (Vector3)(dir * speed * Time.deltaTime);
        newpos.x = Mathf.Clamp(newpos.x, minX, maxX);
        newpos.y = Mathf.Clamp(newpos.y, minY, maxY);
        transform.position = newpos;

        // --- Xử lý hướng mặt (Giữ nguyên) ---
        if (dir.x != 0)
        {
            spriteRenderer.flipX = dir.x < 0;
        }

        // --- CODE MỚI: Xử lý hiệu ứng Nhún (Bounce) ---
        HandleBouncing(dir);
    }

    // Hàm riêng để xử lý nhún cho gọn
    private void HandleBouncing(Vector2 dir)
    {
        // Kiểm tra xem nhân vật có đang di chuyển không
        if (dir.magnitude > 0)
        {
            // Tính toán độ biến dạng dựa trên thời gian (hàm Sin)
            // Khi sin = 1: Scale X tăng, Y giảm (bẹt xuống)
            // Khi sin = -1: Scale X giảm, Y tăng (cao lên)
            float squeeze = Mathf.Sin(Time.time * bounceSpeed) * bounceAmount;

            // Áp dụng scale mới dựa trên scale gốc
            transform.localScale = new Vector3(
                originalScale.x + squeeze,  // Trục X phình ra/thu vào
                originalScale.y - squeeze,  // Trục Y ngược lại với X để giữ thể tích
                originalScale.z
            );
        }
        else
        {
            // Khi đứng yên: Trở về scale gốc từ từ (Lerp) cho mượt
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * 10f);
        }
    }
}