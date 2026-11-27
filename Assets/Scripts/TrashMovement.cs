
using UnityEngine;

public class TrashMovement : MonoBehaviour
{
    public float horizontalMovement = 0.3f;
    public float verticalMovement = 0.2f;
    public float movementSpeed = 1.5f;

    private Vector3 startPosition;
    private float randomOffset;

    void Start()
    {
        startPosition = transform.position;
        randomOffset = Random.Range(0f, 10f);
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * movementSpeed + randomOffset)
                  * horizontalMovement;

        float y = Mathf.Cos(Time.time * movementSpeed + randomOffset)
                  * verticalMovement;

        transform.position = startPosition + new Vector3(x, y, 0);
    }
}
