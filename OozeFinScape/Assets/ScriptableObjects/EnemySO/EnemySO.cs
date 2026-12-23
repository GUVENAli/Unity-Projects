using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "RPG System/Enemy Data")]
public class EnemySO : ScriptableObject
{
    public string enemyName = "Yeni Düþman";
    [TextArea(2, 4)]
    public string description = "Zaman dolduðunda ortama giren düþman";
    public Sprite enemyIcon;

    public float maxHealth = 100f;
    public float moveSpeed = 2.5f;
    public float chaseSpeed = 3.5f;
    public float baseDamage = 15f;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public Color color = Color.red;

    public float armor = 0f;
    public float maxMana = 0f;

    [Header("Görüþ ve Devriye Ayarlarý")]
    public float viewRadius = 10f;      // Görüþ yarýçapý
    [Range(0, 360)]
    public float viewAngle = 90f;       // Önündeki kaç derecelik açýyý görür?

    public RuntimeAnimatorController animatorController;
}
