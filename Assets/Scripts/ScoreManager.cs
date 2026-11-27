
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public TMP_Text scoreText;

    private int score = 0;

    // Permite consultar a pontuação atual
    public int CurrentScore
    {
        get { return score; }
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateScore();
    }

    public void AddPoints(int points)
    {
        score += points;

        if (score < 0)
        {
            score = 0;
        }

        UpdateScore();
    }

    void UpdateScore()
    {
        scoreText.text = "PONTOS: " + score.ToString("000");
    }
}
