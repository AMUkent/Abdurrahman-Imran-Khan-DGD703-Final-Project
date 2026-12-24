
using UnityEngine;
using TMPro;
using System.Collections;

public class BuffNotificationUI : MonoBehaviour
{
    [Header("Notification References")]
    public GameObject notificationPanel;
    public TMP_Text titleText;
    public TMP_Text descriptionText;

    private Coroutine notificationCoroutine;

    private void Start()
    {
        notificationPanel.SetActive(false);
    }

    public void ShowNotification(
        string title,
        string description,
        Color titleColor,
        float duration)
    {
        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        notificationCoroutine = StartCoroutine(
            ShowNotificationRoutine(
                title,
                description,
                titleColor,
                duration
            )
        );
    }

    private IEnumerator ShowNotificationRoutine(
        string title,
        string description,
        Color titleColor,
        float duration)
    {
        notificationPanel.SetActive(true);

        titleText.text = title;
        descriptionText.text = description;
        titleText.color = titleColor;

        yield return new WaitForSeconds(duration);

        notificationPanel.SetActive(false);
        notificationCoroutine = null;
    }
}
