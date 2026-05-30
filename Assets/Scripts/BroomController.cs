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
    public Sprite[] broomSprites;

    [Header("--- Cài Đặt Khoảng Cách ---")]
    // Bán kính vùng nhận màu quanh cái bát (Pixel trên màn hình)
    public float checkRadius = 150f;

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
        transform.SetAsLastSibling(); // Đưa chổi lên trên cùng để nhìn thấy rõ
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;

        // TỰ ĐỘNG TÌM chiếc bát duy nhất trong game có gắn GameColorManager
        GameColorManager colorManager = Object.FindFirstObjectByType<GameColorManager>();

        if (colorManager != null)
        {
            // Lấy vị trí tâm thực tế của Chổi và Bát trên màn hình (Vector3)
            Vector3 broomPosition = transform.position;
            Vector3 bowlPosition = colorManager.transform.position;

            // Tính khoảng cách vật lý thực tế giữa hai vật thể
            float distance = Vector3.Distance(broomPosition, bowlPosition);

            // Dòng này để bạn nhìn thấy khoảng cách thực tế trên bảng Console
            Debug.Log("Khoảng cách thực tế giữa Chổi và Bát là: " + distance);

            // Nếu khoảng cách nhỏ hơn bán kính thiết lập (chổi đã đè lên bát)
            if (distance <= checkRadius)
            {
                ApplyColorToBroom(colorManager.currentColorID);
            }
            else
            {
                Debug.LogWarning("Bạn thả chổi ở ngoài cái bát! Hãy kéo chổi chạm hẳn vào giữa tâm cái bát.");
            }
        }
        else
        {
            Debug.LogError("Không tìm thấy cái bát nào có gắn script GameColorManager trong Scene!");
        }
    }

    private void ApplyColorToBroom(int colorIndex)
    {
        if (colorIndex >= 0 && colorIndex < broomSprites.Length)
        {
            broomImage.sprite = broomSprites[colorIndex];
            Debug.Log("THÀNH CÔNG: Chổi đã đổi sang ảnh màu ID: " + colorIndex);
        }
    }
}