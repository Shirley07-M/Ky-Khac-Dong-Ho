using UnityEngine;
using UnityEngine.UI;

public class GameColorManager : MonoBehaviour
{
    [Header("--- Khu Vực Cái Bát ---")]
    public Image bowlImage;                // Kéo chính cái Bát gộp vào đây
    public Sprite[] bowlSprites;           // Danh sách 9 ảnh bát chứa mực màu

    // Biến lưu trữ ID màu hiện tại của bát (-1 là chưa có màu)
    [HideInInspector]
    public int currentColorID = -1;

    // Nhận màu từ các nút vệt màu trên mẹt tre
    public void SelectColor(int colorIndex)
    {
        if (colorIndex >= 0 && colorIndex < bowlSprites.Length)
        {
            currentColorID = colorIndex; // Ghi nhớ ID màu mực
            if (bowlImage != null)
            {
                bowlImage.sprite = bowlSprites[colorIndex]; // Thay đổi ảnh cái bát trên bàn
            }
        }
    }
}