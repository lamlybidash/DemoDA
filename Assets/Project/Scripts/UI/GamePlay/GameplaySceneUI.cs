using UnityEngine;

public class GameplaySceneUI : MonoBehaviour
{
    public void OnReturnToMainMenuClicked()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError(
                "GameplaySceneUI: GameManager not found."
            );

            return;
        }

        GameManager.Instance.ReturnToMainMenu();
    }
}