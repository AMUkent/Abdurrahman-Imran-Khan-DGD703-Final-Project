
using UnityEngine;

public class MovingSawController : MonoBehaviour
{
    public float moveDistance = 3f;
    public float moveSpeed = 2f;
    public bool moveVertically = false;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float movement = Mathf.PingPong(
            Time.time * moveSpeed,
            moveDistance
        );

        Vector3 direction = moveVertically
            ? Vector3.up
            : Vector3.right;

        transform.position = startPosition +
            direction * movement;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerRespawn player =
                other.GetComponent<PlayerRespawn>();

            if (player != null)
            {
                player.Respawn();
            }
        }
    }
}
