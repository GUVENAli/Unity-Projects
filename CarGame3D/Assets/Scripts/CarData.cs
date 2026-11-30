using UnityEngine;

[CreateAssetMenu(fileName = "NewCarData", menuName = "Vehicle Systems/CarData")]
public class CarData : ScriptableObject
{
    public string carName;
    public GameObject menuPreviewPrefab; // sadece görsel
    public GameObject playableCarPrefab; // with collider

    [Range(0f, 100f)] public float speedStat;
    [Range(0f, 100f)] public float handlingStat;
    
}
