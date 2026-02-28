using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawmEntity : MonoBehaviour
{
    public static SpawmEntity instance;

    [Header("Spawm Settings")]
    [SerializeField] private float minimunmSpawmTime = 1f;
    [SerializeField] private float maximumSpawmTime = 3f;
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(5f, 5f);
    [SerializeField] private GameObject spawnEffectPrefab;

    [Header("Enemy Data")]
    [SerializeField] private List<EnemyWaveData> enemies;
    [SerializeField] private int baseEnemiesPerSpawn = 2; // Số quái cơ bản

    [Header("Boss Settings")]
    [SerializeField] private GameObject bossWave10Prefab; // Boss màn 10
    [SerializeField] private GameObject bossWave20Prefab; // Boss màn 20 (Miku)

    private bool bossSpawned = false; // Cờ kiểm tra boss đã ra chưa
    private float spawmTime;
    [SerializeField] private Transform centerSpawnPoint;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Hàm này chạy mỗi khi Script được bật lại (để reset boss cho wave mới)
    void OnEnable()
    {
        bossSpawned = false;
        SetTimeUntilSpawm();
    }

    void Update()
    {
        // Nếu không có Manager hoặc Wave đang dừng thì không làm gì
        if (ManegerWave.instance == null || !ManegerWave.instance.WaveRunning) return;

        int currentWave = ManegerWave.instance.currentWave;

        // --- PHÂN LOẠI WAVE ---
        if (currentWave == 10 || currentWave == 20)
        {
            HandleBossWave(currentWave);
        }
        else
        {
            HandleNormalWave(currentWave);
        }
    }

    // --- XỬ LÝ BOSS ---
    void HandleBossWave(int wave)
    {
        // Chỉ gọi boss 1 lần duy nhất trong wave này
        if (!bossSpawned)
        {
            GameObject bossToSpawn = (wave == 10) ? bossWave10Prefab : bossWave20Prefab;

            if (bossToSpawn != null)
            {
                // Boss xuất hiện ngẫu nhiên trong vùng spawn
                Vector2 spawnPos = GetRandomSpawnPos();
                if (centerSpawnPoint != null)
                {
                    spawnPos = centerSpawnPoint.position;
                }
                else
                {
                    // Nếu quên kéo thì mặc định về toạ độ (0,0)
                    spawnPos = Vector2.zero;
                }
                // Gọi hàm spawn với cờ isBoss = true
                StartCoroutine(SpawnWithEffect(spawnPos, bossToSpawn, true));

                bossSpawned = true; // Đánh dấu xong, không gọi lại nữa
            }
        }
    }

    // --- XỬ LÝ QUÁI THƯỜNG ---
    void HandleNormalWave(int wave)
    {
        spawmTime -= Time.deltaTime;

        if (spawmTime <= 0)
        {
            // CÔNG THỨC TĂNG ĐỘ KHÓ: Số lượng = Cơ bản + (Wave * 0.5)
            // Ví dụ: Wave 1 = 2 con, Wave 4 = 4 con, Wave 10 = 7 con...
            int dynamicAmount = baseEnemiesPerSpawn + (int)(wave * 0.5f);

            for (int i = 0; i < dynamicAmount; i++)
            {
                Vector2 spawnPos = GetRandomSpawnPos();
                GameObject enemyPrefab = GetRandomEnemyPrefab();

                if (enemyPrefab != null)
                {
                    // Gọi hàm spawn với cờ isBoss = false
                    StartCoroutine(SpawnWithEffect(spawnPos, enemyPrefab, false));
                }
            }
            SetTimeUntilSpawm();
        }
    }

    // --- CÁC HÀM HỖ TRỢ ---
    private void SetTimeUntilSpawm()
    {
        spawmTime = Random.Range(minimunmSpawmTime, maximumSpawmTime);
    }

    private Vector2 GetRandomSpawnPos()
    {
        Vector2 randomPos = new Vector2(
            Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
            Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2)
        );

        return (Vector2)transform.position + randomPos;
    }

    private GameObject GetRandomEnemyPrefab()
    {
        if (ManegerWave.instance == null) return null;

        int currentWave = ManegerWave.instance.currentWave;
        int totalWeight = 0;

        foreach (var enemyData in enemies)
        {
            totalWeight += enemyData.GetCurrentWeight(currentWave);
        }

        if (totalWeight == 0) return null;

        int randomValue = Random.Range(0, totalWeight);
        int currentWeightSum = 0;

        foreach (var enemyData in enemies)
        {
            int weight = enemyData.GetCurrentWeight(currentWave);
            if (weight > 0)
            {
                currentWeightSum += weight;
                if (randomValue < currentWeightSum)
                {
                    return enemyData.enemyPrefab;
                }
            }
        }
        return null;
    }

    // --- HÀM SPAWN CHUNG ---
    private IEnumerator SpawnWithEffect(Vector2 position, GameObject enemyPrefab, bool isBoss)
    {
        GameObject SpawnEffect = null;

        // 1. Hiệu ứng cảnh báo
        if (spawnEffectPrefab != null && PoolManager.Instance != null)
        {
            SpawnEffect = PoolManager.Instance.Get(spawnEffectPrefab);
            SpawnEffect.transform.position = position;
        }

        yield return new WaitForSeconds(2f); // Chờ hiệu ứng chạy xong

        // 2. Thu hồi hiệu ứng
        if (SpawnEffect != null && PoolManager.Instance != null)
            PoolManager.Instance.Despawn(SpawnEffect);

        // 3. Sinh ra Quái hoặc Boss
        if (isBoss)
        {
            // Boss dùng Instantiate (để tránh lỗi Pool nếu boss là unique/có thanh máu riêng phức tạp)
            Instantiate(enemyPrefab, position, Quaternion.identity);
            Debug.Log(">>> BOSS SPAWNED: " + enemyPrefab.name);
        }
        else
        {
            // Quái thường dùng PoolManager
            if (PoolManager.Instance != null)
            {
                GameObject enemy = PoolManager.Instance.Get(enemyPrefab);
                if (enemy != null)
                {
                    GameManager.addEnemy(enemy);
                    enemy.transform.position = position;
                    enemy.transform.rotation = Quaternion.identity;
                    enemy.SetActive(true);
                }
            }
        }
    }

    // Vẽ vùng spawn để dễ nhìn trong Editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, spawnAreaSize);
    }

    // Hàm để ManagerWave gọi khi hết giờ
    public void StopSpawm()
    {
        this.enabled = false;
    }
}