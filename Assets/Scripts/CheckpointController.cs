
using UnityEngine;

public class CheckpointController : MonoBehaviour
{
    private bool activated = false;
    private SpriteRenderer spriteRenderer;

    [Header("Checkpoint Colours")]
    public Color inactiveColor = Color.white;
    public Color activatedColor = new Color32(255, 116, 62, 255);

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            spriteRenderer.color = inactiveColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || activated)
            return;

        activated = true;

        PlayerRespawn player =
            other.GetComponent<PlayerRespawn>();

        if (player != null)
        {
            player.SetCheckpoint(transform.position);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = activatedColor;
        }

        Debug.Log("CHECKPOINT ACTIVATED!");
    }
}
