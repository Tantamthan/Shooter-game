using UnityEngine;

public class FanLaserPattern : LaserPatternBase // Kế thừa từ LaserPatternBase
{
    [Header("Cấu hình Hình Quạt")]
    public int bulletCount = 5;
    public float spreadAngle = 45f;
    public float rotationOffset = -90f;

    public override void ExecuteAttack(Transform spawnPoint, Transform target)
    {
        if (target == null) return;

        // Logic tính toán góc (như cũ)
        Vector3 dir = target.position - spawnPoint.position;
        float baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        baseAngle += rotationOffset;

        float startAngle = baseAngle - (spreadAngle / 2);
        float step = (bulletCount > 1) ? spreadAngle / (bulletCount - 1) : 0;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startAngle + (step * i);
            // GỌI HÀM CỦA LỚP CHA ĐỂ BẮN
            SpawnBullet(spawnPoint.position, Quaternion.Euler(0, 0, angle));
        }

        ResetCooldown();
    }
}