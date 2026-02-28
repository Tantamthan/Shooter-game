using UnityEngine;
using System.Collections; // Cần dòng này để dùng Coroutine

public class AdvancedWavePattern : AttackPatternBase
{
    [Header("Cấu hình Đạn")]
    public GameObject waveBulletPrefab; // Prefab gắn script WaveBullet

    [Header("Cấu hình Kiểu Bắn")]
    public int bulletCount = 5;      // Tổng số đạn muốn bắn
    public float spreadAngle = 45f;  // Góc tỏa (Độ rộng của chùm đạn)

    [Tooltip("Thời gian nghỉ giữa các viên đạn. Để 0 nếu muốn bắn chùm (Shotgun). Để 0.1 trở lên nếu muốn bắn liên thanh.")]
    public float timeBetweenBullets = 0f;

    [Header("Chỉnh sửa góc")]
    public float rotationOffset = -90f; // Chỉnh -90 hoặc 0 tùy hình vẽ đạn

    public override void ExecuteAttack(Transform spawnPoint, Transform target)
    {
        if (target == null) return;

        // Bắt đầu quy trình bắn (Dùng Coroutine để có thể bắn liên thanh)
        StartCoroutine(FireRoutine(spawnPoint, target));
    }

    IEnumerator FireRoutine(Transform spawnPoint, Transform target)
    {
        // 1. Tính góc chính giữa hướng về Player
        Vector3 direction = target.position - spawnPoint.position;
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        baseAngle += rotationOffset;

        // 2. Tính toán góc bắt đầu để chùm đạn cân đối
        // Nếu bắn liên thanh (Time > 0) thì không cần tỏa góc, bắn thẳng vào Player
        // Nếu bắn chùm (Time = 0) thì tính góc tỏa
        float startAngle = baseAngle;
        float angleStep = 0;

        if (timeBetweenBullets <= 0.01f) // Chế độ Shotgun
        {
            startAngle = baseAngle - (spreadAngle / 2);
            angleStep = (bulletCount > 1) ? spreadAngle / (bulletCount - 1) : 0;
        }

        // 3. Vòng lặp bắn đạn
        for (int i = 0; i < bulletCount; i++)
        {
            float currentAngle;

            if (timeBetweenBullets > 0.01f)
            {
                // Chế độ Liên thanh: Luôn cập nhật lại hướng về Player (nếu Player chạy)
                // Hoặc giữ nguyên baseAngle nếu muốn Boss bắn vào vị trí cũ
                currentAngle = baseAngle;

                // (Tùy chọn) Thêm chút random cho liên thanh đỡ nhàm chán
                // currentAngle += Random.Range(-5f, 5f);
            }
            else
            {
                // Chế độ Shotgun: Tính theo góc tỏa
                currentAngle = startAngle + (angleStep * i);
            }

            // Gọi lệnh bắn
            SpawnBullet(spawnPoint.position, currentAngle);

            // Nếu có thời gian nghỉ -> Chờ một chút rồi bắn viên tiếp theo
            if (timeBetweenBullets > 0)
            {
                yield return new WaitForSeconds(timeBetweenBullets);
            }
        }

        Debug.Log($"Miku bắn xong đợt Wave: {skillName}");
        ResetCooldown();
    }

    void SpawnBullet(Vector3 pos, float angle)
    {
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        if (PoolManager.Instance != null)
        {
            GameObject bullet = PoolManager.Instance.Get(waveBulletPrefab);
            if (bullet != null)
            {
                bullet.transform.position = pos;
                bullet.transform.rotation = rotation;
                bullet.SetActive(true);
            }
        }
    }
}