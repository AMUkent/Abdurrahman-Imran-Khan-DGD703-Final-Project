
using UnityEngine;

public class FinishLineController : MonoBehaviour
{
    [Header("Completion Settings")]
    public GameObject completionPanel;

    private bool levelCompleted = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || levelCompleted)
            return;

        levelCompleted = true;

        // Stop the game timer
        GameTimerController timer =
            FindAnyObjectByType<GameTimerController>();

        if (timer != null)
        {
            timer.StopTimer();
        }

        // Show completion screen
        if (completionPanel != null)
        {
            completionPanel.SetActive(true);
        }

        // Pause gameplay
        Time.timeScale = 0f;

        Debug.Log("COURSE COMPLETED!");
    }
}
