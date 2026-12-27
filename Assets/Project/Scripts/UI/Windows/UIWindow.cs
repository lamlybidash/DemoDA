using UnityEngine;

public class UIWindow : MonoBehaviour
{
    [Header("Window Settings")]
    [SerializeField] private GameObject windowContent;

    public bool IsOpen { get; private set; }

    protected virtual void Awake()
    {
        if (windowContent == null)
        {
            windowContent = gameObject;
        }
    }

    public virtual void Open()
    {
        IsOpen = true;
        windowContent.SetActive(true);
    }

    public virtual void Close()
    {
        IsOpen = false;
        windowContent.SetActive(false);
    }
}