using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsWindow : UIWindow
{
    [Header("References")]
    [SerializeField] private WindowManager windowManager;

    [Header("Music")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private TMP_Text musicValueText;

    [Header("Sound Effects")]
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text sfxValueText;

    private void Start()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.AddListener(OnMusicChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        }
    }

    public override void Open()
    {
        base.Open();

        RefreshSettings();
    }

    private void RefreshSettings()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        AudioSettingsManager audioSettings =
            GameManager.Instance.AudioSettings;

        if (audioSettings == null)
        {
            return;
        }

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(
                audioSettings.MusicVolume
            );
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(
                audioSettings.SfxVolume
            );
        }

        UpdateMusicText(audioSettings.MusicVolume);
        UpdateSfxText(audioSettings.SfxVolume);
    }

    private void OnMusicChanged(float value)
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.AudioSettings.SetMusicVolume(value);

        UpdateMusicText(value);
    }

    private void OnSfxChanged(float value)
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.AudioSettings.SetSfxVolume(value);

        UpdateSfxText(value);
    }

    private void UpdateMusicText(float value)
    {
        if (musicValueText != null)
        {
            musicValueText.text =
                Mathf.RoundToInt(value * 100f) + "%";
        }
    }

    private void UpdateSfxText(float value)
    {
        if (sfxValueText != null)
        {
            sfxValueText.text =
                Mathf.RoundToInt(value * 100f) + "%";
        }
    }

    public void OnCloseButtonClicked()
    {
        if (windowManager != null)
        {
            windowManager.CloseTopWindow();
        }
    }

    private void OnDestroy()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveListener(
                OnMusicChanged
            );
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveListener(
                OnSfxChanged
            );
        }
    }
}