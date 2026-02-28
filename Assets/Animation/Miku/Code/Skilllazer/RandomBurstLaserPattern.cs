using UnityEngine;

public class RandomBurstLaserPattern : AttackPatternBase
{
    [Header("C?u hình ??n")]
    public GameObject bulletPrefab; // Kéo ??n Laser ho?c Wave vào ?ây
    public int bulletCount = 20;    // S? l??ng ??n b?n ra 1 lúc

    [Header("C?u hình T?c ?? (T?o hi?u ?ng n?)")]
    public bool randomizeSpeed = true; // Có mu?n ??n bay nhanh ch?m khác nhau không?
    public float minSpeed = 5f;
    public float maxSpeed = 12f;

    [Header("C?u hình Góc")]
    public float rotationOffset = -90f; // Ch?nh l?i n?u hình ?nh ??n b? l?ch

    public override void ExecuteAttack(Transform spawnPoint, Transform target)
    {
        for (int i = 0; i < bulletCount; i++)
        {
            // 1. Random góc b?t k? t? 0 ??n 360 ??
            float randomAngle = Random.Range(0f, 360f);

            // 2. T?o góc xoay (C?ng thêm offset ?? ch?nh h??ng m?i nh?n)
            Quaternion rotation = Quaternion.Euler(0, 0, randomAngle + rotationOffset);

            // 3. L?y ??n t? Pool
            if (PoolManager.Instance != null)
            {
                GameObject bullet = PoolManager.Instance.Get(bulletPrefab);
                if (bullet != null)
                {
                    bullet.transform.position = spawnPoint.position;
                    bullet.transform.rotation = rotation;
                    bullet.SetActive(true);

                    // --- X? LÝ T?C ?? NG?U NHIÊN ---
                    if (randomizeSpeed)
                    {
                        // Th? l?y script BulletMove (??n th??ng)
                        BulletMove moveScript = bullet.GetComponent<BulletMove>();
                        if (moveScript != null)
                        {
                            moveScript.speed = Random.Range(minSpeed, maxSpeed);
                        }

                        // Ho?c th? l?y script WaveBullet (??n sóng) n?u b?n dùng ??n sóng
                        WaveBullet waveScript = bullet.GetComponent<WaveBullet>();
                        if (waveScript != null)
                        {
                            waveScript.moveSpeed = Random.Range(minSpeed, maxSpeed);
                        }
                    }
                }
            }
        }

        Debug.Log($"Miku x? skill: {skillName} (Random Burst)");
        ResetCooldown();
    }
}