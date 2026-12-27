using UnityEngine;

public class ShopWindow : UIWindow
{
    [Header("References")]
    [SerializeField] private WindowManager windowManager;

    public override void Open()
    {
        base.Open();

        // Sau này cập nhật:
        // - Danh sách vật phẩm
        // - Tiền của người chơi
        // - Giá vật phẩm
        // - Trạng thái đã mua
    }

    public void OnCloseButtonClicked()
    {
        if (windowManager != null)
        {
            windowManager.CloseTopWindow();
        }
    }
}