using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotItem : MonoBehaviour
{
    public static SlotItem Instance { get; private set; }

    [Header("UI Elements")]
    [SerializeField] private Transform slotContainer;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private TextMeshProUGUI weaponCountText;

    private readonly List<Image> slotIcons = new();
    private readonly List<GameObject> slotLocks = new();
    private readonly List<WeaponSlotButton> slotButtons = new();
    private const int MaxSlots = 6;

    private WeaponSlotButton activeConfirmationSlot;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        InitializeSlots();
    }

    private void InitializeSlots()
    {
        for (int i = 0; i < MaxSlots; i++)
        {
            var slot = Instantiate(slotPrefab, slotContainer);
            var slotIcon = slot.transform.Find("Icon")?.GetComponent<Image>();
            var slotLock = slot.transform.Find("Lock")?.gameObject;
            var buttonScript = slot.GetComponent<WeaponSlotButton>();

            if (slotIcon == null || slotLock == null || buttonScript == null)
            {
                Debug.LogError($"Slot prefab thiếu thành phần (Icon/Lock/Button) ở slot {i}");
                continue;
            }

            slotIcons.Add(slotIcon);
            slotLocks.Add(slotLock);
            slotButtons.Add(buttonScript);

            // Setup nút bấm 1 lần
            Button button = buttonScript.GetComponent<Button>();
            button.onClick.AddListener(() => buttonScript.OnPrimarySlotClicked());
        }
    }

    public void ShowDeleteConfirmation(WeaponSlotButton clickedSlot)
    {
        if (activeConfirmationSlot && activeConfirmationSlot != clickedSlot)
            activeConfirmationSlot.HideDeleteButton();

        clickedSlot.ShowDeleteButton();
        activeConfirmationSlot = clickedSlot;
    }

    public void HideActiveConfirmation()
    {
        if (!activeConfirmationSlot) return;
        activeConfirmationSlot.HideDeleteButton();
        activeConfirmationSlot = null;
    }

    public void UpdateWeaponSlots(List<WeaponController> equippedWeapons)
    {
        HideActiveConfirmation();

        weaponCountText.text = $"Weapons ({equippedWeapons.Count}/{MaxSlots})";

        for (int i = 0; i < MaxSlots; i++)
        {
            var icon = slotIcons[i];
            var lockObj = slotLocks[i];
            var button = slotButtons[i].GetComponent<Button>();
            var slotButton = slotButtons[i];

            if (i < equippedWeapons.Count && equippedWeapons[i]?.weaponData != null)
            {
                var data = equippedWeapons[i].weaponData;

                icon.sprite = data.icon;
                icon.color = Color.white;
                lockObj.SetActive(false);
                button.interactable = true;
                slotButton.SetIndex(i);
            }
            else
            {
                icon.sprite = null;
                icon.color = new Color(1, 1, 1, 0.3f);
                lockObj.SetActive(true);
                button.interactable = false;
                slotButton.HideDeleteButton();
            }
        }
    }
}
