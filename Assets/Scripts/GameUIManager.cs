using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    [Header("Panel UI")]
    public GameObject gameplayHUD;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Teks Skor")]
    public TextMeshProUGUI inGameScoreText;
    public TextMeshProUGUI winScoreText;
    public TextMeshProUGUI loseScoreText;

    void Start()
    {
        if (gameplayHUD != null) gameplayHUD.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        Time.timeScale = 1f;

        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.OnScoreChanged += HandleScoreChanged;
            UpdateScoreUI(GameDataManager.Instance.currentScore);
        }
        else
        {
            UpdateScoreUI(0);
        }
    }

    void OnDestroy()
    {
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.OnScoreChanged -= HandleScoreChanged;
        }
    }

    void HandleScoreChanged(int newScore)
    {
        UpdateScoreUI(newScore);
    }

    void UpdateScoreUI(int score)
    {
        if (inGameScoreText != null)
        {
            inGameScoreText.text = "Skor: " + score;
        }
    }

    public void TriggerWin()
    {
        Cursor.lockState = CursorLockMode.None;

        int finalScore = GameDataManager.Instance != null ? GameDataManager.Instance.currentScore : 0;

        if (gameplayHUD != null) gameplayHUD.SetActive(false);
        if (winPanel != null) winPanel.SetActive(true);
        if (winScoreText != null) winScoreText.text = "Skor Akhir: " + finalScore;

        Time.timeScale = 0f;
    }

    public void TriggerLose()
    {
        Cursor.lockState = CursorLockMode.None;
        int finalScore = GameDataManager.Instance != null ? GameDataManager.Instance.currentScore : 0;

        if (gameplayHUD != null) gameplayHUD.SetActive(false);
        if (losePanel != null) losePanel.SetActive(true);
        if (loseScoreText != null) loseScoreText.text = "Skor Akhir: " + finalScore;

        Time.timeScale = 0.5f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.ResetScore();
        }
        SceneManager.LoadScene("GameplayScene");
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("WelcomeScene");
    }
}