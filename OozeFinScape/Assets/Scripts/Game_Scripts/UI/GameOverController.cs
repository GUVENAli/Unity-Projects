using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private Button gameOverButton;

    private void Awake()
    {
        if( gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        GameEvent.OnGameOver += ShowGameOverPanel;
        gameOverButton?.onClick.AddListener(RestartGame);
    }
    private void OnDisable()
    {
        GameEvent.OnGameOver -= ShowGameOverPanel;
        gameOverButton?.onClick.RemoveListener(RestartGame);
    }

    private void ShowGameOverPanel(bool isWin)
    {
        gameOverPanel.SetActive(true);
        gameOverText.text = isWin ? "Gizli Nesneyi Buldun! Kazandýn!" : "Öldün! Oyun Bitti.";

        Time.timeScale = 0f; // Oyunu durdur

        // Fare imlecini görünür ve serbest yap (3D FPS/TPS ise týklayabilmek için)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void RestartGame()
    {
        Time.timeScale = 1f; // Zamaný tekrar baþlatmayý unutma
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
