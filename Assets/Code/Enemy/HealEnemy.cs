using UnityEngine;

public class HealEnemy : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    public GameObject tien;
    public PoolManager pool;

    private bool barShown = false; // kiểm tra bar đã hiển thị chưa
    [Header("Audio")]
    public AudioClip hitSound;
    private FlashEffect flashEffect;
    private void Awake()
    {

        flashEffect = GetComponent<FlashEffect>();
    }
    private void Start()
    {
        pool = PoolManager.Instance;



    }

    void OnEnable()
    {
        ResetHealth(); // mỗi lần spawn lại thì reset máu
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (SoundManager.Instance != null && hitSound != null)
        {
            SoundManager.Instance.PlayRandomPitch(hitSound);
        }
        if (flashEffect != null)
        {
            flashEffect.Flash();
        }
        Debug.Log("quái bị đánh nhận: " + amount);

        if (currentHealth <= 0)
            Die();
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;

        // Ẩn bar khi spawn lại

        barShown = false;
    }

    private void Die()
    {
        // Rơi coin
        GameObject coin = PoolManager.Instance.Get(tien);
        coin.transform.position = transform.position;
        GameManager.addCoin(coin);

        GameManager.delEnemy(gameObject);

        // Tái chế quái
        PoolManager.Instance.Despawn(gameObject);
    }
}
