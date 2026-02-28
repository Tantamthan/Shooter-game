using UnityEngine;
using System.Collections;

public class DioSkillSet : MonoBehaviour
{
    [Header("Cấu hình Ném Dao (Hình Quạt)")]
    public GameObject knifePrefab;
    public Transform firePoint;
    public int knifeCount = 5;
    public float spreadAngle = 60f;

    [Header("Cấu hình Ném Dao (Vòng Tròn)")]
    public int circleKnifeCount = 12; // Số lượng dao ném ra vòng tròn (Ví dụ: 12 cái)

    [Header("Cấu hình Đấm (Muda Punch)")]
    public Transform punchPoint;
    public float punchRange = 1.5f;
    public float punchDamage = 20f;
    public LayerMask playerLayer;

    [Header("Cấu hình Animator")]
    public Animator animator;

    // --- CHIÊU 1: NÉM HÌNH QUẠT (Cũ) ---
    public void PerformThrowKnives()
    {
        StartCoroutine(ThrowKnivesRoutine());
    }

    private IEnumerator ThrowKnivesRoutine()
    {
        if (animator) { animator.SetBool("Run", false); animator.SetTrigger("Throw"); }
        yield return new WaitForSeconds(0.3f);

        if (knifePrefab && firePoint)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                Vector2 dir = (p.transform.position - firePoint.position).normalized;
                float baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                float startAngle = baseAngle - spreadAngle / 2f;
                float step = spreadAngle / (knifeCount - 1);

                for (int i = 0; i < knifeCount; i++)
                {
                    float ang = startAngle + step * i;
                    // Giữ nguyên -90 để dao quay đúng hướng
                    Instantiate(knifePrefab, firePoint.position, Quaternion.Euler(0, 0, ang - 90));
                }
            }
        }
    }

    // --- CHIÊU 2: ĐẤM (Cũ) ---
    public void PerformMudaPunch()
    {
        StartCoroutine(MudaPunchRoutine());
    }

    private IEnumerator MudaPunchRoutine()
    {
        if (animator) { animator.SetBool("Run", false); animator.SetTrigger("Attack"); }
        yield return new WaitForSeconds(0.2f);

        Collider2D hitPlayer = Physics2D.OverlapCircle(punchPoint.position, punchRange, playerLayer);
        if (hitPlayer != null)
        {
            PlayerStats pHealth = hitPlayer.GetComponent<PlayerStats>();
            if (pHealth != null)
            {
                pHealth.TakeDamage(punchDamage);
            }
            Debug.Log("Đấm trúng mồm Player!");
            // hitPlayer.GetComponent<PlayerHealth>().TakeDamage(punchDamage);
        }
    }

    // --- CHIÊU 3: NÉM VÒNG TRÒN (MỚI THÊM) ---
    public void PerformCircleAttack()
    {
        StartCoroutine(CircleAttackRoutine());
    }

    private IEnumerator CircleAttackRoutine()
    {
        // 1. Chạy Animation Ném
        if (animator)
        {
            animator.SetBool("Run", false);
            animator.SetTrigger("Throw"); // Dùng chung animation ném với chiêu 1
        }

        // 2. Chờ vung tay
        yield return new WaitForSeconds(0.3f);

        if (knifePrefab && firePoint)
        {
            // 3. Tính toán góc 360 độ
            // Lấy 360 chia cho số lượng dao để ra khoảng cách góc giữa các dao
            float angleStep = 360f / circleKnifeCount;

            for (int i = 0; i < circleKnifeCount; i++)
            {
                // Góc hiện tại = bước nhảy * số thứ tự
                float currentAngle = i * angleStep;

                // Vẫn phải -90 độ vì sprite gốc của bạn hướng lên
                Quaternion rotation = Quaternion.Euler(0, 0, currentAngle - 90);

                Instantiate(knifePrefab, firePoint.position, rotation);
            }
        }
    }
    public void PerformSpiralAttack()
    {
        StartCoroutine(SpiralAttackRoutine());
    }

    private IEnumerator SpiralAttackRoutine()
    {
        // 1. Chạy Animation Ném (giống các chiêu ném khác)
        if (animator)
        {
            animator.SetBool("Run", false);
            animator.SetTrigger("Throw");
        }

        // 2. Bắn liên thanh (20 con dao)
        int totalKnives = 20;
        float angleStep = 15f; // Mỗi con dao lệch nhau 15 độ

        // Biến này để tính góc xoay vòng
        float currentRotation = 0f;

        for (int i = 0; i < totalKnives; i++)
        {
            if (knifePrefab && firePoint)
            {
                // Tính góc: Cứ mỗi con dao thì góc tăng thêm 15 độ
                currentRotation += angleStep;

                // Trừ 90 độ để mũi dao hướng ra ngoài (theo fix cũ của bạn)
                Quaternion rotation = Quaternion.Euler(0, 0, currentRotation - 90);

                Instantiate(knifePrefab, firePoint.position, rotation);
            }

            // Chờ 0.05 giây rồi mới bắn con tiếp theo (Tạch... tạch... tạch...)
            yield return new WaitForSeconds(0.05f);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (punchPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(punchPoint.position, punchRange);
    }
    public void PerformTeleportAttack()
    {
        StartCoroutine(TeleportRoutine());
    }

    private IEnumerator TeleportRoutine()
    {
        // 1. Hiệu ứng biến mất
        // Tạm thời ta tắt SpriteRenderer để làm tàng hình
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Collider2D col = GetComponent<Collider2D>(); // Tắt luôn va chạm để không bị bắn lúc tàng hình

        if (sr) sr.enabled = false;
        if (col) col.enabled = false;

        // Có thể thêm âm thanh "Vút" ở đây

        // 2. Chờ 0.5 giây (Thời gian biến mất)
        yield return new WaitForSeconds(0.5f);

        // 3. Tính vị trí mới (Sau lưng hoặc bên cạnh Player)
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            // Random một vị trí xung quanh player trong bán kính 2m
            Vector2 randomPos = Random.insideUnitCircle.normalized * 2f;
            Vector2 teleportPos = (Vector2)p.transform.position + randomPos;

            // Dịch chuyển Boss tới đó
            transform.position = teleportPos;
        }

        // 4. Xuất hiện trở lại
        if (sr) sr.enabled = true;
        if (col) col.enabled = true;

        // 5. Đánh úp ngay lập tức! (Ném quạt)
        // Gọi lại chiêu ném dao cũ nhưng không cần chờ animation lâu
        StartCoroutine(ThrowKnivesRoutine());
    }
    public void PerformTrapAttack()
    {
        StartCoroutine(TrapAttackRoutine());
    }

    private IEnumerator TrapAttackRoutine()
    {
        // 1. Chạy Animation (Chỉ giơ tay lên ra lệnh)
        if (animator)
        {
            animator.SetBool("Run", false);
            animator.SetTrigger("Throw");
        }

        // 2. Tìm vị trí Player hiện tại
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            Vector2 playerPos = p.transform.position;
            int trapCount = 8; // Số lượng dao bao vây (8 cái)
            float radius = 3.5f; // Bán kính vòng vây (cách người chơi 3.5m)
            float angleStep = 360f / trapCount;

            // 3. Sinh ra dao xung quanh Player
            for (int i = 0; i < trapCount; i++)
            {
                if (knifePrefab)
                {
                    // Tính góc của con dao trên vòng tròn
                    float angle = i * angleStep;

                    // Tính tọa độ sinh ra (Công thức hình tròn: x = cos, y = sin)
                    float x = playerPos.x + Mathf.Cos(angle * Mathf.Deg2Rad) * radius;
                    float y = playerPos.y + Mathf.Sin(angle * Mathf.Deg2Rad) * radius;
                    Vector2 spawnPos = new Vector2(x, y);

                    // Tính hướng xoay: Mũi dao phải hướng VÀO TRONG (về phía Player)
                    // Hướng từ Dao -> Player
                    Vector2 direction = (playerPos - spawnPos).normalized;
                    float rotAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                    // Trừ 90 độ (theo quy tắc sprite cũ của bạn)
                    Quaternion rotation = Quaternion.Euler(0, 0, rotAngle - 90);

                    // Tạo dao
                    Instantiate(knifePrefab, spawnPos, rotation);
                }
            }
        }

        yield return null;
    }
}