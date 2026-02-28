using UnityEngine;

public class Attack : StateMachineBehaviour
{
    private BossSilme stats;
    private Transform player;
    private PlayerStats playerStats;
    private float lastAttackTime;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        stats = animator.GetComponent<BossSilme>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) { 
            player = p.transform;
        playerStats = p.GetComponent<PlayerStats>(); } 

        lastAttackTime =-stats.cooldown ; // Cho phép đánh ngay khi vào state
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player == null || playerStats == null) return;
        float distance = Vector2.Distance(animator.transform.position, player.position);

        if (distance <= stats.Ranger)
        {
            // Cooldown để không đánh spam liên tục
            if (Time.time - lastAttackTime >= stats.cooldown)
            {
                playerStats.TakeDamage(stats.damage);
                lastAttackTime = Time.time;
            }
        }
        else
        {
            animator.SetBool("isAttack", false);
        }
        
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("isAttack", false);
    }
}
