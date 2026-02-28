using UnityEngine;

public class KnifeProjectile : MonoBehaviour
{
    [Header("Cài đặt Con Dao")]
    public float speed = 15f;      // Tốc độ bay (nhanh mới khó né)
    public float damage = 10f;     // Sát thương
    public float lifeTime = 5f;    // Tự hủy sau 5 giây nếu không trúng gì

    void Start()
    {
        // Tự hủy sau một thời gian để không làm nặng game
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Bay thẳng về phía trước theo hướng mũi dao
        // (Vì trong DioSkillSet ta đã xoay nó rồi, nên cứ đi thẳng trục Right là chuẩn)
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Nếu trúng Người Chơi
        if (other.CompareTag("Player"))
        {
            Debug.Log("Dao đâm trúng Player!");
            PlayerStats pHealth = other.GetComponent<PlayerStats>();
            if (pHealth != null)
            {
                pHealth.TakeDamage(damage); // Gọi hàm trừ máu
            }

            // Gọi hàm trừ máu của Player (Sửa lại theo script máu của bạn)
            // Ví dụ: other.GetComponent<PlayerStats>().TakeDamage(damage);

            // Xóa con dao đi
            Destroy(gameObject);
        }

        // 2. Nếu trúng Tường/Môi trường (để dao không bay xuyên tường)
        else if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}