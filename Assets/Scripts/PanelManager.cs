using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class PanelManager : MonoBehaviour
{
    // Giữ lại struct quản lý Linh kiện hiển thị giao diện UI trên sớ
    [System.Serializable]
    public struct QuestSlotUI
    {
        public Image artImageComponent;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI rewardText;

        [Header("--- Hệ Thống Tự Động Sinh Sao ---")]
        public Transform starContainer;        // Ô trống (vùng chứa) nằm dưới tranh để chứa các ngôi sao

        [Header("--- Linh Kiện Hiển Thị Màu (Tối Đa 5 Màu) ---")]
        public Image[] colorSlots;
        public TextMeshProUGUI[] starTexts;
    }

    [Header("--- Prefab Ngôi Sao Mẫu ---")]
    public GameObject starPrefab; // Kéo file ngôi sao mẫu ở thư mục Project vào đây

    [Header("--- Giao Diện 3 Ô Tranh Trên Sớ ---")]
    public QuestSlotUI[] questSlots = new QuestSlotUI[3];

    [Header("--- Kho Dữ Liệu ScriptableObject (Đợt Tranh) ---")]
    public QuestWaveData[] allQuestWaves; // Kéo các file ScriptableObject vào đây
    private int currentWaveIndex = 0;

    [Header("--- Danh Sách Tất Cả Panels ---")]
    public GameObject roomPanel;
    public GameObject deskPanel;
    public GameObject colorPalettePanel1;
    public GameObject colorPalettePanel2;
    public GameObject questListPanel;

    [Header("--- Hệ Thống Phóng To Tranh ---")]
    public GameObject bigArtViewerPanel;
    public Image bigArtImageComponent;
    public Sprite[] originalArtSprites;   // Mảng ảnh gốc chất lượng cao

    [Header("--- Hệ Thống Nhận Đơn & Đếm Ngược ---")]
    public GameObject pendingTextObj;
    public GameObject deadlineTextObj;
    private TextMeshProUGUI pendingTextComponent;
    private TextMeshProUGUI deadlineTextComponent;

    private int pendingDays = 2;
    private int currentDeadline = 8;
    private bool hasAcceptedOrder = false;

    [Header("--- Hiệu Ứng Qua Ngày Mới (Rèm Cửa) ---")]
    public CanvasGroup fadeOverlay;
    public float fadeDuration = 0.8f;
    public float sleepDuration = 1f;
    private bool isTransitioning = false;



    private int pendingWaveIndex = 0;

    void Start()
    {
        ShowOnlyPanel(roomPanel);
        if (questListPanel != null) questListPanel.SetActive(false);
        if (bigArtViewerPanel != null) bigArtViewerPanel.SetActive(false);

        if (pendingTextObj != null) pendingTextObj.SetActive(true);
        if (deadlineTextObj != null) deadlineTextObj.SetActive(false);

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 0f;
            fadeOverlay.interactable = false;
            fadeOverlay.blocksRaycasts = false;
        }

        if (pendingTextObj != null) pendingTextComponent = pendingTextObj.GetComponent<TextMeshProUGUI>();
        if (deadlineTextObj != null) deadlineTextComponent = deadlineTextObj.GetComponent<TextMeshProUGUI>();

        // Đọc dữ liệu từ ScriptableObject đợt đầu tiên lên sớ
        UpdateQuestListWithWave(currentWaveIndex);
        UpdatePendingUI();
        UpdateDeadlineUI();
    }

    private void UpdateQuestListWithWave(int waveIndex)
    {
        if (allQuestWaves == null || waveIndex >= allQuestWaves.Length || allQuestWaves[waveIndex] == null) return;

        QuestWaveData currentWave = allQuestWaves[waveIndex];

        for (int i = 0; i < questSlots.Length; i++)
        {
            if (i < currentWave.quests.Length)
            {
                QuestData data = currentWave.quests[i];

                if (questSlots[i].artImageComponent != null) questSlots[i].artImageComponent.sprite = data.artSprite;
                if (questSlots[i].titleText != null) questSlots[i].titleText.text = data.artName;
                if (questSlots[i].rewardText != null) questSlots[i].rewardText.text = data.rewardMoney.ToString();

                // 🌟 1. TỰ ĐỘNG XÓA SAO CŨ VÀ SINH SAO MỚI THEO SỐ LƯỢNG
                if (questSlots[i].starContainer != null && starPrefab != null)
                {
                    // Xóa toàn bộ ngôi sao cũ của đợt trước (nếu có) để không bị đè lên nhau
                    foreach (Transform child in questSlots[i].starContainer)
                    {
                        Destroy(child.gameObject);
                    }

                    // Vòng lặp tự động nhân bản ngôi sao mẫu theo số lượng "artStars" trong ScriptableObject
                    for (int s = 0; s < data.artStars; s++)
                    {
                        // Sinh ra 1 ngôi sao mới làm con của starContainer
                        GameObject newStar = Instantiate(starPrefab, questSlots[i].starContainer);
                        newStar.SetActive(true);
                    }
                }

                // Phần thay đổi các ô màu giữ nguyên...
                if (questSlots[i].colorSlots != null)
                {
                    for (int c = 0; c < questSlots[i].colorSlots.Length; c++)
                    {
                        if (data.colorsNeeded != null && c < data.colorsNeeded.Length)
                        {
                            questSlots[i].colorSlots[c].gameObject.SetActive(true);
                            questSlots[i].colorSlots[c].color = data.colorsNeeded[c];

                            if (questSlots[i].starTexts != null && c < questSlots[i].starTexts.Length && questSlots[i].starTexts[c] != null)
                            {
                                if (data.colorStars != null && c < data.colorStars.Length)
                                {
                                    questSlots[i].starTexts[c].text = data.colorStars[c].ToString();
                                }
                            }
                        }
                        else
                        {
                            questSlots[i].colorSlots[c].gameObject.SetActive(false);
                        }
                    }
                }
            }
        }
    }

    private void SwitchToNextQuestWave()
    {
        // 🌟 TÍNH TOÁN TRƯỚC INDEX CỦA WAVE TIẾP THEO
        pendingWaveIndex = currentWaveIndex + 1;

        if (pendingWaveIndex < allQuestWaves.Length)
        {
            // Trả lại trạng thái chưa nhận đơn cho đợt mới
            hasAcceptedOrder = false;
            pendingDays = 2; // Bạn có thể đổi thành số ngày chờ của Wave mới nếu có cấu hình
            currentDeadline = 8;

            // Hiện lại chữ "NHẬN ĐƠN Còn 2 ngày" để làm nút bấm quyết định
            if (pendingTextObj != null) pendingTextObj.SetActive(true);
            if (deadlineTextObj != null) deadlineTextObj.SetActive(false);

            UpdatePendingUI();
            UpdateDeadlineUI();  
        }
    }

    public void ClickAcceptOrder()
    {
        if (hasAcceptedOrder || pendingDays <= 0) return;
        hasAcceptedOrder = true;
        if (pendingTextObj != null) pendingTextObj.SetActive(false);
        if (deadlineTextObj != null) deadlineTextObj.SetActive(true);
        currentDeadline = 8;
        UpdateDeadlineUI();
    }

    public void ClickCurtainToNextDay()
    {
        if (isTransitioning) return;
        StartCoroutine(NextDayTransitionRoutine());
    }

    private IEnumerator NextDayTransitionRoutine()
    {
        isTransitioning = true;
        if (fadeOverlay != null)
        {
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                fadeOverlay.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
                yield return null;
            }
            fadeOverlay.alpha = 1f;
        }
        yield return new WaitForSeconds(sleepDuration);

        if (!hasAcceptedOrder && pendingDays > 0)
        {
            pendingDays--;
            UpdatePendingUI();
            if (pendingDays <= 0)
            {
                SwitchToNextQuestWave();

                // 🌟 ÉP HIỂN THỊ LẠI NÚT NHẬN ĐƠN 2 NGÀY
                hasAcceptedOrder = false;
                pendingDays = 2;
                if (pendingTextObj != null) pendingTextObj.SetActive(true);
                if (deadlineTextObj != null) deadlineTextObj.SetActive(false);
                UpdatePendingUI();
            }
        }
        else if (hasAcceptedOrder && currentDeadline > 0)
        {
            currentDeadline--;
            UpdateDeadlineUI();
            if (currentDeadline <= 0)
            {
                SwitchToNextQuestWave();

                // 🌟 ÉP HIỂN THỊ LẠI NÚT NHẬN ĐƠN 2 NGÀY
                hasAcceptedOrder = false;
                pendingDays = 2;
                if (pendingTextObj != null) pendingTextObj.SetActive(true);
                if (deadlineTextObj != null) deadlineTextObj.SetActive(false);
                UpdatePendingUI();
            }
        }

        ShowOnlyPanel(roomPanel);

        if (fadeOverlay != null)
        {
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                fadeOverlay.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
                yield return null;
            }
            fadeOverlay.alpha = 0f;
        }
        isTransitioning = false;
    }

    private void UpdatePendingUI() { if (pendingTextComponent != null) pendingTextComponent.text = "NHẬN ĐƠN\nCòn " + pendingDays + " ngày"; }
    private void UpdateDeadlineUI() { if (deadlineTextComponent != null) deadlineTextComponent.text = currentDeadline + " NGÀY"; }

    // hàm này để nó lấy ID từ ScriptableObject đang chạy
    // ====================================================================
    // 🖼️ KHU VỰC ĐIỀU KHIỂN PHÓNG TO TRANH NGÀY/ĐÊM
    // ====================================================================

    // hàm này để nó lấy ID từ ScriptableObject đang chạy
    public void OpenBigArt(int slotIndex)
    {
        if (bigArtViewerPanel == null || bigArtImageComponent == null || allQuestWaves == null) return;

        // Lấy đợt tranh hiện tại
        QuestWaveData currentWave = allQuestWaves[currentWaveIndex];

        if (currentWave != null && slotIndex >= 0 && slotIndex < currentWave.quests.Length)
        {
            // Lấy ra số ID ảnh gốc đã cài trong ScriptableObject
            int artID = currentWave.quests[slotIndex].originalArtID;

            if (artID >= 0 && artID < originalArtSprites.Length)
            {
                bigArtImageComponent.sprite = originalArtSprites[artID];
                bigArtViewerPanel.SetActive(true);
            }
        }
    }

    public void CloseBigArt() { if (bigArtViewerPanel != null) bigArtViewerPanel.SetActive(false); }


    // ====================================================================
    // 🗂️ KHU VỰC QUẢN LÝ BẬT/TẮT CÁC PANELS CHÍNH
    // ====================================================================

    public void ShowOnlyPanel(GameObject targetPanel)
    {
        if (targetPanel == null) return;
        if (roomPanel != null) roomPanel.SetActive(roomPanel == targetPanel);
        if (deskPanel != null) deskPanel.SetActive(deskPanel == targetPanel);
        if (colorPalettePanel1 != null) colorPalettePanel1.SetActive(colorPalettePanel1 == targetPanel);
        if (colorPalettePanel2 != null) colorPalettePanel2.SetActive(colorPalettePanel2 == targetPanel);
    }

    public void OpenPanelPopup(GameObject targetPanel) => targetPanel?.SetActive(true);
    public void ClosePanelPopup(GameObject targetPanel) => targetPanel?.SetActive(false);


    // ====================================================================
    // 🎨 KHU VỰC ĐIỀU KHIỂN LẬT TRANG MÀU (MẸT MÀU) DÀNH CHO SWIPE
    // ====================================================================

    /// <summary>
    /// Hàm chuyển sang trang màu số 2 (Mẹt màu số 2)
    /// </summary>
    public void SwitchToColorPalette2()
    {
        if (colorPalettePanel1 != null && colorPalettePanel2 != null)
        {
            colorPalettePanel1.SetActive(false); // Ẩn mẹt màu 1
            colorPalettePanel2.SetActive(true);  // Hiện mẹt màu 2
            Debug.Log("Đã chuyển sang Mẹt màu trang 2");
        }
    }

    /// <summary>
    /// Hàm quay lại trang màu số 1 (Mẹt màu số 1)
    /// </summary>
    public void SwitchToColorPalette1()
    {
        if (colorPalettePanel1 != null && colorPalettePanel2 != null)
        {
            colorPalettePanel1.SetActive(true);   // Hiện mẹt màu 1
            colorPalettePanel2.SetActive(false);  // Ẩn mẹt màu 2
            Debug.Log("Đã quay lại Mẹt màu trang 1");
        }
    }


    // ====================================================================
    // 🌟 KHU VỰC XÁC NHẬN NHẬN ĐƠN MỚI KHI HẾT ĐỢT (2 NGÀY / 8 NGÀY)
    // ====================================================================

    /// <summary>
    /// Hàm mới xử lý khi người chơi click vào nút NHẬN ĐƠN.
    /// Nếu hết đợt, bấm vào mới chính thức hồi lại nút nhận đơn và lật sớ sang nhiệm vụ mới!
    /// </summary>
    public void ConfirmAcceptNextQuests()
    {
        // Kiểm tra xem có phải đang ở trạng thái chờ đổi sang Wave mới không
        if (pendingWaveIndex > currentWaveIndex && pendingWaveIndex < allQuestWaves.Length)
        {
            // 1. Chính thức cập nhật chỉ số Wave hiện tại sang Wave mới
            currentWaveIndex = pendingWaveIndex;

            // 2. Cập nhật lại toàn bộ nội dung (Ảnh, Tên, Tiền, Sao) của đợt mới lên sớ
            UpdateQuestListWithWave(currentWaveIndex);

            // 3. ĐƯA PHẦN ĐẾM NGƯỢC VỀ TRẠNG THÁI BAN ĐẦU CỦA WAVE MỚI
            hasAcceptedOrder = false;
            pendingDays = 2;
            currentDeadline = 8;

            // Bật lại chữ "NHẬN ĐƠN Còn 2 ngày" và ẩn chữ "8 NGÀY" của đợt cũ đi
            if (pendingTextObj != null) pendingTextObj.SetActive(true);
            if (deadlineTextObj != null) deadlineTextObj.SetActive(false);

            UpdatePendingUI();
            UpdateDeadlineUI();

            Debug.Log("Đã lật sớ sang đợt tranh mới và hồi lại nút Nhận Đơn thành công!");
        }
        else
        {
            // Nếu đang trong đợt chơi bình thường, bấm vào để kích hoạt nhận đơn đếm ngược 8 ngày
            ClickAcceptOrder();
        }
    }
} 