using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance;

    [Header("Panel UI")]
    public GameObject gameplayHUD;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Teks Skor")]
    public TextMeshProUGUI inGameScoreText;
    public TextMeshProUGUI winScoreText;
    public TextMeshProUGUI loseScoreText;

    private int currentScore = 0;

    void Awake() // Tambahkan Awake() sebelum Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Langsung mulai gameplay tanpa Welcome Panel
        gameplayHUD.SetActive(true);
        winPanel.SetActive(false);
        losePanel.SetActive(false);

        currentScore = 0;
        UpdateScoreUI();
        Time.timeScale = 1f;
    }

    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        inGameScoreText.text = "Skor: " + currentScore;
    }

    public void TriggerWin()
    {
        gameplayHUD.SetActive(false);
        winPanel.SetActive(true);
        winScoreText.text = "Skor Akhir: " + currentScore;
        Time.timeScale = 0f;
    }

    public void TriggerLose()
    {
        gameplayHUD.SetActive(false);
        losePanel.SetActive(true);
        loseScoreText.text = "Skor Akhir: " + currentScore;
        Time.timeScale = 0.5f;
    }

    // Hubungkan ke tombol Retry / Play Again (mengulang scene Gameplay)
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("WelcomeScene");
    }

    // Hubungkan ke tombol Home / Main Menu (kembali ke scene MainMenu)
    public void BackToMainMenu()
    {
        Time.timeScale = 1f; // Wajib dikembalikan ke 1 sebelum pindah scene
        SceneManager.LoadScene("WelcomeScene");
    }
}