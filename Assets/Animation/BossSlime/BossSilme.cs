using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BossSilme : MonoBehaviour
{
    [Header("Basic Stats")]
    public float maxHealth = 50f;
    public float moveSpeed = 2f;
    public float damage = 10f;
    public float Ranger = 1.5f;
    public float cooldown = 1f;

    [Header("Skill / Extra Damage")]
    public float skillDamage = 20f;
    public float critChance = 0f;
    public float critMultiplier = 2f;

    [Header("Ranged Attack")]
    public GameObject laserPrefab;
    public Transform firePoint;

    [Header("Defense")]
    public float armor = 0f;

    [Header("Dash Settings")]
    public float dashSpeed = 10f;
    public float dashDuration = 0.5f;
    public float dashCooldown = 3f;
    public float dashTriggerRange = 10f;
    public float dashHitRange = 0.8f;
    public GameObject dashWarningPrefab;
    public float warningLength = 5f;

    // Dash runtime
    [HideInInspector] public Vector2 cachedDashDirection;
    [HideInInspector] public float lastDashTime = -999f;

    private float currentHealth;
    private Animator animator;
    private bool isDead = false;
    //public HealthBar healthBar;
    public GameObject tien;
    public PoolManager pool;



    void Start()
    {
        currentHealth = maxHealth;
        lastDashTime = -999f;
        GameManager.addEnemy(gameObject);
        animator = GetComponent<Animator>();
        //healthBar.SetHealthPercent(1);
        //healthBar.minValue = 0f;
        //healthBar.maxValue = 1f;
        pool = PoolManager.Instance;

    }

    void Update()
    {
        //healthBar.value = currentHealth / maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        //healthBar.SetHealthPercent(currentHealth / maxHealth);
        if (currentHealth <= 0)
        {
            StartCoroutine(DieCoroutine());
        }

    }
    private bool barShown = false;
    public void OnEnable()
    {
        currentHealth = maxHealth;

        // Ẩn bar khi spawn lại
        isDead = false;
        //healthBar.SetHealthPercent(1);

        barShown = false;
    }
    private IEnumerator DieCoroutine()
    {
        isDead = true;
        moveSpeed = 0;
        Debug.Log("Chetcccc");
        animator.SetTrigger("Die");
        yield return new WaitForSeconds(1f);
        GameObject coin = PoolManager.Instance.Get(tien);
        coin.transform.position = transform.position;
        GameManager.addCoin(coin);
        PoolManager.Instance.Despawn(gameObject);
        GameManager.delEnemy(gameObject);

        // Tái chế quái
    
       // chờ animation chết

    }
}
