using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UISwipeController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("--- Cấu Hình Vuốt ---")]
    [Tooltip("Độ dài tối thiểu của cú vuốt để tính là thành công (pixel)")]
    public float swipeThreshold = 50f;

    [Header("--- Sự Kiện Kích Hoạt Khi Vuốt ---")]
    // Sự kiện xảy ra khi vuốt từ phải sang trái
    public UnityEvent onSwipeLeft;

    // Sự kiện xảy ra khi vuốt từ trái sang phải
    public UnityEvent onSwipeRight;

    private Vector2 startTouchPosition;
    private Vector2 endTouchPosition;

    // Bắt tọa độ khi bắt đầu ấn chuột/chạm tay vào bảng này
    public void OnPointerDown(PointerEventData eventData)
    {
        startTouchPosition = eventData.position;
    }

    // Bắt tọa độ khi buông tay ra khỏi bảng này
    public void OnPointerUp(PointerEventData eventData)
    {
        endTouchPosition = eventData.position;
        DetectSwipe();
    }

    private void DetectSwipe()
    {
        float swipeDistanceX = endTouchPosition.x - startTouchPosition.x;

        // Nếu cú vuốt đủ dài
        if (Mathf.Abs(swipeDistanceX) > swipeThreshold)
        {
            if (swipeDistanceX < 0)
            {
                // Gọi các hàm được cài đặt ở mục On Swipe Left
                onSwipeLeft?.Invoke();
            }
            else if (swipeDistanceX > 0)
            {
                // Gọi các hàm được cài đặt ở mục On Swipe Right
                onSwipeRight?.Invoke();
            }
        }
    }
}