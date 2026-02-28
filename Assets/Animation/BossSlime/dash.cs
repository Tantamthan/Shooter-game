using UnityEngine;

public class Dash : StateMachineBehaviour
{
    BossSilme stats;
    Rigidbody2D rb;
    Vector2 dashDir;
    float timer;
    Transform player;
    bool hasHitPlayer = false;
    private PlayerStats playerStats;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        stats = animator.GetComponent<BossSilme>();
        rb = animator.GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody2D not found on " + animator.name);
            animator.SetTrigger("EndDash");
            return;
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        timer = 0;
        hasHitPlayer = false;

        // Dùng hướng đã được tính từ DashPrepare
        dashDir = stats.cachedDashDirection;

        // SET COOLDOWN NGAY KHI BẮT ĐẦU DASH (backup solution)
        if (stats != null)
        {
            stats.lastDashTime = Time.time;
        }

        Debug.Log("Dash started at " + Time.time + ", cooldown set");
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (rb == null || hasHitPlayer) return;

        // Kiểm tra va chạm với player
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(animator.transform.position, player.position);
            if (distanceToPlayer <= stats.dashHitRange)
            {
                hasHitPlayer = true;

                // Gây damage cho player
                playerStats = player.GetComponent<PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(stats.damage);
                }

                Debug.Log("Hit player! Ending dash.");
                animator.SetTrigger("EndDash");
                return;
            }
        }

        rb.linearVelocity = dashDir * stats.dashSpeed;
        timer += Time.deltaTime;

        if (timer >= stats.dashDuration)
        {
            Debug.Log("Dash duration ended at " + Time.time);
            animator.SetTrigger("EndDash");
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        // QUAN TRỌNG: Set cooldown
        if (stats != null)
        {
            stats.lastDashTime = Time.time;
            Debug.Log("Dash cooldown set. Next dash available at: " + (Time.time + stats.dashCooldown));
        }

        // Reset trigger để tránh loop
        animator.ResetTrigger("Dash");
        animator.ResetTrigger("EndDash");
    }
}
