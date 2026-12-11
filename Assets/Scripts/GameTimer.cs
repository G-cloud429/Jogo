
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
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
                GoToLevel2();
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

    void GoToLevel2()
    {
        if (gameEnded) return;

        gameEnded = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene("Level2");
    }

    public void EndGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        ShowFinalScore("TEMPO ESGOTADO!");
    }

    public void EndGamePollution()
    {
        if (gameEnded) return;

        gameEnded = true;

        ShowFinalScore("O OCEANO FICOU DEMASIADO POLUÍDO!");
    }

    void ShowFinalScore(string message)
    {
        if (finalScoreText != null)
        {
            int score = 0;

            if (ScoreManager.Instance != null)
                score = ScoreManager.Instance.CurrentScore;

            finalScoreText.text =
                message + "\nPontuação: " + score;
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        PlayerMovement player =
            FindAnyObjectByType<PlayerMovement>();

        if (player != null)
            player.enabled = false;

        TrashSpawner spawner =
            FindAnyObjectByType<TrashSpawner>();

        if (spawner != null)
            spawner.enabled = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
