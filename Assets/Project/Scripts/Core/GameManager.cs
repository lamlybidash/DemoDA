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


    // Character Selection
    public CharacterConfig SelectedCharacter { get; private set; }
    //public CharacterSkinData SelectedSkin { get; private set; }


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

    public void SetSelectedCharacter(CharacterConfig character)//, CharacterSkinData skin)
    {
        if (character == null)
        {
            Debug.LogError(
                "GameManager: Selected character is null."
            );

            return;
        }

        
        //if (skin == null)
        //{
        //    Debug.LogError(
        //        "GameManager: Selected skin is null."
        //    );

        //    return;
        //}

        SelectedCharacter = character;
        //SelectedSkin = skin;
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