using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectionItemUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private Image avatarImage;
    [SerializeField] private GameObject selectionBorder;
    [SerializeField] private GameObject lockOverlay;
    [SerializeField] private TMP_Text nameText;

    private Action onClicked;
    private bool isUnlocked;

    private void Awake()
    {
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClicked);
        }
    }

    public void Setup(
        Sprite avatar,
        string displayName,
        bool unlocked,
        Action callback)
    {
        onClicked = callback;
        isUnlocked = unlocked;

        if (avatarImage != null)
        {
            avatarImage.sprite = avatar;
            avatarImage.enabled = avatar != null;
        }

        if (nameText != null)
        {
            nameText.text = displayName;
        }

        if (lockOverlay != null)
        {
            lockOverlay.SetActive(!unlocked);
        }

        if (button != null)
        {
            button.interactable = unlocked;
        }

        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        if (selectionBorder != null)
        {
            selectionBorder.SetActive(selected);
        }
    }

    private void OnButtonClicked()
    {
        if (!isUnlocked)
        {
            return;
        }

        onClicked?.Invoke();
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClicked);
        }
    }
}