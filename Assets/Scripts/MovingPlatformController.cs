
using UnityEngine;

public class MovingPlatformController : MonoBehaviour
{
    public float moveDistance = 2f;
    public float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
    }

    private void FixedUpdate()
    {
        float movement = Mathf.PingPong(
            Time.time * moveSpeed,
            moveDistance
        );

        Vector2 targetPosition = startPosition +
            Vector2.up * movement;

        rb.MovePosition(targetPosition);
    }
}
