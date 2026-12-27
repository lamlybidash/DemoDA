using System.Collections.Generic;
using UnityEngine;

public class WindowManager : MonoBehaviour
{
    private readonly List<UIWindow> openedWindows =
        new List<UIWindow>();

    public int OpenedWindowCount => openedWindows.Count;

    public void OpenWindow(UIWindow window)
    {
        if (window == null)
        {
            Debug.LogWarning("WindowManager: Window is null.");
            return;
        }

        if (openedWindows.Contains(window))
        {
            return;
        }

        // Ẩn cửa sổ đang nằm trên cùng.
        if (openedWindows.Count > 0)
        {
            UIWindow currentWindow =
                openedWindows[openedWindows.Count - 1];

            currentWindow.Close();
        }

        openedWindows.Add(window);
        window.Open();
    }

    public void CloseTopWindow()
    {
        if (openedWindows.Count == 0)
        {
            return;
        }

        int lastIndex = openedWindows.Count - 1;

        UIWindow currentWindow = openedWindows[lastIndex];

        openedWindows.RemoveAt(lastIndex);

        if (currentWindow != null)
        {
            currentWindow.Close();
        }

        // Hiện lại cửa sổ trước đó.
        if (openedWindows.Count > 0)
        {
            UIWindow previousWindow =
                openedWindows[openedWindows.Count - 1];

            if (previousWindow != null)
            {
                previousWindow.Open();
            }
        }
    }

    public void CloseAllWindows()
    {
        for (int i = openedWindows.Count - 1; i >= 0; i--)
        {
            if (openedWindows[i] != null)
            {
                openedWindows[i].Close();
            }
        }

        openedWindows.Clear();
    }
}