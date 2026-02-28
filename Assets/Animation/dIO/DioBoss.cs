using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class DioBoss : MonoBehaviour
{
    [Header("Chỉ số cơ bản")]
    public float maxHealth = 500f;
    public float moveSpeed = 3.5f;
    public float attackCooldown = 2f;
    public float damage = 20f;

    [Header("Khoảng cách kích hoạt chiêu")]
    public float meleeRange = 2.0f;

    [Header("Kết nối Module")]
    public DioSkillSet skillSet;
    public GameObject tienPrefab;

    [Header("ÂM THANH (MỚI)")]
    public AudioClip bossMusic; // Kéo file nhạc vào đây
    private AudioSource audioSource; // Cái loa

    [Header("Cấu hình Lướt (Dash)")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.4f;
    public float dashCooldown = 5f;
    public float dashTriggerRange = 8f;
    public float dashHitRange = 1.0f;
    public GameObject dashWarningPrefab;
    public float warningLength = 5f;

    [HideInInspector] public Vector2 cachedDashDirection;
    [HideInInspector] public float lastDashTime = -999f;

    private float currentHealth;
    private float nextAttackTime = 0f;
    private bool isDead = false;
    private bool isAttacking = false;

    private Rigidbody2D rb;
    private Transform player;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    [Header("Giao Diện (UI)")]
    public Slider healthBar; // <-- Kéo cái Slider bạn vừa tạo vào đây
    public bool isWorldSpaceUI = true; //

    void Awake()
    {
        // Lấy hoặc tự thêm AudioSource nếu chưa có
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        GameManager.addEnemy(gameObject);
        if (skillSet == null) skillSet = GetComponent<DioSkillSet>();

        // Cài đặt Âm thanh
        SetupMusic();
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    // Dùng OnEnable để mỗi lần Boss sinh ra (từ Pool) đều chạy lại nhạc
    void OnEnable()
    {
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }
        isDead = false;
        isAttacking = false;
        moveSpeed = 3.5f; // Reset tốc độ
        SetupMusic();     // Bật nhạc
    }

    void SetupMusic()
    {
        if (audioSource != null && bossMusic != null)
        {
            audioSource.clip = bossMusic;
            audioSource.loop = true; // Nhạc lặp lại liên tục
            audioSource.spatialBlend = 0f; // 0 = Nhạc 2D (Nghe rõ toàn map), 1 = 3D (Gần mới nghe)
            audioSource.volume = 0.8f; // Âm lượng (0.0 đến 1.0)
            audioSource.Play();
        }
    }

    void FixedUpdate()
    {
        if (isDead || player == null) return;
        if (isAttacking) return;

        float distance = Vector2.Distance(transform.position, player.position);
        if (isWorldSpaceUI && healthBar != null)
        {
            // Nếu Boss quay mặt sang trái (FlipX = true)
            if (spriteRenderer.flipX)
            {
                // Lật ngược lại thanh máu để nó nhìn xuôi
                healthBar.transform.localScale = new Vector3(-1, 1, 1);
            }
            else
            {
                healthBar.transform.localScale = new Vector3(1, 1, 1);
            }
        }

        if (Time.time >= nextAttackTime)
        {
            if (distance <= meleeRange)
            {
                StartCoroutine(HandleAttack(true));
            }
            else
            {
                if (Time.time >= lastDashTime + dashCooldown && distance <= dashTriggerRange && distance > 3f)
                {
                    StartCoroutine(PerformDash());
                }
                else
                {
                    StartCoroutine(HandleAttack(false));
                }
            }
        }
        else
        {
            MoveToPlayer();
        }
    }

    IEnumerator PerformDash()
    {
        isAttacking = true;
        lastDashTime = Time.time;

        if (animator)
        {
            animator.SetBool("Run", false);
            animator.SetTrigger("DashPrepare");
        }

        yield return new WaitForSeconds(0.5f + dashDuration + 0.1f);

        isAttacking = false;
        nextAttackTime = Time.time + 1f;
    }

    IEnumerator HandleAttack(bool isMelee)
    {
        isAttacking = true;

        if (isMelee)
        {
            skillSet.PerformMudaPunch();
            yield return new WaitForSeconds(0.8f);
        }
        else
        {
            int randomSkill = Random.Range(0, 5);

            if (randomSkill == 0) { skillSet.PerformThrowKnives(); yield return new WaitForSeconds(1.0f); }
            else if (randomSkill == 1) { skillSet.PerformCircleAttack(); yield return new WaitForSeconds(1.5f); }
            else if (randomSkill == 2) { skillSet.PerformSpiralAttack(); yield return new WaitForSeconds(2.0f); }
            else if (randomSkill == 3) { skillSet.PerformTeleportAttack(); yield return new WaitForSeconds(1.0f); }
            else { skillSet.PerformTrapAttack(); yield return new WaitForSeconds(1.5f); }
        }

        nextAttackTime = Time.time + attackCooldown;
        isAttacking = false;
    }

    void MoveToPlayer()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > 0.5f)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            Vector2 targetPos = rb.position + direction * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(targetPos);

            if (direction.x < 0) spriteRenderer.flipX = true;
            else spriteRenderer.flipX = false;

            if (animator) animator.SetBool("Run", true);
        }
        else
        {
            if (animator) animator.SetBool("Run", false);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        Debug.Log("ccccc");
        // Trừ máu 1 lần duy nhất
        currentHealth -= amount;

        // Cập nhật thanh máu
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        // Kiểm tra chết
        if (currentHealth <= 0)
        {
            StartCoroutine(DieCoroutine());
        }
    }

    private IEnumerator DieCoroutine()
    {
        isDead = true; moveSpeed = 0;

        // Tắt nhạc từ từ hoặc tắt luôn khi chết
        if (audioSource != null) audioSource.Stop();

        if (animator) animator.SetTrigger("Die");
        yield return new WaitForSeconds(1f);

        if (tienPrefab != null)
        {
            GameObject coin = PoolManager.Instance.Get(tienPrefab);
            coin.transform.position = transform.position;
            GameManager.addCoin(coin);
        }
        GameManager.delEnemy(gameObject);

        PoolManager.Instance.Despawn(gameObject);
        ManegerWave.Victory();
    }
}