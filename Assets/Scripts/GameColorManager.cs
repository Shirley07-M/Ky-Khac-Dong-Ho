using UnityEngine;
using UnityEngine.UI;

public class GameColorManager : MonoBehaviour
{
    [Header("--- Khu Vực Quản Lý Panels ---")]
    public GameObject mainDeskPanel;       // Panel bàn làm việc chính
    public GameObject colorPalettePanel1;  // Mẹt màu cơ bản 1
    public GameObject colorPalettePanel2;  // Mẹt màu trộn 2

    [Header("--- Khu Vực Cái Bát ---")]
    public Image bowlImage;                // Kéo chính cái Bát gộp vào đây
    public Sprite[] bowlSprites;           // Danh sách ảnh bát chứa mực màu

    // Biến lưu trữ ID màu hiện tại của bát (-1 là chưa có màu)
    [HideInInspector]
    public int currentColorID = -1;

    void Start()
    {
        OpenMainDesk(); // Chạy game thì hiện màn hình bàn làm việc luôn
    }

    // Các hàm đóng mở Panel khi bấm nút cái bát
    public void OpenColorPalette1() => TogglePanels(false, true, false);
    public void OpenColorPalette2() => TogglePanels(false, false, true);
    public void OpenMainDesk() => TogglePanels(true, false, false);

    private void TogglePanels(bool main, bool p1, bool p2)
    {
        if (mainDeskPanel != null) mainDeskPanel.SetActive(main);
        if (colorPalettePanel1 != null) colorPalettePanel1.SetActive(p1);
        if (colorPalettePanel2 != null) colorPalettePanel2.SetActive(p2);
    }

    // Hàm này gắn vào các vệt màu trên mẹt tre
    public void SelectColor(int colorIndex)
    {
        if (colorIndex >= 0 && colorIndex < bowlSprites.Length)
        {
            currentColorID = colorIndex; // Lưu lại ID màu
            if (bowlImage != null)
            {
                bowlImage.sprite = bowlSprites[colorIndex]; // Đổi ảnh cái bát trên bàn
            }
        }
        OpenMainDesk(); // Chọn màu xong tự đóng mẹt màu quay về bàn
    }
}