using UnityEngine;

public class ExitWindow : UIWindow
{
    [Header("References")]
    [SerializeField] private WindowManager windowManager;

    public void OnConfirmButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
    }

    public void OnCancelButtonClicked()
    {
        if (windowManager != null)
        {
            windowManager.CloseTopWindow();
        }
    }
}