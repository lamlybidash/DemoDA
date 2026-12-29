using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private WindowManager windowManager;

    [Header("Windows")]
    [SerializeField] private ShopWindow shopWindow;
    [SerializeField] private SettingsWindow settingsWindow;
    [SerializeField] private ExitWindow exitWindow;

    [Header("Audio")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip buttonClickSfx;

    private void Start()
    {
        InitializeWindows();
        PlayMainMenuMusic();
    }

    private void InitializeWindows()
    {
        if (shopWindow != null)
        {
            shopWindow.Close();
        }

        if (settingsWindow != null)
        {
            settingsWindow.Close();
        }

        if (exitWindow != null)
        {
            exitWindow.Close();
        }
    }

    private void PlayMainMenuMusic()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        if (mainMenuMusic != null)
        {
            GameManager.Instance.AudioSettings.PlayMusic(
                mainMenuMusic
            );
        }
    }

    private void PlayButtonSound()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        if (buttonClickSfx != null)
        {
            GameManager.Instance.AudioSettings.PlaySfx(
                buttonClickSfx
            );
        }
    }

    public void OnStartButtonClicked()
    {
        PlayButtonSound();

        if (GameManager.Instance == null)
        {
            Debug.LogError("MainMenuUI: GameManager not found.");
            return;
        }

        if (GameManager.Instance.SceneLoader == null)
        {
            Debug.LogError("MainMenuUI: SceneLoader not found.");
            return;
        }

        GameManager.Instance.SceneLoader
            .LoadCharacterSelection();
    }

    public void OnShopButtonClicked()
    {
        PlayButtonSound();
        if(windowManager == null)
        {
            Debug.LogError("MainMenuUI: WindowManager not found.");
            return;
        }
        if (shopWindow == null)
        {
            Debug.LogError("MainMenuUI: ShopWindow not found.");
            return;
        }

        if (windowManager != null && shopWindow != null)
        {
            Debug.Log("MainMenuUI: Open Shop Window !");
            windowManager.OpenWindow(shopWindow);
        }
    }

    public void OnSettingsButtonClicked()
    {
        PlayButtonSound();

        if (windowManager != null && settingsWindow != null)
        {
            windowManager.OpenWindow(settingsWindow);
        }
    }

    public void OnExitButtonClicked()
    {
        PlayButtonSound();

        if (windowManager != null && exitWindow != null)
        {
            windowManager.OpenWindow(exitWindow);
        }
    }

    public void OnBackButtonClicked()
    {
        if (windowManager != null &&
            windowManager.OpenedWindowCount > 0)
        {
            PlayButtonSound();
            windowManager.CloseTopWindow();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HandleBackAction();
        }
    }

    private void HandleBackAction()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.SceneLoader.IsLoading)
        {
            return;
        }

        if (windowManager == null)
        {
            return;
        }

        if (windowManager.OpenedWindowCount > 0)
        {
            windowManager.CloseTopWindow();
        }
        else if (exitWindow != null)
        {
            windowManager.OpenWindow(exitWindow);
        }
    }
}