using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Transform player;
    private PlayerStats playerStats;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float speed = 3f;
    private CircleCollider2D circleCollider;
    private float attackRange;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackCooldown = 1f;
    private float lastAttackTime;

    void Start()
    {
        circleCollider = GetComponent<CircleCollider2D>();
        attackRange = circleCollider.radius;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerStats = p.GetComponent<PlayerStats>();
        }
    }

    void Update()
    {

        Vector2 diff = player.position - transform.position;
        float distSqr = diff.sqrMagnitude;

        if (distSqr > attackRange * attackRange)
        {
            diff.Normalize();
            transform.position += (Vector3)(diff * speed * Time.deltaTime);
            spriteRenderer.flipX = diff.x < 0;
        }
        else if (Time.time - lastAttackTime >= attackCooldown)
        {
            playerStats.TakeDamage(damage);
            lastAttackTime = Time.time;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
