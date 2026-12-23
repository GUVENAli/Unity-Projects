using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "RPG System/Inventory/Weapon Data")]
public class WeaponSO : ItemSO
{
    public float damage = 30f;
    public float attackCooldown = 0.8f;

    [Range(0f, 100f)]
    public float criticalChance = 15f;
    public float criticalMultiplier = 2f;

    public float CalculateFinalDamage()
    {
        float roll = Random.Range(0f, 100f);
        if (roll <= criticalChance)
        {
            float finalDamage = damage * criticalMultiplier;
            Debug.Log($"[Kritik Vuruþ] {itemName} kritik vuruþ yaptý! Hasar: {finalDamage}");
            return finalDamage;
        }
        else
        {
            Debug.Log($"[Normal Vuruþ] {itemName} normal vuruþ yaptý. Hasar: {damage}");
            return damage;
        }
    }
    public override void UseItem()
    {
        Debug.Log($"<color=red>[Silah Kuþanýldý] {itemName} eline aldý!{damage} hasar verdi!</color>");
    }
}
