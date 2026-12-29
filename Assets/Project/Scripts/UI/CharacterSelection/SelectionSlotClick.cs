using UnityEngine;
using UnityEngine.EventSystems;

public class SelectionSlotClick :
    MonoBehaviour,
    IPointerClickHandler
{
    [SerializeField]
    private CharacterSelectionUI selectionUI;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (selectionUI == null)
        {
            return;
        }

        if (gameObject.name.StartsWith("char"))
        {
            selectionUI.OnCharacterSlotClicked(gameObject.name);
        }
        else if (gameObject.name.StartsWith("sk"))
        {
            Debug.Log($"Skin slot clicked: {gameObject.name}");
            selectionUI.OnSkinSlotClicked(gameObject.name);
        }
    }
}