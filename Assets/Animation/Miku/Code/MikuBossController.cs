using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class MikuBossController : MonoBehaviour
{
    [Header("Stats")]
    public float hp = 2000;
    private bool isDead = false;

    [Header("References")]
    public Animator animator;
    public Transform firePoint;
    private Transform playerTarget;

    [Header("Skills Configuration")]
    public AttackPatternBase skillSummon;
    public List<AttackPatternBase> normalSkillPool; // List skill Laze để random

    [Header("UI")]
    public Slider healthBarSlider;

    private float currentHealth;

    // AI Variables
    private Node rootNode;

    // Cooldown variables
    private float summonBusyTime = 0f;
    private float laserBusyTime = 0f;
    private float animationBusyTime = 0f;

    [Header("Animation Settings")]
    public float animationDuration = 1.5f;

    private int lastLaserIndex = -1;

    void Start()
    {
        // 1. Tìm Player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTarget = playerObj.transform;
        else Debug.LogError("Missing 'Player' tag!");

        // 2. Đăng ký với GameManager
        GameManager.addEnemy(this.gameObject);

        // 3. Khởi tạo máu (Quan trọng)
        currentHealth = hp;
        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = hp;
            healthBarSlider.value = currentHealth;
        }

        SetupBehaviorTree();
    }

    void Update()
    {
        if (rootNode != null) rootNode.Evaluate();
    }

    // --- PHẦN QUAN TRỌNG NHẤT VỪA THÊM VÀO ---
    // Hàm này tự động chạy khi có vật thể (Is Trigger) chạm vào Boss
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra Tag của vật chạm vào (Bạn phải đặt Tag cho đạn là "PlayerBullet")
        if (other.CompareTag("PlayerBullet"))
        {
            // 1. Trừ máu (Ví dụ cứng là 10, hoặc lấy damage từ script đạn)
            TakeDamage(10);

            // 2. Xóa viên đạn đi (tránh xuyên qua gây dame nhiều lần)
            if (PoolManager.Instance != null)
            {
                PoolManager.Instance.Despawn(other.gameObject);
            }
            else
            {
                Destroy(other.gameObject);
            }
        }
    }
    // ------------------------------------------

    void SetupBehaviorTree()
    {
        // 1. Logic Chết
        Node checkDead = new ConditionNode(() => hp <= 0);
        Node dieAction = new ActionNode(PerformDeath);
        Sequence deathSequence = new Sequence(new List<Node> { checkDead, dieAction });

        // 2. Logic Chiến Đấu
        // Node kiểm tra & gọi đệ (Summon)
        Node checkSummonReady = new ConditionNode(() =>
            Time.time >= animationBusyTime &&
            skillSummon != null &&
            skillSummon.IsReady() &&
            Time.time >= summonBusyTime);
        Node doSummon = new ActionNode(() => TryUseSummonSkill("AttackCast_B"));
        Sequence summonSequence = new Sequence(new List<Node> { checkSummonReady, doSummon });

        // Node kiểm tra & bắn Laze ngẫu nhiên
        Node checkLaserReady = new ConditionNode(() =>
            Time.time >= animationBusyTime &&
            Time.time >= laserBusyTime &&
            HasAnyReadyLaserSkill());
        Node doRandomLaser = new ActionNode(() => TryUseRandomNormalSkill("AttackCast_A"));
        Sequence laserSequence = new Sequence(new List<Node> { checkLaserReady, doRandomLaser });

        // Selector Chiến đấu
        Selector combatSelector = new Selector(new List<Node> { summonSequence, laserSequence });

        // ROOT FINAL
        rootNode = new Selector(new List<Node> { deathSequence, combatSelector });
    }

    bool HasAnyReadyLaserSkill()
    {
        foreach (var skill in normalSkillPool)
        {
            if (skill != null && skill.IsReady()) return true;
        }
        return false;
    }

    // --- ACTIONS ---

    NodeState TryUseSummonSkill(string animTrigger)
    {
        if (playerTarget == null) return NodeState.FAILURE;

        animator.Play(animTrigger);
        skillSummon.ExecuteAttack(firePoint, playerTarget);

        summonBusyTime = Time.time + skillSummon.cooldownTime;
        animationBusyTime = Time.time + animationDuration;
        return NodeState.SUCCESS;
    }

    NodeState TryUseRandomNormalSkill(string animTrigger)
    {
        if (playerTarget == null) return NodeState.FAILURE;
        if (normalSkillPool.Count == 0) return NodeState.FAILURE;

        AttackPatternBase selectedSkill = null;
        int selectedIndex = -1;

        for (int i = 0; i < normalSkillPool.Count; i++)
        {
            int checkIndex = (lastLaserIndex + 1 + i) % normalSkillPool.Count;
            AttackPatternBase skill = normalSkillPool[checkIndex];

            if (skill != null && skill.IsReady())
            {
                selectedSkill = skill;
                selectedIndex = checkIndex;
                break;
            }
        }

        if (selectedSkill == null) return NodeState.FAILURE;

        lastLaserIndex = selectedIndex;

        animator.Play(animTrigger);
        selectedSkill.ExecuteAttack(firePoint, playerTarget);

        laserBusyTime = Time.time + 1.0f;
        animationBusyTime = Time.time + animationDuration;

        Debug.Log($"BOSS BẮN: {selectedSkill.name} (Index: {selectedIndex})");
        return NodeState.SUCCESS;
    }

    NodeState PerformDeath()
    {
        if (!isDead)
        {
            isDead = true;
            animator.Play("Defeat");
            GameManager.delEnemy(gameObject);

            // --- SỬA THÊM: Tắt Collider ngay lập tức ---
            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.enabled = false; // Đạn sẽ bay xuyên qua, không trúng nữa
            }

            // (Tùy chọn) Tắt luôn thanh máu cho đẹp
            if (healthBarSlider != null)
            {
                healthBarSlider.gameObject.SetActive(false);
            }
            // -------------------------------------------

            this.enabled = false;
            Destroy(gameObject, 2f);
        }
        return NodeState.SUCCESS;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        // Debug.Log("Boss nhận dame: " + amount + ". Máu còn: " + currentHealth);

        if (healthBarSlider != null)
        {
            healthBarSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            hp = 0; // Kích hoạt node chết trong Behavior Tree
        }
    }
}