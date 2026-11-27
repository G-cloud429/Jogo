
using UnityEngine;

public class TrashCollect : MonoBehaviour
{
    public int points = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance.AddPoints(points);

            Debug.Log("Lixo recolhido! +" + points);

            Destroy(gameObject);
        }
    }
}
