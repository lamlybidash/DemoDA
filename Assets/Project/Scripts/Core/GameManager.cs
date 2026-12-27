using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Managers")]
    [SerializeField] private SceneLoader sceneLoader;
    [SerializeField] private AudioSettingsManager audioSettingsManager;

    public SceneLoader SceneLoader => sceneLoader;

    public AudioSettingsManager AudioSettings => audioSettingsManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        if (sceneLoader != null)
        {
            sceneLoader.Initialize();
        }
        else
        {
            Debug.LogError("GameManager: SceneLoader is missing.");
        }

        if (audioSettingsManager != null)
        {
            audioSettingsManager.Initialize();
        }
        else
        {
            Debug.LogWarning(
                "GameManager: AudioSettingsManager is missing."
            );
        }
    }

    private void Start()
    {
        if (sceneLoader != null)
        {
            sceneLoader.LoadMainMenu();
        }
    }

    public void StartGame()
    {
        if (sceneLoader != null)
        {
            sceneLoader.LoadGameplay();
        }
    }

    public void ReturnToMainMenu()
    {
        if (sceneLoader != null)
        {
            sceneLoader.LoadMainMenu();
        }
    }

    public void QuitGame()
    {
        Debug.Log("GameManager: Quit game.");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}