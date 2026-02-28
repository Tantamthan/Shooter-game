using UnityEngine;

public class DashPrepare : StateMachineBehaviour
{
    BossSilme stats;
    Transform player;
    SpriteRenderer sr;
    GameObject warningLine;
    float prepareTime = 0.3f;
    float timer;
    Vector2 fixedDashDir;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        stats = animator.GetComponent<BossSilme>();
        sr = animator.GetComponent<SpriteRenderer>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        timer = 0;

        // Tính hướng dash cố định
        if (player != null)
        {
            fixedDashDir = (player.position - animator.transform.position).normalized;
            stats.cachedDashDirection = fixedDashDir;
        }

        // Tạo warning line
        if (stats.dashWarningPrefab != null)
        {
            warningLine = GameObject.Instantiate(stats.dashWarningPrefab);
        }

        // Đổi màu đỏ nhẹ
        sr.color = new Color(1f, 0.6f, 0.6f);

        Debug.Log("DashPrepare started");
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Hiển thị warning line xuất phát từ enemy
        if (warningLine != null)
        {
            Vector2 startPos = (Vector2)animator.transform.position + fixedDashDir * (stats.warningLength / 2);
            warningLine.transform.position = startPos;

            float angle = Mathf.Atan2(fixedDashDir.y, fixedDashDir.x) * Mathf.Rad2Deg;
            warningLine.transform.rotation = Quaternion.Euler(0, 0, angle);
            warningLine.transform.localScale = new Vector3(stats.warningLength, 0.2f, 1);
        }

        timer += Time.deltaTime;
        if (timer >= prepareTime)
        {
            animator.SetTrigger("Dash");
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        sr.color = Color.white;
        if (warningLine != null)
            GameObject.Destroy(warningLine);
    }
}