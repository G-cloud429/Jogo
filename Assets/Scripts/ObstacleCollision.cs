
using UnityEngine;

public class ObstacleCollision : MonoBehaviour
{
    public int penalty = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance.AddPoints(-penalty);

            Debug.Log("Cuidado! Perdeste " + penalty + " pontos!");
        }
    }
}
