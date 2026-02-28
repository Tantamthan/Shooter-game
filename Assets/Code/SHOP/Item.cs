using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI priceText;
    [SerializeField] TextMeshProUGUI description;
    [SerializeField] Button buyButton;

    ItemData currentItem;
    ShopManager shopManager;

    public void Setup(ItemData item, ShopManager manager)
    {
        currentItem = item;
        shopManager = manager;

        if (icon) icon.sprite = item.icon;
        if (nameText) nameText.text = item.itemName;
        if (priceText) priceText.text = item.price.ToString();
        if (description) description.text = item.description;

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() =>
        {
            if (shopManager.BuyItem(item))
                DestroySelf(); // ✅ Gọi hàm xóa object sau khi mua
        });
    }

    // ✅ Đổi tên hàm, tránh xung đột
    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    public void SetupWeapon(WeaponData weapon, ShopManager manager)
    {
        shopManager = manager;

        if (icon) icon.sprite = weapon.icon;
        if (icon.sprite == null)
            Debug.LogWarning($"⚠ Weapon {weapon.weaponName} chưa có icon hoặc sprite!");

        nameText.text = weapon.weaponName;
        priceText.text = weapon.price.ToString();
        description.text = $"Damage: {weapon.damage}\nCooldown: {weapon.cooldown}s";

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() =>
        {
            if (shopManager.BuyWeapon(weapon))
                DestroySelf(); // ✅ Xóa object sau khi mua
        });
    }
}
