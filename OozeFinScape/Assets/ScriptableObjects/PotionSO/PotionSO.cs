using UnityEngine;

[CreateAssetMenu(fileName = "NewPotionData", menuName = "RPG System/Inventory/Potion Data")]
public class PotionSO : ItemSO
{
    public float healAmount = 40f;

    public override void UseItem()
    {
        Debug.Log($"<color=green>[Ýksir Kullanýldý] {itemName} kullanýldý ve {healAmount} can yenilendi!</color>");
    }
}
