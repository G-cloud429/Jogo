
using UnityEngine;

public class VictoryMessage : MonoBehaviour
{
    public GameObject victoryText;

    void Start()
    {
        victoryText.SetActive(false);
    }

    void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Trash").Length == 0)
        {
            victoryText.SetActive(true);
        }
    }
}
