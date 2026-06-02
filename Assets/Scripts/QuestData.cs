using UnityEngine;

[System.Serializable]
public struct QuestData
{
    public Sprite artSprite;    // Ảnh nhỏ hiển thị trên sớ
    public string artName;      // Tên bức tranh
    public int rewardMoney;     // Tiền thưởng
    public int originalArtID;   // ID ảnh gốc phóng to
    [Range(1, 5)]
    public int artStars;

    [Header("--- Cấu Hình Màu Sắc Riêng Của Tranh ---")]
    public Color[] colorsNeeded;  // Danh sách các màu cần dùng (Màu xanh, trắng, hồng...)
    public int[] colorStars;      // Số lượng hoặc cấp độ sao đi kèm của từng màu tương ứng
}