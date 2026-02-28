using UnityEngine;

/// <summary>
/// Class định nghĩa quái nào spawn ở wave nào và weight tăng theo thời gian
/// </summary>
[System.Serializable]
public class EnemyWaveData
{
    [Tooltip("Prefab của quái")]
    public GameObject enemyPrefab;
    
    [Tooltip("Wave tối thiểu để spawn quái này (ví dụ: 5 = chỉ spawn từ wave 5 trở đi)")]
    public int minWave = 1;

    [Tooltip("Wave tối đa để spawn quái này (0 = không giới hạn). Ví dụ: 2 = chỉ spawn đến hết wave 2")]
    public int maxWave = 0;
    
    [Header("Weight Scaling")]
    [Tooltip("Weight ban đầu khi vừa đạt minWave")]
    [Range(1, 10)]
    public int baseWeight = 1;
    
    [Tooltip("Mỗi wave tăng thêm bao nhiêu weight. Ví dụ: 1 = mỗi wave sau minWave tăng 1 weight")]
    [Range(0, 5)]
    public int weightIncreasePerWave = 0; // 0 = không tăng (weight cố định)
    
    [Tooltip("Weight tối đa có thể đạt (để tránh quá cao). 0 = không giới hạn")]
    public int maxWeight = 10;
    
    /// <summary>
    /// Tính weight hiện tại dựa trên wave
    /// </summary>
    public int GetCurrentWeight(int currentWave)
    {
        // Nếu chưa đạt minWave, không spawn
        if (currentWave < minWave)
            return 0;

        // Nếu vượt quá maxWave (và maxWave > 0), không spawn
        if (maxWave > 0 && currentWave > maxWave)
            return 0;
        
        // Tính số wave đã trải qua kể từ khi đạt minWave
        int wavesSinceUnlock = currentWave - minWave;
        
        // Tính weight hiện tại
        int currentWeight = baseWeight + (wavesSinceUnlock * weightIncreasePerWave);
        
        // Giới hạn tối đa (nếu maxWeight > 0)
        if (maxWeight > 0)
            currentWeight = Mathf.Min(currentWeight, maxWeight);
        
        return currentWeight;
    }
}
