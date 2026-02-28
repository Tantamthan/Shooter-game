using UnityEngine;

public class BossDashAttack : MonoBehaviour
{
    public float dashSpeed = 10f;
    public float dashDurationBase = 0.5f;
    public float cooldownBase = 3f;
    public float warningDuration = 2f;

    private float dashDurationTimer = 0f;
    private float cooldownTimer = 0f;
    private float warningTimer = 0f;
    private bool isDashing = false;
    private bool isWindingUp = false;

    private Transform player;
    private Rigidbody2D rb;
    public Collider2D hitbox;
    public GameObject warningVisual;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("Player with tag 'Player' not found!");
        }

        cooldownTimer = cooldownBase;
        if (hitbox != null)
        {
            hitbox.enabled = false;
        }
        else
        {
            Debug.LogError("Hitbox Collider2D not assigned in Inspector!");
        }

        if (warningVisual != null)
        {
            warningVisual.SetActive(false);
        }
    }

    void Update()
    {
        if (!isDashing && !isWindingUp)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f && player != null)
            {
                StartWarning();
            }
        }
        else if (isWindingUp)
        {
            warningTimer -= Time.deltaTime;
            if (warningTimer <= 0f)
            {
                StartDash();
            }
        }
        else
        {
            rb.linearVelocity = transform.right * dashSpeed;

            dashDurationTimer -= Time.deltaTime;
            if (dashDurationTimer <= 0f)
            {
                EndDash();
            }
        }
    }

    void StartWarning()
    {
        isWindingUp = true;
        warningTimer = warningDuration;

        Vector2 dir = (player.position - transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        if (warningVisual != null)
        {
            warningVisual.SetActive(true);
        }

        if (hitbox != null)
        {
            hitbox.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void StartDash()
    {
        isWindingUp = false;
        isDashing = true;
        dashDurationTimer = dashDurationBase;

        if (warningVisual != null)
        {
            warningVisual.SetActive(false);
        }

        if (hitbox != null)
        {
            hitbox.enabled = true;
        }
    }

    void EndDash()
    {
        isDashing = false;
        cooldownTimer = cooldownBase;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (hitbox != null)
        {
            hitbox.enabled = false;
        }

        if (warningVisual != null)
        {
            warningVisual.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDashing && collision.CompareTag("Player"))
        {
            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.TakeDamage(20);
            }
        }
    }
}