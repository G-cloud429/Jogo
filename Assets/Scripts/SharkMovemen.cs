
using UnityEngine;

public class SharkMovement : MonoBehaviour
{
    public float speed = 2f;
    public float horizontalDistance = 3f;
    public float verticalAmplitude = 0.15f;
    public float verticalSpeed = 2f;

    private Vector3 startPosition;
    private float direction = 1f;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.PingPong(
            Time.time * speed,
            horizontalDistance * 2
        ) - horizontalDistance;

        float vertical = Mathf.Sin(Time.time * verticalSpeed)
                         * verticalAmplitude;

        transform.position = new Vector3(
            startPosition.x + movement,
            startPosition.y + vertical,
            startPosition.z
        );

        float newDirection = Mathf.Cos(Time.time * speed) >= 0 ? 1f : -1f;

        if (newDirection != direction)
        {
            direction = newDirection;

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * direction;
            transform.localScale = scale;
        }
    }
}
