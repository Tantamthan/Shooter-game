using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private GameObject itemSlotPrefab;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private Button nextWaveButton;
    [SerializeField] private Button rollButton;

    [Header("Config")]
    [SerializeField] private int rollCost = 1;
    [SerializeField] private int slotsPerRoll = 5;

    private readonly List<ItemData> allItems = new();
    private readonly List<WeaponData> allWeapons = new();
    private readonly List<GameObject> activeSlots = new();

    private int playerGold;
    private int currentRollCost;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        // Load dữ liệu
        allItems.AddRange(Resources.LoadAll<ItemData>("Items"));
        allWeapons.AddRange(Resources.LoadAll<WeaponData>("Weapon/Meele"));
        allWeapons.AddRange(Resources.LoadAll<WeaponData>("Weapon/Ranger"));

        playerGold = PlayerStats.Instance.money;
        currentRollCost = rollCost;

        UpdateGoldUI();
        BindButtonEvents();
        OpenShop();
    }

    private void BindButtonEvents()
    {
        nextWaveButton.onClick.RemoveAllListeners();
        nextWaveButton.onClick.AddListener(OnNextWaveClicked);

        rollButton.onClick.RemoveAllListeners();
        rollButton.onClick.AddListener(OnRollClicked);
    }

    public void OpenShop()
    {
        currentRollCost = rollCost;
        shopPanel.SetActive(true);
        GenerateShop();
        PlayerAttack.Instance?.UpdateWeaponUI();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        ClearShop();
    }

    private void GenerateShop()
    {
        ClearShop();

        for (int i = 0; i < slotsPerRoll; i++)
        {
            bool spawnWeapon = Random.value > 0.5f;

            GameObject slot = Instantiate(itemSlotPrefab, itemContainer);
            activeSlots.Add(slot);

            if (spawnWeapon && allWeapons.Count > 0)
            {
                var weapon = allWeapons[Random.Range(0, allWeapons.Count)];
                slot.GetComponent<Item>().SetupWeapon(weapon, this);
            }
            else if (allItems.Count > 0)
            {
                var item = allItems[Random.Range(0, allItems.Count)];
                slot.GetComponent<Item>().Setup(item, this);
            }
        }

        Debug.Log($"🛒 Generated {slotsPerRoll} shop items.");
    }

    private void ClearShop()
    {
        foreach (var slot in activeSlots)
            Destroy(slot);
        activeSlots.Clear();
    }

    private void OnNextWaveClicked()
    {
        CloseShop();
        Debug.Log("⚔️ Next wave start!");

        if (SceneManager.GetSceneByName("ShopTest").isLoaded)
        {
            SceneManager.UnloadSceneAsync("ShopTest").completed += _ =>
            {
                ManegerWave.instance?.StartNextWave();
            };
        }
    }

    private void OnRollClicked()
    {
        if (!TrySpendGold(currentRollCost))
        {
            Debug.Log("💰 Not enough gold to roll!");
            return;
        }

        currentRollCost++;
        GenerateShop();
        Debug.Log("🔁 Rolled shop items.");
    }

    public bool BuyItem(ItemData item)
    {

        if (!TrySpendGold(item.price))
        {
            Debug.Log("❌ Not enough gold to buy item!");
            return false;
        }

        ApplyItemEffect(item);
        Debug.Log($"🧩 Bought item: {item.itemName}");
        return true;
    }

    public bool BuyWeapon(WeaponData weapon)
    {
        if (!TrySpendGold(weapon.price))
        {
            Debug.Log("❌ Not enough gold to buy weapon!");
            return false;
        }

        var player = PlayerAttack.Instance;
        if (player == null)
        {
            Debug.LogError("❌ PlayerAttack not found in scene!");
            return false;
        }

        player.AddWeapon(weapon);
        Debug.Log($"✅ Added {weapon.weaponName} to player.");
        return true;
    }

    private bool TrySpendGold(int cost)
    {
        if (playerGold < cost) return false;

        PlayerStats.Instance.setMoney(-cost);
        playerGold=PlayerStats.Instance.money;
        UpdateGoldUI();
        return true;
    }

    private void UpdateGoldUI()
    {
        if (goldText != null)
            goldText.text = $"Gold: {playerGold}";
    }

    private void ApplyItemEffect(ItemData item)
    {
        PlayerStats.Instance.ApplyItemEffect(item);

    }
}
