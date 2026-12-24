
using UnityEngine;
using TMPro;

public class GameTimerController : MonoBehaviour
{
    [Header("Timer Settings")]
    public float startingTime = 120f;
    public TMP_Text timerText;
    public GameObject timeUpPanel;

    private float currentTime;
    private bool timerRunning = true;

    private void Start()
    {
        currentTime = startingTime;
        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (!timerRunning)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            timerRunning = false;

            UpdateTimerDisplay();

            if (timeUpPanel != null)
            {
                timeUpPanel.SetActive(true);
            }

            Time.timeScale = 0f;

            Debug.Log("TIME'S UP!");
            return;
        }

        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);

        timerText.text = string.Format(
            "TIME: {0:00}:{1:00}",
            minutes,
            seconds
        );
    }

    public void StopTimer()
    {
        timerRunning = false;
    }
}
