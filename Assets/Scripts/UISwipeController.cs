using UnityEngine;
using UnityEngine.EventSystems;

public class UISwipeController : MonoBehaviour, IDragHandler, IEndDragHandler
{
    [Header("--- Kết Nối Hệ Thống ---")]
    public PanelManager panelManager; // Kéo _GameController vào đây

    [Header("--- Cấu Hình Vuốt ---")]
    [Tooltip("Khoảng cách vuốt tối thiểu để hệ thống nhận diện (đơn vị pixel)")]
    public float swipeThreshold = 50f;

    public void OnDrag(PointerEventData eventData)
    {
        // Hàm này bắt buộc phải có để Unity nhận diện sự kiện kéo chuột/tay
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Tính toán khoảng cách chênh lệch giữa điểm bắt đầu và điểm thả ra
        Vector2 dragDelta = eventData.pressPosition - eventData.position;

        // Kiểm tra xem người chơi vuốt theo chiều ngang (trái/phải) có đủ mạnh không
        if (Mathf.Abs(dragDelta.x) > swipeThreshold && Mathf.Abs(dragDelta.x) > Mathf.Abs(dragDelta.y))
        {
            if (dragDelta.x > 0)
            {
                // Người chơi vuốt từ PHẢI sang TRÁI -> Xem trang tiếp theo (Mẹt màu 2)
                if (panelManager != null) panelManager.SwitchToColorPalette2();
            }
            else
            {
                // Người chơi vuốt từ TRÁI sang PHẢI -> Quay lại trang cũ (Mẹt màu 1)
                if (panelManager != null) panelManager.SwitchToColorPalette1();
            }
        }
    }
}