
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public float timeRemaining = 30f;

    private bool gameEnded = false;

    void Update()
    {
        if (gameEnded) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            gameEnded = true;

            Debug.Log("FIM DE JOGO!");
        }

        timerText.text = "TEMPO: " +
                         Mathf.CeilToInt(timeRemaining);
    }
}
