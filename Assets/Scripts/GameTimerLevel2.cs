
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameTimerLevel2 : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text finalScoreText;
    public GameObject gameOverPanel;

    [Header("Settings")]
    public float timeRemaining = 30f;

    private bool gameEnded = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateTimerDisplay();
    }

    void Update()
    {
        if (gameEnded) return;

        if (timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                GoToReciclar();
            }

            UpdateTimerDisplay();
        }
    }

    void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            timerText.text = "TEMPO: " +
                Mathf.CeilToInt(timeRemaining);
        }
    }

    void GoToReciclar()
    {
        if (gameEnded) return;

        gameEnded = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene("Reciclar");
    }

    public void EndGamePollution()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (finalScoreText != null)
        {
            int score = 0;

            if (ScoreManager.Instance != null)
                score = ScoreManager.Instance.CurrentScore;

            finalScoreText.text =
                "O OCEANO FICOU DEMASIADO POLUÍDO!\nPontuação: " + score;
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
