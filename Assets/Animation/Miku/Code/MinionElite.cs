using UnityEngine;
using UnityEngine.UI;

public class MinionElite : MonoBehaviour
{
    [Header("Chỉ số cơ bản")]
    public float maxHealth = 50f;
    public float moveSpeed = 4f;

    [Header("UI")]
    public Slider healthBarSlider;

    private float currentHealth;
    private Transform playerTarget;
    


    void OnEnable()

    {
        // 1. Reset máu về đầy
        currentHealth = maxHealth;

        GameManager.addEnemy(gameObject);
        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = currentHealth;
        }

        // 2. Tìm lại người chơi (đề phòng người chơi chết rồi hồi sinh là object khác)
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }
    }

    void Update()
    {
        // Logic di chuyển giữ nguyên
        if (playerTarget != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, playerTarget.position, moveSpeed * Time.deltaTime);

            // Xoay mặt
            Vector3 dir = playerTarget.position - transform.position;
            if (dir.x > 0) transform.localScale = new Vector3(-1, 1, 1);
            else transform.localScale = new Vector3(1, 1, 1);
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (healthBarSlider != null)
        {
            healthBarSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        GameManager.delEnemy(gameObject);
        // --- SỬA Ở ĐÂY: Trả về Pool thay vì Destroy ---
        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.Despawn(gameObject);
        }
        else
        {
            
            gameObject.SetActive(false);
        }
    }

    // Logic OnTriggerEnter2D giữ nguyên...
}