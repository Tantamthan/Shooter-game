using UnityEngine;

public class MoveEnemy : StateMachineBehaviour
{
    private Transform player;
    public BossSilme stats;
    private SpriteRenderer spriteRenderer;
    private float stopRange;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        stats = animator.GetComponent<BossSilme>();
        spriteRenderer = animator.GetComponent<SpriteRenderer>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }
        stopRange = stats.Ranger;

        // QUAN TRỌNG: Reset tất cả triggers
        animator.ResetTrigger("Dash");
        animator.ResetTrigger("EndDash");
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player == null) return;

        Vector2 currentPos = animator.transform.position;
        Vector2 targetPos = player.position;
        float distance = Vector2.Distance(currentPos, targetPos);

        // Kiểm tra cooldown
        float timeSinceLastDash = Time.time - stats.lastDashTime;
        bool canDash = timeSinceLastDash >= stats.dashCooldown;

        // Dùng biến dashTriggerRange từ EnemyStats
        if (distance <= stats.dashTriggerRange && canDash)
        {
            Debug.Log($"Triggering dash. Distance: {distance}, Time since last: {timeSinceLastDash}");
            animator.SetTrigger("Dash");
            return; // QUAN TRỌNG: return để không chạy code di chuyển
        }

        if (distance > stopRange)
        {
            Vector2 newPos = Vector2.MoveTowards(currentPos, targetPos, stats.moveSpeed * Time.deltaTime);
            animator.transform.position = newPos;

            if (spriteRenderer != null)
                spriteRenderer.flipX = (targetPos.x - currentPos.x) < 0;

            animator.SetBool("isAttack", false);
        }
        else
        {
            animator.SetBool("isAttack", true);
        }
    }
}