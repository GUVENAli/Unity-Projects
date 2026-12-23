using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManagerController : MonoBehaviour
{
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [SerializeField] private Button backButton;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private string gameSceneName = "GameScene";
    private const string SAVED_LEVEL_KEY = "SavedLevel";
    private InputAction cancelAction;

    private void Awake()
    {
        cancelAction = new InputAction("Cancel", binding:"<Keyboard>/escape");
        cancelAction.AddBinding("<Gamepad>/buttonEast");
    }

    private void OnEnable()
    {
        cancelAction?.Enable();
        cancelAction.performed += OnCancelPerformed;
    }


    private void OnDisable()
    {
        cancelAction.performed -= OnCancelPerformed;
        cancelAction?.Disable();
    }

    private void OnCancelPerformed(InputAction.CallbackContext context)
    {
        cancelAction.performed -= OnCancelPerformed;
        cancelAction?.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gamePanel.SetActive(true);
        settingsPanel.SetActive(false);

        bool hasSave = PlayerPrefs.HasKey(SAVED_LEVEL_KEY);

        continueButton.interactable = hasSave;

        newGameButton.onClick.AddListener(OnNewGameClicked);
        continueButton.onClick.AddListener(OnContinueClicked);
        settingsButton.onClick.AddListener(OnSettingsClicked);
        quitButton.onClick.AddListener(OnQuitClicked);
        backButton.onClick.AddListener(OnBackClicked);

        musicSlider.value = PlayerPrefs.GetFloat("MusicVol", 0.75f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVol", 0.75f);

        musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);

        SelectUIElement(newGameButton.gameObject);
    }

    private void SelectUIElement(GameObject element)
    {
        if (EventSystem.current != null && element != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(element);
        }
    }

    private void OnSFXSliderChanged(float value)
    {
        if (AudioManagerController.Instance != null)
        {
            AudioManagerController.Instance.SetSFXVolume(value);
        }
    }

    private void OnMusicSliderChanged(float value)
    {
        if (AudioManagerController.Instance != null)
        {
            AudioManagerController.Instance.SetMusicVolume(value);
        }
    }

    private void OnBackClicked()
    {
        settingsPanel.SetActive(false);
        gamePanel.SetActive(true);
        SelectUIElement(newGameButton.gameObject);
    }

    private void OnQuitClicked()
    {
        Application.Quit();
    }

    private void OnNewGameClicked()
    {
        PlayerPrefs.DeleteKey("SavedGameData");
        PlayerPrefs.SetString(SAVED_LEVEL_KEY, gameSceneName);
        PlayerPrefs.Save();
        SceneManager.LoadScene(gameSceneName);
    }

    private void OnContinueClicked()
    {
        if (PlayerPrefs.HasKey(SAVED_LEVEL_KEY))
        {
            string sceneToLoad = PlayerPrefs.GetString(SAVED_LEVEL_KEY);
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    private void OnSettingsClicked()
    {
        gamePanel.SetActive(false);
        settingsPanel.SetActive(true);

        SelectUIElement(musicSlider.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
