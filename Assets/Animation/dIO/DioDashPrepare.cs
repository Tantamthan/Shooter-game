using UnityEngine;

public class DioDashPrepare : StateMachineBehaviour
{
    DioBoss stats; // Đã đổi từ BossSilme -> DioBoss
    Transform player;
    SpriteRenderer sr;
    GameObject warningLine;
    public float prepareTime = 0.5f; // Thời gian gồng trước khi lướt
    float timer;
    Vector2 fixedDashDir;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        stats = animator.GetComponent<DioBoss>(); // Lấy script DioBoss
        sr = animator.GetComponent<SpriteRenderer>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        timer = 0;

        // 1. Tính hướng dash
        if (player != null)
        {
            fixedDashDir = (player.position - animator.transform.position).normalized;
            stats.cachedDashDirection = fixedDashDir; // Lưu vào DioBoss
        }

        // 2. Tạo Warning Line (Mũi tên đỏ)
        if (stats.dashWarningPrefab != null)
        {
            warningLine = Instantiate(stats.dashWarningPrefab, animator.transform.position, Quaternion.identity);
        }

        // 3. Đổi màu báo hiệu
        if (sr) sr.color = new Color(1f, 0.5f, 0.5f); // Đỏ nhẹ
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Cập nhật vị trí Warning Line đi theo Boss
        if (warningLine != null)
        {
            Vector2 startPos = (Vector2)animator.transform.position + fixedDashDir * (stats.warningLength / 2);
            warningLine.transform.position = startPos;

            float angle = Mathf.Atan2(fixedDashDir.y, fixedDashDir.x) * Mathf.Rad2Deg;
            warningLine.transform.rotation = Quaternion.Euler(0, 0, angle);
            // Chỉnh độ dài warning line
            warningLine.transform.localScale = new Vector3(stats.warningLength, 0.2f, 1);
        }

        timer += Time.deltaTime;
        // Hết thời gian chuẩn bị -> Chuyển sang lao đi
        if (timer >= prepareTime)
        {
            animator.SetTrigger("Dash");
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (sr) sr.color = Color.white; // Trả về màu gốc
        if (warningLine != null) Destroy(warningLine); // Xóa warning line
    }
}