
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using TMPro;

public class SplashController : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform logo;
    public Image loadingBar;
    public TMP_Text loadingText;
    public CanvasGroup canvasGroup;

    [Header("Animation Settings")]
    public float logoAnimationDuration = 1f;
    public float loadingDuration = 4f;
    public float fadeDuration = 1f;

    private void Start()
    {
        // Prepare the screen
        loadingBar.fillAmount = 0f;
        canvasGroup.alpha = 1f;
        logo.localScale = Vector3.zero;

        // Create animation sequence
        Sequence sequence = DOTween.Sequence();

        // Animate logo
        sequence.Append(
            logo.DOScale(Vector3.one, logoAnimationDuration)
                .SetEase(Ease.OutBack)
        );

        // Fill loading bar
        sequence.Append(
            loadingBar.DOFillAmount(1f, loadingDuration)
                .SetEase(Ease.Linear)
        );

        // Completion animation
        sequence.AppendCallback(() =>
        {
            if (loadingText != null)
                loadingText.text = "DONE!";

            logo.DOPunchScale(
                Vector3.one * 0.15f,
                0.5f,
                5,
                0.5f
            );
        });

        sequence.AppendInterval(0.7f);

        // Fade out the entire screen
        sequence.Append(
            canvasGroup.DOFade(0f, fadeDuration)
        );

        // Open Main Menu
        sequence.AppendCallback(() =>
        {
            SceneManager.LoadScene("MainMenu");
        });
    }
}
