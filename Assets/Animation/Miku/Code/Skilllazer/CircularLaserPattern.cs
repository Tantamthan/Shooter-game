using UnityEngine;

public class CircularLaserPattern : LaserPatternBase // Cũng kế thừa từ LaserPatternBase
{
    [Header("Cấu hình Hình Tròn")]
    public int bulletCount = 12; // Bắn 12 viên vòng quanh

    public override void ExecuteAttack(Transform spawnPoint, Transform target)
    {
        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = angleStep * i;
            // GỌI HÀM CỦA LỚP CHA
            SpawnBullet(spawnPoint.position, Quaternion.Euler(0, 0, angle));
        }

        Debug.Log("Miku: Bắn tỏa tròn!");
        ResetCooldown();
    }
}