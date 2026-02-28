using UnityEngine;
using System.Collections.Generic;

public class SummonPattern : AttackPatternBase
{
    [Header("Cài đặt Triệu hồi")]
    public GameObject minionPrefabright;
    public GameObject minionPrefableft;
    [Tooltip("Thời gian chờ giữa mỗi lần gọi từng con (giây)")]
    public float individualSpawnCooldown = 3f;

    // Quản lý 2 con đệ
    private GameObject minionLeft;
    private GameObject minionRight;

    // Trạng thái để kiểm tra chết (để phát hiện lúc vừa bị tắt)
    private bool wasLeftAlive = false;
    private bool wasRightAlive = false;

    // Stack chứa các vị trí đang trống (0: Trái, 1: Phải)
    private Stack<int> deadMinionStack = new Stack<int>();

    // Thời điểm cho phép gọi con tiếp theo
    private float nextSpawnTime = 0f;

    void Start()
    {
       
        deadMinionStack.Push(1);
        deadMinionStack.Push(0);
    }

    void Update()
    {
        // --- 1. THEO DÕI TRẠNG THÁI SỐNG/CHẾT ĐỂ ĐẨY VÀO HÀNG CHỜ ---

        // Kiểm tra con TRÁI
        bool isLeftAlive = minionLeft != null && minionLeft.activeSelf;
        if (wasLeftAlive && !isLeftAlive) // Vừa mới chết xong
        {
            Debug.Log("Minion TRÁI đã chết -> Vào hàng chờ");
            deadMinionStack.Push(0); // Đẩy vị trí 0 vào Stack
        }
        wasLeftAlive = isLeftAlive; // Cập nhật trạng thái cũ

        // Kiểm tra con PHẢI
        bool isRightAlive = minionRight != null && minionRight.activeSelf;
        if (wasRightAlive && !isRightAlive) // Vừa mới chết xong
        {
            Debug.Log("Minion PHẢI đã chết -> Vào hàng chờ");
            deadMinionStack.Push(1); // Đẩy vị trí 1 vào Stack
        }
        wasRightAlive = isRightAlive; // Cập nhật trạng thái cũ
    }

    public override void ExecuteAttack(Transform spawnPoint, Transform target)
    {
        // --- 2. KIỂM TRA ĐIỀU KIỆN TRIỆU HỒI ---

        // Điều kiện 1: Hàng chờ phải có người (có con đã chết)
        if (deadMinionStack.Count == 0)
        {
            // Không còn chỗ trống nào (đệ đang sống đủ cả 2)
            // Reset cooldown chính của Boss để nó đi làm việc khác, tí quay lại check sau
            ResetCooldown();
            return;
        }

        // Điều kiện 2: Phải đủ thời gian "Hồi chiêu từng con"
        if (Time.time < nextSpawnTime)
        {
            // Chưa đến giờ gọi con tiếp theo
            // Reset cooldown boss một chút để nó không bị kẹt, nhưng không gọi đệ
            ResetCooldown();
            return;
        }

        // --- 3. THỰC HIỆN TRIỆU HỒI TỪ STACK ---

        // Lấy 1 vị trí từ Stack ra (Pop)
        int spawnSide = deadMinionStack.Pop();

        if (spawnSide == 0) // Vị trí TRÁI
        {
            SpawnLeft(spawnPoint);
        }
        else if (spawnSide == 1) // Vị trí PHẢI
        {
            SpawnRight(spawnPoint);
        }

        // Đặt thời gian cho lần gọi kế tiếp (Cooldown riêng)
        nextSpawnTime = Time.time + individualSpawnCooldown;

        // Reset Cooldown chính của Skill (Cooldown chung)
        ResetCooldown();
    }

    // Hàm gọi đệ Trái
    void SpawnLeft(Transform spawnPoint)
    {
        minionLeft = PoolManager.Instance.Get(minionPrefableft);
        minionLeft.transform.position = spawnPoint.position + Vector3.left * 2;
        minionLeft.transform.rotation = Quaternion.identity;
        wasLeftAlive = true; // Đánh dấu là đang sống ngay để Update không bị nhầm
        Debug.Log("Miku: Triệu hồi đệ TRÁI!");
    }

    // Hàm gọi đệ Phải
    void SpawnRight(Transform spawnPoint)
    {
        minionRight = PoolManager.Instance.Get(minionPrefabright);
        minionRight.transform.position = spawnPoint.position + Vector3.right * 2;
        minionRight.transform.rotation = Quaternion.identity;
        wasRightAlive = true;
        Debug.Log("Miku: Triệu hồi đệ PHẢI!");
    }
}