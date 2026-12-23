using UnityEngine;

public enum ItemType
{
    Consumable,
    Weapon,
    Material,
    QuestItem,
}

[CreateAssetMenu(fileName = "NewItemData", menuName = "RPG System/Inventory/Item Data")]
public class ItemSO : ScriptableObject
{
    public string itemName = "Yeni Eþya";
    public ItemType itemType = ItemType.Material;
    public Sprite icon;
    [TextArea(2, 3)]
    public string description = "Karakterdeki eþyalar";

    public bool isStackable = true;
    public int maxStackSize = 99;
    public int goldValue = 10;

    public virtual void UseItem()
    {
        Debug.Log($"<color=green>[Eþya Kullanýmý] {itemName} kullanýldý!</color>");
    }
}
