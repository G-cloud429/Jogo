
using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float speed = 1.5f;
    public float distance = 2f;

    private Vector3 startPosition;
    private bool movingRight = true;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.PingPong(
            Time.time * speed,
            distance
        );

        transform.position = startPosition +
            new Vector3(movement - distance / 2f, 0, 0);
    }
}
