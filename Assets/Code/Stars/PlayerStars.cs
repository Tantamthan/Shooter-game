using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    public PlayerStarsData PlayerStarsData;

    [Header("Stats")]
    private SpriteRenderer spriteRenderer;
    public float maxHP;
    public float healPerHit = 0f;
    public float dodgeChance = 0f;
    public float meleeDamage = 10f;
    public float rangedDamage = 8f;
    public float attackSpeed = 1f;
    public float currentHP;
    public float Armor;
    public float moveSpeed = 5f;
    public int money = 100;
    public int currentLevel = 1;
    public int currentExp = 0;
    public int expToNextLevel = 50;
    public float dameMultiplier = 0f;
    public float criticalChance = 0f;
    public float Range = 1f;
    public float lifeSteal = 0f;

    private float Rangmanet = 3f;
    [Header("UI")]
    public TextMeshProUGUI levelText;
    private bool canTakeDame = true;
    private float damecooldown = 1f;
    [Header("Audio")]
    public AudioClip hurtSound;

    public TMP_Text tien;

    public HealthBar healthBar;
    private bool isDead = false;
    public void Start()
    {
        UpdateLevelText();
        healthBar.SetHealthPercent(1);
        StartCoroutine(HealthRegenRoutine());
    }
    public static PlayerStats Instance;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        spriteRenderer = GetComponent<SpriteRenderer>();
        maxHP = PlayerStarsData.maxHP;
        currentHP = maxHP;
        Armor = PlayerStarsData.Armor;
        UpdateLevelText();
    }
    public void Update()
    {
        manet();
    }
    public void setMoney(int a)
    {
        money += a;
    }
    public void LoadIcon()
    {
        spriteRenderer.sprite = GameManager.Instance.SelectedCharacter.Icon;
    }
    public void manet()
    {
        List<GameObject> coins = GameManager.Coin; for (int i = coins.Count - 1; i >= 0; i--)
        {
            GameObject coin = coins[i]; float distan = Vector3.Distance(coin.transform.position, transform.position);
            if (distan < Rangmanet) { coin.transform.position = Vector3.MoveTowards(coin.transform.position, transform.position, 10 * Time.deltaTime); }
            if (distan < 0.1f)
            {
                GameManager.delCoin(coin);

                Xulykhinhat();

                PoolManager.Instance.Despawn(coin);
            }
        }
    }
    public void LoadStatsFromData(PlayerStarsData Data)
    {
        if (Data == null)
        {
            Debug.LogError("PlayerStarsData is NULL! Assign trong Inspector.");
            return;
        }

        // Load base stats từ ScriptableObject
        maxHP = Data.maxHP;
        currentHP = maxHP;  // Full HP khi load
        Armor = Data.Armor;
        moveSpeed = Data.moveSpeed;
        money = Mathf.RoundToInt(Data.money);
        currentLevel = Data.leves;
        currentExp = 0;

        // Load damage stats
        meleeDamage = Data.meleeDamage;
        rangedDamage = Data.rangedDamage;
        attackSpeed = Data.attackSpeed;
        dameMultiplier = Data.dameMultiplier;
        criticalChance = Data.criticalChance;
        Range = Data.Range;
        //lifeSteal = Data.lifeSteal;
        healPerHit = Data.healPerHit;
        dodgeChance = Data.dodgeChance;

        // Reset bonus (nếu muốn giữ bonus thì comment dòng này)


        // Cập nhật UI
    }
    public void Xulykhinhat()
    {
        AddMoney(1);
        AddExperience(1);
        tien.text = "Money: " + money.ToString();
    }
    public void ApplyItemEffect(ItemData item)
    {
        //public float armor = 0f;
        //public float moveSpeed = 0f;

        //public float meleeDamage = 0f;
        //public float rangedDamage = 0f;
        //public float attackSpeed = 0f;
        //public float dameMultiplier = 0f;
        //public float criticalChance = 0f;
        //public float Range = 0f;
        //public float lifeSteal = 0;
        //public float healPerHit = 0f;
        dodgeChance += item.dodgeChance;
        maxHP += item.maxHP;
        meleeDamage += item.meleeDamage;
        rangedDamage += item.rangedDamage;
        attackSpeed += item.attackSpeed;
        dameMultiplier += item.dameMultiplier;
        Armor += item.armor;

        // Cập nhật lại thanh máu nếu có
        if (healthBar != null)
            healthBar.SetHealthPercent(currentHP / maxHP);

        Debug.Log($"🧪 Applied item {item.itemName}: HP={maxHP}, Damage={meleeDamage}, Armor={Armor}");
    }

    public void TakeDamage(float dmg)
    {
        //return;
        if (isDead) return;
        if (!canTakeDame) return;
        float perDame = 0;
        if (Armor > 0)
        {
            perDame = 1 / (1 + (Armor / 15));
        }
        else if (Armor < 0 && Armor > -15f)
            perDame = (15 - 2 * Armor) / (15 - Armor);
        else
            perDame = 0;

        float finalDmg = dmg * (1 - perDame);

        if (dodgeChance > 0.6f) dodgeChance = 0.6f;
        if (Random.value < dodgeChance)
            finalDmg = 0;

        currentHP -= finalDmg;
        healthBar.SetHealthPercent(currentHP / maxHP);
        Debug.Log("Player bị " + finalDmg + " damage, HP còn: " + currentHP);
        if (finalDmg > 0)
        {
            if (SoundManager.Instance != null && hurtSound != null)
            {
                // Phát tiếng bị thương 
                SoundManager.Instance.PlayRandomPitch(hurtSound);
            }
        }
        StartCoroutine(DamegeCooldown());
        StartCoroutine(HealthRegenRoutine());
        if (currentHP <= 0)
            Die();
    }
    private IEnumerator DamegeCooldown()
    {
        canTakeDame = false;
        yield return new WaitForSeconds(damecooldown);
        canTakeDame = true;
    }

    private void Die()
    {
        isDead = true;
        Time.timeScale = 0f;
        Debug.Log("Player chết!");
    }

    void OnGUI()
    {
        if (isDead)
        {
            float width = 200;
            float height = 60;
            Rect rect = new Rect((Screen.width - width) / 2, (Screen.height - height) / 2, width, height);

            if (GUI.Button(rect, "Chơi lại"))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    public void AddMoney(int amount)
    {
        money += amount;
    }

    public void AddExperience(int amount)
    {
        currentExp += amount;
        while (currentExp >= expToNextLevel)
        {
            LevelUp();
        }
    }
    private IEnumerator HealthRegenRoutine()
    {
        while (!isDead && currentHP < maxHP)
        {
            if (currentHP < maxHP)
            {
                currentHP += healPerHit * 0.5f;
                healthBar.SetHealthPercent(currentHP / maxHP);
            }
            yield return new WaitForSeconds(0.5f);
        }

    }
    private void LevelUp()
    {
        currentExp -= expToNextLevel;
        currentLevel++;
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.5f);
        Debug.Log("LEVEL UP! Đạt cấp " + currentLevel);
        UpdateLevelText();
    }

    void UpdateLevelText()
    {
        if (levelText != null)
            levelText.text = "Level: " + currentLevel;
        tien.text = "Money: " + money.ToString();
    }
}
