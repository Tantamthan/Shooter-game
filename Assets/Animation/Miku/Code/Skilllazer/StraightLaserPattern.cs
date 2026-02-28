using UnityEngine;

public class StraightLaserPattern : LaserPatternBase // Kế thừa từ LaserPatternBase để dùng Object Pool
{
    [Header("Cấu hình Bắn Thẳng")]
    public int numberOfBullets = 5;
    public float spreadAngle = 45f;
    public float rotationOffset = -90f; // Chỉnh nếu hình ảnh đạn bị lệch

    public override void ExecuteAttack(Transform spawnPoint, Transform target)
    {
        // Kiểm tra an toàn: Nếu không có target thì không bắn để tránh lỗi
        if (target == null) return;

        // Tính góc hướng về Player
        Vector3 direction = target.position - spawnPoint.position;
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        baseAngle += rotationOffset;

        float startAngle = baseAngle - (spreadAngle / 2);
        float angleStep = (numberOfBullets > 1) ? spreadAngle / (numberOfBullets - 1) : 0;

        for (int i = 0; i < numberOfBullets; i++)
        {
            float currentAngle = startAngle + (angleStep * i);
            // SỬ DỤNG SpawnBullet() TỪ LaserPatternBase (dùng Object Pool)
            SpawnBullet(spawnPoint.position, Quaternion.Euler(0, 0, currentAngle));
        }

        Debug.Log($"Miku bắn skill: {skillName}");
        ResetCooldown();
    }
}