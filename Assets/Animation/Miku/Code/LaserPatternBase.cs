using UnityEngine;

// Class này chịu trách nhiệm cho những thứ CHUNG NHẤT của Laze
public abstract class LaserPatternBase : AttackPatternBase
{
    [Header("Cài đặt chung cho Laze")]
    public GameObject projectilePrefab; // Mọi laze đều cần đạn
    public float bulletSpeed = 10f;     // Tốc độ đạn (nếu cần set lại)

    // Hàm hỗ trợ: Chỉ cần đưa vị trí và góc, nó lo việc Spawn
    protected void SpawnBullet(Vector3 position, Quaternion rotation)
    {
        if (PoolManager.Instance != null && projectilePrefab != null)
        {
            GameObject bullet = PoolManager.Instance.Get(projectilePrefab);
            if (bullet != null)
            {
                bullet.transform.position = position;
                bullet.transform.rotation = rotation;
                bullet.SetActive(true);

                // (Tùy chọn) Set lại tốc độ hoặc damage cho đạn nếu script đạn có hàm SetStats
                // bullet.GetComponent<BulletMove>().speed = bulletSpeed;
            }
        }
    }
}