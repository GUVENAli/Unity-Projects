using UnityEngine;

public class GameSceneInitializer : MonoBehaviour
{
    [SerializeField] private Transform playerSpawnPoint;

    [SerializeField] private CarData fallBackCar;

    private void Awake()
    {
        CarData carToSpawn = CarSelectionManager.SelectedCar != null ? CarSelectionManager.SelectedCar : fallBackCar;

        if (carToSpawn != null && carToSpawn.playableCarPrefab != null)
        {
            Instantiate(carToSpawn.playableCarPrefab, playerSpawnPoint.position, playerSpawnPoint.rotation);
        }
        else
        {
            Debug.LogError("Araç bulunamadý! Fallback Car atamasý yapýn");
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
