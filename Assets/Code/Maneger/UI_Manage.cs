using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems; // Cần thiết cho IPointerEnterHandler
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// *************************************************************************
// LỚP 1: Lớp chính quản lý Scene (Gắn vào GameObject UI_Manage)
// *************************************************************************
public class UI_Manage : MonoBehaviour
{
    [SerializeField] Transform contentParent;
    [SerializeField] GameObject characterButtonPrefab;
    private readonly List<PlayerStarsData> PlayerStarsDatas = new();

    [SerializeField] private GameObject seleWeapon;
    // ************ TRƯỜNG UI STATS ************
    [Header("UI Stats")]
    [SerializeField] private GameObject statDisplayPanel; // Panel chứa các chỉ số cố định
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text dmgMeeleText;
    [SerializeField] private TMP_Text dmgRangerText;
    [SerializeField] private TMP_Text speedText;
    

    void Start()
    {
        // Ẩn panel chỉ số khi bắt đầu
        if (statDisplayPanel != null)
        {
            statDisplayPanel.SetActive(false);
        }

        // Load tất cả các ScriptableObject (SO) PlayerStarsData
        PlayerStarsDatas.AddRange(Resources.LoadAll<PlayerStarsData>("Characters"));
        seleWeapon.SetActive(false);
        LoadAllCharacters();
    }
    void LoadAllCharacters()
    {
        foreach (PlayerStarsData data in PlayerStarsDatas)
        {
            if (data.Icon == null) continue;
            GameObject btnObj = Instantiate(characterButtonPrefab, contentParent);

            // 1. Gắn và thiết lập Lớp 2 (CharacterButtonController)
            CharacterButtonController btnController = btnObj.GetComponent<CharacterButtonController>();
            if (btnController == null)
            {
                btnController = btnObj.AddComponent<CharacterButtonController>();
            }

            // 2. Setup tham chiếu giữa hai lớp
            btnController.Setup(data, this);

            btnObj.GetComponentInChildren<Image>().sprite = data.Icon;
            SetImageScale(btnObj, 0.5f);

            // 3. Sự kiện click
            btnObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                OnCharacterSelected(data);
            });
        }
    }

    void SetImageScale(GameObject btnObj, float per)
    {
        Image img = btnObj.GetComponent<Image>();
        if (img == null) return;

        img.preserveAspect = true;

        RectTransform rect = img.GetComponent<RectTransform>();
        rect.sizeDelta = rect.sizeDelta * per;
    }

    void OnCharacterSelected(PlayerStarsData data)
    {
        Debug.Log("Bạn đã chọn nhân vật: " + data.name);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SelectedCharacter = data;
        }
        else
        {
            Debug.Log("GameManager chưa được khởi tạo!");
        }
        contentParent.gameObject.SetActive(false);
        statDisplayPanel.SetActive(true);
        seleWeapon.SetActive(true);
    }


    public void ShowStats(PlayerStarsData data)
    {
        if (statDisplayPanel != null)
        {
            // Cập nhật nội dung Text UI
            if (icon != null) icon.sprite = data.Icon;
            if (nameText != null) nameText.text = $"Tên: {data.name}";
            if (hpText != null) hpText.text = $"HP tối đa: {data.maxHP}";
            if (dmgMeeleText != null) dmgMeeleText.text = $"Sát thương gần: {data.meleeDamage}";
            if (dmgRangerText != null) dmgRangerText.text = $"Sát thương xa: {data.rangedDamage}";
            if (speedText != null) speedText.text = $"Tốc chạy: {data.moveSpeed}";
            

            statDisplayPanel.SetActive(true);
        }
    }

    public void HideStats()
    {
        if (statDisplayPanel != null)
        {
            statDisplayPanel.SetActive(false);
        }
    }
}

// *************************************************************************
// LỚP 2: Lớp xử lý Event (Gắn vào Prefab nút chọn nhân vật)
// *************************************************************************
public class CharacterButtonController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private PlayerStarsData characterData;
    private UI_Manage uiManager;

    // Setup được gọi từ UI_Manage khi nút được tạo
    public void Setup(PlayerStarsData data, UI_Manage manager)
    {
        characterData = data;
        uiManager = manager;
    }

    // Xử lý sự kiện chuột di vào
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (uiManager != null && characterData != null)
        {
            uiManager.ShowStats(characterData); 
        }
    }

    // Xử lý sự kiện chuột di ra
    public void OnPointerExit(PointerEventData eventData)
    {
        if (uiManager != null)
        {
            uiManager.HideStats(); 
        }
    }
}