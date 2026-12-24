
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class SettingsController : MonoBehaviour
{
    [Header("Settings Panel")]
    public GameObject settingsPanel;
    public CanvasGroup panelGroup;
    public RectTransform panelTransform;

    [Header("Settings Controls")]
    public Slider volumeSlider;
    public Toggle musicToggle;
    public TMP_Dropdown qualityDropdown;

    [Header("Audio")]
    public AudioSource musicSource;

    private Tween fadeTween;

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.AddListener(SetVolume);
            SetVolume(volumeSlider.value);
        }

        if (musicToggle != null)
        {
            musicToggle.onValueChanged.AddListener(SetMusic);
            SetMusic(musicToggle.isOn);
        }

        if (qualityDropdown != null)
        {
            qualityDropdown.onValueChanged.AddListener(SetQuality);
            SetQuality(qualityDropdown.value);
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel == null || panelGroup == null)
            return;

        if (fadeTween != null)
            fadeTween.Kill();

        settingsPanel.SetActive(true);

        panelGroup.alpha = 0f;

        fadeTween = panelGroup.DOFade(1f, 0.3f)
            .SetUpdate(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel == null || panelGroup == null)
            return;

        if (fadeTween != null)
            fadeTween.Kill();

        fadeTween = panelGroup.DOFade(0f, 0.2f)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                if (settingsPanel != null)
                    settingsPanel.SetActive(false);
            });
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
    }

    public void SetMusic(bool enabled)
    {
        if (musicSource != null)
            musicSource.mute = !enabled;
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index);
    }

    private void OnDestroy()
    {
        if (fadeTween != null)
            fadeTween.Kill();
    }
}
