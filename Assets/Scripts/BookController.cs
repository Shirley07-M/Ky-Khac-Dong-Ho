using UnityEngine;
using UnityEngine.UI;

public class BookController : MonoBehaviour
{
    [Header("UI Components")]
    public Image bookImageDisplay; // Kéo UI Image hiển thị vào đây

    [Header("Book Pages Data")]
    public Sprite[] pages; // Kéo toàn bộ 9 ảnh Guidebook vào đây

    private int currentPageIndex = 0; // Trang hiện tại (bắt đầu từ 0)

    void Start()
    {
        UpdatePage();
    }

    // Hàm gọi khi ấn mũi tên Phải (Tiếp theo)
    public void NextPage()
    {
        if (pages.Length == 0) return;

        // Nếu đang ở trang cuối cùng (Length - 1), bấm tiếp sẽ về trang đầu (0)
        if (currentPageIndex >= pages.Length - 1)
        {
            currentPageIndex = 0;
        }
        else
        {
            currentPageIndex++;
        }

        UpdatePage();
    }

    // Hàm gọi khi ấn mũi tên Trái (Quay lại)
    public void PreviousPage()
    {
        if (pages.Length == 0) return;

        // Nếu đang ở trang đầu tiên (0), bấm lùi sẽ nhảy đến trang cuối cùng (Length - 1)
        if (currentPageIndex <= 0)
        {
            currentPageIndex = pages.Length - 1;
        }
        else
        {
            currentPageIndex--;
        }

        UpdatePage();
    }

    // Cập nhật ảnh hiển thị dựa trên index hiện tại
    void UpdatePage()
    {
        if (pages.Length > 0 && bookImageDisplay != null)
        {
            bookImageDisplay.sprite = pages[currentPageIndex];
        }
    }
    // Hàm gọi khi ấn nút dấu X để đóng sách
    public void CloseBook()
    {
        // Ẩn đối tượng chứa toàn bộ trang sách đi
        if (bookImageDisplay != null)
        {
            // Nếu bạn gán BookDisplay làm cha của cụm nút, dòng này sẽ ẩn sạch cả cụm
            bookImageDisplay.gameObject.SetActive(false);
        }
    }
}