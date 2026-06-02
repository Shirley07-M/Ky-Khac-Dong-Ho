using UnityEngine;

public class SceneFlowController : MonoBehaviour
{
    [Header("--- Quản Lý Giao Diện Màn Hình ---")]
    // Kéo RoomPanel (Hình 1) vào đây
    public GameObject roomPanel;

    // Kéo DeskPanel (Hình 2 - Cái bàn và dụng cụ) vào đây
    public GameObject deskPanel;

    void Start()
    {
        // Khi vừa mở game: Hiện căn phòng (Hình 1), Ẩn cái bàn chi tiết (Hình 2)
        if (roomPanel != null) roomPanel.SetActive(true);
        if (deskPanel != null) deskPanel.SetActive(false);
    }

    // Hàm này sẽ chạy khi người chơi bấm vào chiếc bàn ở Hình 1
    public void ClickTableToWork()
    {
        if (roomPanel != null) roomPanel.SetActive(false); // Ẩn hình căn phòng đi
        if (deskPanel != null) deskPanel.SetActive(true);  // Hiện hình cái bàn chi tiết lên

        Debug.Log("Đã tiến vào bàn làm việc chi tiết!");
    }
}