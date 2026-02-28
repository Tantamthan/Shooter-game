using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro; // Cần thiết cho TextMeshPro
using UnityEngine.EventSystems; // Cần thiết cho IPointerEnterHandler

// *************************************************************************
// LỚP 1: Lớp chính quản lý Scene (Gắn vào GameObject WeaponManager)
// *************************************************************************
public class WeaponManager : MonoBehaviour
{
    [SerializeField] Transform contentParent;
    [SerializeField] GameObject characterButtonPrefab; // Tái sử dụng Prefab nút
    private readonly List<WeaponData> weapondatas = new();

    // ************ TRƯỜNG UI STATS VŨ KHÍ ************
    [Header("Weapon Stat Display UI")]
    [SerializeField] private GameObject weaponStatDisplayPanel; // Panel cố định
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text rangeText;
    [SerializeField] private TMP_Text cooldownText;


    void Start()
    {
        // 1. Ẩn Panel chỉ số Nhân vật (đang tồn tại nhờ DontDestroyOnLoad)

        // 2. Ẩn Panel chỉ số Vũ khí
        if (weaponStatDisplayPanel != null)
        {
            weaponStatDisplayPanel.SetActive(false);
        }

        weapondatas.AddRange(Resources.LoadAll<WeaponData>("Weapon"));
        LoadAllButtons();
    }

    void LoadAllButtons()
    {
        foreach (WeaponData data in weapondatas)
        {
            if (data.icon == null) continue;

            GameObject btnObj = Instantiate(characterButtonPrefab, contentParent);

            // 1. Gắn và thiết lập Controller (Lớp 2)
            WeaponButtonController btnController = btnObj.GetComponent<WeaponButtonController>();
            if (btnController == null)
            {
                btnController = btnObj.AddComponent<WeaponButtonController>();
            }

            // 2. Setup tham chiếu
            btnController.Setup(data, this);

            btnObj.GetComponentInChildren<Image>().sprite = data.icon;

            btnObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                OnWeaponSelected(data);
            });
        }
    }

    void OnWeaponSelected(WeaponData weapon)
    {
        Debug.Log("Bạn đã chọn vũ khí: " + weapon.weaponName);

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager chưa được khởi tạo!");
            return;
        }

        GameManager.Instance.SelectedWeapon = weapon;

        // Ẩn Panel stats vũ khí trước khi chuyển scene
        HideWeaponStats();

        SceneManager.LoadScene("SampleScene");
    }


    public void ShowWeaponStats(WeaponData data)
    {
        if (weaponStatDisplayPanel != null)
        {
            if (icon != null) icon.sprite=data.icon;
            if (nameText != null) nameText.text = $"Tên: {data.weaponName}";
            if (damageText != null) damageText.text = $"Sát thương: {data.damage}";
            if (cooldownText != null) cooldownText.text = $"Hồi chiêu: {data.cooldown:F2}s";
            if (rangeText != null)
            {
                // Logic hiển thị chỉ số tầm đánh/tốc đạn
                rangeText.text = data.projectileSpeed > 0
                                 ? $"Tốc độ đạn: {data.projectileSpeed}"
                                 : $"Tầm đánh: {data.attackRadius}";
            }

            weaponStatDisplayPanel.SetActive(true);
        }
    }

    public void HideWeaponStats()
    {
        if (weaponStatDisplayPanel != null)
        {
            weaponStatDisplayPanel.SetActive(false);
        }
    }
}

public class WeaponButtonController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private WeaponData weaponData;
    private WeaponManager weaponManager; // Tham chiếu đến lớp Manager ở trên

    // Setup được gọi từ WeaponManager khi nút được tạo
    public void Setup(WeaponData data, WeaponManager manager)
    {
        weaponData = data;
        weaponManager = manager;
    }

    // Xử lý sự kiện chuột di vào
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (weaponManager != null && weaponData != null)
        {
            weaponManager.ShowWeaponStats(weaponData);
        }
    }

    // Xử lý sự kiện chuột di ra
    public void OnPointerExit(PointerEventData eventData)
    {
        if (weaponManager != null)
        {
            weaponManager.HideWeaponStats();
        }
    }
}