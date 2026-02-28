using UnityEngine;

[CreateAssetMenu(menuName = "CREATER ITEM/ShopItem")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public int price;

    [TextArea] public string description;

    // Stats (có thể mở rộng thêm)
    public float maxHP = 0f;
    public float armor = 0f;
    public float dodgeChance = 0f;
    public float moveSpeed = 0f;

    public float meleeDamage = 0f;
    public float rangedDamage = 0f;
    public float attackSpeed = 0f;
    public float dameMultiplier = 0f;
    public float criticalChance = 0f;
    public float Range = 0f;
    public float lifeSteal = 0;
    public float healPerHit = 0f;
}
