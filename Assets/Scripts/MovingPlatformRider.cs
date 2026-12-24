
using UnityEngine;

public class MovingPlatformRider : MonoBehaviour
{
    private Rigidbody2D playerRb;
    private Vector2 platformMovement;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.name != "MovingPlatform")
            return;

        Rigidbody2D platformRb =
            collision.gameObject.GetComponent<Rigidbody2D>();

        if (platformRb != null)
        {
            platformMovement = platformRb.linearVelocity;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "MovingPlatform")
        {
            platformMovement = Vector2.zero;
        }
    }

    private void FixedUpdate()
    {
        if (playerRb != null && platformMovement != Vector2.zero)
        {
            playerRb.position += platformMovement * Time.fixedDeltaTime;
        }
    }
}
