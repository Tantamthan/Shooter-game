using UnityEngine;

public abstract class AttackPatternBase : MonoBehaviour
{
    [Header("Cài đặt chung")]
    public string skillName;
    public float cooldownTime = 30f; // Thời gian hồi chiêu
    protected float lastFiredTime = -99f;
    public abstract void ExecuteAttack(Transform spawnPoint, Transform target);

    // Kiểm tra xem kỹ năng đã sẵn sàng chưa
    public bool IsReady()
    {
        return Time.time >= lastFiredTime + cooldownTime;
    }

  
    protected void ResetCooldown()
    {
        lastFiredTime = Time.time;
    }

    // Hàm reset cứng (dùng khi chuyển phase để spam ngay lập tức)
    public void InstantReset()
    {
        lastFiredTime = -99f;
    }
}