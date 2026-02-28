using UnityEngine;
using System.Collections;

public class RingExpansionPattern : AttackPatternBase
{
    [Header("Cấu hình Đạn")]
    public GameObject bulletPrefab;
    public int ringsCount = 3;       // Số vòng muốn bắn
    public int bulletsPerRing = 12;  // Số đạn mỗi vòng
    public float ringDelay = 0.2f;   // Thời gian nghỉ giữa các vòng

    [Header("Cấu hình Tốc độ & Góc")]
    public float bulletSpeed = 5f;   // Tốc độ bay
    public float rotationOffset = -90f; // QUAN TRỌNG: Chỉnh cái này để sửa hướng mũi tên

    public override void ExecuteAttack(Transform spawnPoint, Transform target)
    {
        StartCoroutine(SpawnRings(spawnPoint));
    }

    IEnumerator SpawnRings(Transform spawnPoint)
    {
        for (int ring = 0; ring < ringsCount; ring++)
        {
            float angleStep = 360f / bulletsPerRing;

            // Mỗi vòng xoay lệch đi một chút để các vòng so le nhau (nhìn đẹp hơn)
            // Hoặc giữ nguyên "ring * 15f" như ý bạn
            float currentOffset = ring * 15f;

            for (int i = 0; i < bulletsPerRing; i++)
            {
                // 1. Tính góc bắn
                float angle = (angleStep * i) + currentOffset;

                // 2. Tạo góc xoay (Cộng thêm rotationOffset để chỉnh hướng mũi nhọn)
                Quaternion rotation = Quaternion.Euler(0, 0, angle + rotationOffset);

                // 3. Lấy đạn từ Pool
                if (PoolManager.Instance != null)
                {
                    GameObject bullet = PoolManager.Instance.Get(bulletPrefab);
                    if (bullet != null)
                    {
                        bullet.transform.position = spawnPoint.position;
                        bullet.transform.rotation = rotation;
                        bullet.SetActive(true);

                        // --- CẬP NHẬT TỐC ĐỘ (Thay vì dùng Rigidbody) ---

                        // Kiểm tra xem đạn dùng script nào thì set tốc độ cho script đó
                        BulletMove moveScript = bullet.GetComponent<BulletMove>();
                        if (moveScript != null)
                        {
                            moveScript.speed = bulletSpeed;
                        }

                        // Nếu lỡ bạn dùng đạn sóng (WaveBullet)
                        WaveBullet waveScript = bullet.GetComponent<WaveBullet>();
                        if (waveScript != null)
                        {
                            waveScript.moveSpeed = bulletSpeed;
                        }
                    }
                }
            }

            // Đợi trước khi bắn vòng tiếp theo
            yield return new WaitForSeconds(ringDelay);
        }

        Debug.Log($"Miku bắn Ring Expansion: {skillName}");
        ResetCooldown();
    }
}