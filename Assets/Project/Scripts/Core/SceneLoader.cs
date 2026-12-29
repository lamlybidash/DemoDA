using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string gameplaySceneName = "Gameplay";
    [SerializeField] private string characterSelectionSceneName = "CharacterSelection";

    [Header("Loading Settings")]
    [SerializeField, Min(0f)]
    private float minimumLoadingTime = 1.5f;

    [Header("References")]
    [SerializeField] private LoadingUI loadingUI;

    private bool isLoading;

    public bool IsLoading => isLoading;

    public event Action<string> OnSceneLoaded;

    public void Initialize()
    {
        if (loadingUI != null)
        {
            loadingUI.Initialize();
        }
    }

    public void LoadMainMenu()
    {
        LoadScene(mainMenuSceneName);
    }

    public void LoadGameplay()
    {
        LoadScene(gameplaySceneName);
    }

    public void LoadScene(string sceneName)
    {
        if (isLoading)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("SceneLoader: Scene name is empty.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"SceneLoader: Cannot load scene '{sceneName}'. " +
                "Check Build Settings."
            );

            return;
        }

        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        isLoading = true;

        float elapsedTime = 0f;

        if (loadingUI != null)
        {
            loadingUI.Show();
            loadingUI.SetProgress(0f);
        }

        // Cho giao diện Loading có thời gian hiển thị.
        yield return null;

        // Bắt đầu tải Scene ngầm.
        AsyncOperation operation =
            SceneManager.LoadSceneAsync(sceneName);

        if (operation == null)
        {
            Debug.LogError(
                $"SceneLoader: Failed to load '{sceneName}'."
            );

            if (loadingUI != null)
            {
                loadingUI.Hide();
            }

            isLoading = false;
            yield break;
        }

        // Không cho Unity chuyển Scene ngay lập tức.
        operation.allowSceneActivation = false;

        // Fake loading theo thời gian.
        while (elapsedTime < minimumLoadingTime)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float fakeProgress = Mathf.Clamp01(
                elapsedTime / minimumLoadingTime
            );

            if (loadingUI != null)
            {
                loadingUI.SetProgress(fakeProgress);
            }

            yield return null;
        }

        // Nếu Scene thực tế vẫn chưa tải xong,
        // giữ thanh Loading ở mức 99%.
        while (operation.progress < 0.9f)
        {
            if (loadingUI != null)
            {
                loadingUI.SetProgress(0.99f);
            }

            yield return null;
        }

        // Đảm bảo thanh Loading đạt 100%.
        if (loadingUI != null)
        {
            loadingUI.SetProgress(1f);
        }

        yield return null;

        // Kích hoạt Scene mới.
        operation.allowSceneActivation = true;

        while (!operation.isDone)
        {
            yield return null;
        }

        // Chờ Scene mới khởi tạo.
        yield return null;

        if (loadingUI != null)
        {
            loadingUI.Hide();
        }

        isLoading = false;

        OnSceneLoaded?.Invoke(sceneName);
    }

    public void LoadCharacterSelection()
    {
        LoadScene(characterSelectionSceneName);
    }
}