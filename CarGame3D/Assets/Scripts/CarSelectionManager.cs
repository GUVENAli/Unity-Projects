using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CarSelectionManager : MonoBehaviour
{
    [SerializeField] private List<CarData> avaliableCars;
    [SerializeField] private Transform previewSpawnPoint;
    [SerializeField] private float rotationSpeed = 25f;
    [SerializeField] private TextMeshProUGUI carNameText;
    [SerializeField] private Slider speedSlider;
    [SerializeField] private Slider handlingSlider;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button startButton;
    [SerializeField] private Button nextButton;

    [SerializeField] private string gameSceneName = "GameScene";

    // Var olan input actionlar kullanýlacak: InputActionReference
    [SerializeField] private InputActionReference navigateAction;
    [SerializeField] private InputActionReference submitAction;

    private int _currentIndex = 0;
    private GameObject _currentPreviewInstance;

    public static CarData SelectedCar { get; private set; } // RAM'de sabit kalsýn: static

    private void OnEnable()
    {
        nextButton.onClick.AddListener(NextCar);
        prevButton.onClick.AddListener(PreviousCar);
        startButton.onClick.AddListener(StartGame);

        if (navigateAction != null)
        {
            navigateAction.action.Enable();
            navigateAction.action.performed += OnNavigatePerformed;
        }

        if (submitAction != null)
        {
            submitAction.action.Enable();
            submitAction.action.performed += OnSubmitPerformed;
        }
    }

    private void OnDisable()
    {
        nextButton.onClick.RemoveListener(NextCar);
        prevButton.onClick.RemoveListener(PreviousCar);
        startButton.onClick.RemoveListener(StartGame);

        if (navigateAction != null)
        {
            navigateAction.action.Disable();
            navigateAction.action.performed -= OnNavigatePerformed;
        }

        if (submitAction != null)
        {
            submitAction.action.Disable();
            submitAction.action.performed -= OnSubmitPerformed;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (avaliableCars == null || avaliableCars.Count == 0)
        {
            Debug.LogError("Araç listesi boþ");
            return;
        }
        _currentIndex = PlayerPrefs.GetInt("SelectedCarIndex", 0);

        if (_currentIndex >= avaliableCars.Count) _currentIndex = 0;

        UpdateCarDisplay();
    }

    // Update is called once per frame
    void Update()
    {
        if (_currentPreviewInstance != null)
        {
            _currentPreviewInstance.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }

    private void OnNavigatePerformed(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();

        if (input.x > 0.5f) NextCar();
        else if (input.x < -0.5f) PreviousCar();
    }

    private void OnSubmitPerformed(InputAction.CallbackContext context)
    {
        StartGame();
    }

    public void NextCar()
    {
        _currentIndex = (_currentIndex + 1) % avaliableCars.Count; // listenin sonuna geldiðinde baþa dönsün
        UpdateCarDisplay();
    }

    public void PreviousCar()
    {
        _currentIndex--;
        if (_currentIndex < 0) _currentIndex = avaliableCars.Count - 1;
        UpdateCarDisplay();
    }

    private void UpdateCarDisplay()
    {
        CarData currentCar = avaliableCars[_currentIndex];
        SelectedCar = currentCar;

        carNameText.text = currentCar.carName;
        speedSlider.value = currentCar.speedStat / 100f;
        handlingSlider.value = currentCar.handlingStat / 100f;

        if (_currentPreviewInstance != null)
        {
            Destroy(_currentPreviewInstance);
        }

        if (currentCar.menuPreviewPrefab != null)
        {
            _currentPreviewInstance = Instantiate(
                    currentCar.menuPreviewPrefab,
                    previewSpawnPoint.position,
                    previewSpawnPoint.rotation,
                    previewSpawnPoint
                );
        }
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("SelectedCarIndex", _currentIndex);
        PlayerPrefs.Save();

        SceneManager.LoadScene(gameSceneName);
    }
}
