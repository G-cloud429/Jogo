
using UnityEngine;

public class TrashCollect : MonoBehaviour
{
    public int points = 10;

    public float pollutionDelay = 8f;
    public float pollutionAmount = 10f;
    public float pollutionReduction = 5f;

    private float timer = 0f;
    private bool pollutionAdded = false;
    private bool collected = false;

    void Update()
    {
        if (collected || pollutionAdded)
            return;

        timer += Time.deltaTime;

        if (timer >= pollutionDelay)
        {
            PollutionManager.Instance.AddPollution(pollutionAmount);

            pollutionAdded = true;

            Debug.Log("O lixo abandonado começou a poluir o oceano!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            ScoreManager.Instance.AddPoints(points);

            if (pollutionAdded)
            {
                PollutionManager.Instance.ReducePollution(pollutionAmount);
            }
            else
            {
                PollutionManager.Instance.ReducePollution(pollutionReduction);
            }

            Debug.Log("Lixo recolhido! +" + points + " pontos");

            Destroy(gameObject);
        }
    }
}
