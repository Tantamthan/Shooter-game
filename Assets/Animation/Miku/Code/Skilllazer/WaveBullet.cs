using UnityEngine;

public class WaveBullet : MonoBehaviour
{
    [Header("Cấu hình Sóng")]
    public float moveSpeed = 10f;
    public float waveAmplitude = 1f; // Độ rộng sóng (biên độ)
    public float waveFrequency = 10f; // Độ gắt sóng (tần số)

    private float timeAlive = 0f;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    // Dùng OnEnable vì bạn xài PoolManager (tái sử dụng đạn)
    void OnEnable()
    {
        timeAlive = 0f;
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
    }

    void Update()
    {
        timeAlive += Time.deltaTime;

        // Bay theo hướng rotation ban đầu
        Vector3 forwardMovement = Vector3.up * moveSpeed * timeAlive;  // ← Đổi thành Vector3.up
        float waveOffset = Mathf.Sin(timeAlive * waveFrequency) * waveAmplitude;
        Vector3 waveMovement = Vector3.right * waveOffset;  // ← Sóng ngang

        // Áp dụng rotation để đạn bay đúng hướng
        transform.position = spawnPosition + spawnRotation * (forwardMovement + waveMovement);

        if (timeAlive > 5f)
        {
            Despawn();
        }
    }

    void Despawn()
    {
        if (PoolManager.Instance != null) PoolManager.Instance.Despawn(gameObject);
        else gameObject.SetActive(false);
    }
}