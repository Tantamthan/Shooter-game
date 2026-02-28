using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f; 
    private float timer;

 
    void OnEnable()
    {
        timer = 0f; 
    }

    void Update()
    {
        // 1. Di chuyển
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        // 2. Đếm giờ
        timer += Time.deltaTime; 

     
        if (timer > lifeTime)
        {
            if (PoolManager.Instance != null)
            {
                PoolManager.Instance.Despawn(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}