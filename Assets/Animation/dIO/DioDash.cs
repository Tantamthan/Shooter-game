using UnityEngine;

public class DioDash : StateMachineBehaviour
{
    DioBoss stats; // Đổi thành DioBoss
    Rigidbody2D rb;
    Vector2 dashDir;
    float timer;
    Transform player;
    bool hasHitPlayer = false;
    // PlayerStats playerStats; // Nếu bạn có script PlayerStats thì mở ra
    private PlayerStats playerStats;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        stats = animator.GetComponent<DioBoss>();
        rb = animator.GetComponent<Rigidbody2D>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        timer = 0;
        hasHitPlayer = false;

        // Lấy hướng đã tính toán từ bước Prepare
        dashDir = stats.cachedDashDirection;

        // Cập nhật thời gian Dash lần cuối
        stats.lastDashTime = Time.time;
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (rb == null) return;

        // 1. Logic va chạm gây sát thương
        if (!hasHitPlayer && player != null)
        {
            float distanceToPlayer = Vector2.Distance(animator.transform.position, player.position);
            if (distanceToPlayer <= stats.dashHitRange)
            {
                hasHitPlayer = true;
                playerStats = player.GetComponent<PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(stats.damage);
                }

                // Gây damage (Gọi hàm TakeDamage của Player ở đây)
                // if (player.GetComponent<PlayerStats>()) 
                //     player.GetComponent<PlayerStats>().TakeDamage(stats.damage);

                Debug.Log("DIO HÚC TRÚNG PLAYER!");

                // Trúng thì dừng Dash ngay
                animator.SetTrigger("EndDash");
                return;
            }
        }

        // 2. Di chuyển vật lý (Lao đi)
        // Lưu ý: Unity 6 dùng linearVelocity, Unity cũ dùng velocity
        rb.linearVelocity = dashDir * stats.dashSpeed;

        timer += Time.deltaTime;

        if (timer >= stats.dashDuration)
        {
            animator.SetTrigger("EndDash");
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (rb != null) rb.linearVelocity = Vector2.zero; // Dừng lại hẳn

     
        animator.ResetTrigger("Dash");
        animator.ResetTrigger("EndDash");
 
    }
}