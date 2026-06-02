using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BroomController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Image broomImage;

    [Header("--- Danh Sách Ảnh Chổi Màu ---")]
    public Sprite[] broomSprites; // 9 ảnh chổi dính mực tương ứng

    [Header("--- Cài Đặt Khoảng Cách ---")]
    public float checkRadius = 150f; // Bán kính nhận màu quanh cái bát

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        broomImage = GetComponent<Image>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 0.8f;
        transform.SetAsLastSibling(); // Đưa chổi lên lớp trên cùng để không bị che khuất
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 1. Tính toán vị trí mới dựa theo chuột/tay vuốt
        Vector3 newPosition = rectTransform.anchoredPosition + eventData.delta / canvas.scaleFactor;

        // 2. Giới hạn tọa độ chổi luôn nằm trong khung viền Canvas màn hình
        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        float minX = (-canvasRect.rect.width / 2f) + (rectTransform.rect.width / 2f);
        float maxX = (canvasRect.rect.width / 2f) - (rectTransform.rect.width / 2f);
        float minY = (-canvasRect.rect.height / 2f) + (rectTransform.rect.height / 2f);
        float maxY = (canvasRect.rect.height / 2f) - (rectTransform.rect.height / 2f);

        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        newPosition.y = Mathf.Clamp(newPosition.y, minY, maxY);

        rectTransform.anchoredPosition = newPosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;

        // Tự động tìm chiếc bát duy nhất trong Scene để kiểm tra màu
        GameColorManager colorManager = Object.FindFirstObjectByType<GameColorManager>();

        if (colorManager != null)
        {
            Vector3 broomPosition = transform.position;
            Vector3 bowlPosition = colorManager.transform.position;

            // Tính khoảng cách thực tế giữa hai vật
            float distance = Vector3.Distance(broomPosition, bowlPosition);

            // Nếu chổi đè trúng bát, tiến hành nhuộm màu cho chổi
            if (distance <= checkRadius)
            {
                ApplyColorToBroom(colorManager.currentColorID);
            }
        }
    }

    private void ApplyColorToBroom(int colorIndex)
    {
        if (colorIndex >= 0 && colorIndex < broomSprites.Length)
        {
            broomImage.sprite = broomSprites[colorIndex]; // Đổi ảnh chổi dính mực thành công
        }
    }
}