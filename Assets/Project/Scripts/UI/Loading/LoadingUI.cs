using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject loadingContent;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private TMP_Text loadingText;

    public void Initialize()
    {
        if (progressSlider != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = 1f;
        }

        Hide();
    }

    public void Show()
    {
        if (loadingContent != null)
        {
            loadingContent.SetActive(true);
        }

        SetProgress(0f);

        if (loadingText != null)
        {
            loadingText.text = "Loading...";
        }
    }

    public void Hide()
    {
        if (loadingContent != null)
        {
            loadingContent.SetActive(false);
        }
    }

    public void SetProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);

        if (progressSlider != null)
        {
            progressSlider.value = progress;
        }

        if (progressText != null)
        {
            int percentage = Mathf.RoundToInt(progress * 100f);
            progressText.text = percentage + "%";
        }
    }
}