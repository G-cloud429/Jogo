
using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float speed = 2f;
    public float directionChangeTime = 2f;
    public float rotationAmount = 8f;

    private Vector2 direction;
    private float timer;
    private Vector3 minBounds;
    private Vector3 maxBounds;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        ChangeDirection();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= directionChangeTime)
        {
            ChangeDirection();
        }

        transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World
        );

        KeepInsideScreen();

        float tilt = direction.x * rotationAmount;

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.Euler(0, 0, -tilt),
            Time.deltaTime * 2f
        );
    }

    void ChangeDirection()
    {
        direction = Random.insideUnitCircle.normalized;
        timer = 0f;
    }

    void KeepInsideScreen()
    {
        Vector3 position = transform.position;

        Vector3 bottomLeft = mainCamera.ViewportToWorldPoint(
            new Vector3(0, 0, -mainCamera.transform.position.z)
        );

        Vector3 topRight = mainCamera.ViewportToWorldPoint(
            new Vector3(1, 1, -mainCamera.transform.position.z)
        );

        float margin = 0.5f;

        if (position.x < bottomLeft.x + margin)
            direction.x = Mathf.Abs(direction.x);

        if (position.x > topRight.x - margin)
            direction.x = -Mathf.Abs(direction.x);

        if (position.y < bottomLeft.y + margin)
            direction.y = Mathf.Abs(direction.y);

        if (position.y > topRight.y - margin)
            direction.y = -Mathf.Abs(direction.y);

        direction.Normalize();
    }
}
