
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 currentCheckpoint;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentCheckpoint = transform.position;
    }

    public void SetCheckpoint(Vector3 checkpointPosition)
    {
        currentCheckpoint = checkpointPosition;
        Debug.Log("Checkpoint reached!");
    }

    public void Respawn()
    {
        transform.position = currentCheckpoint;

        rb.linearVelocity = Vector2.zero;
    }
}
