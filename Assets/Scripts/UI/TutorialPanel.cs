using UnityEngine;
using UnityEngine.UI;

public class TutorialPanel : MonoBehaviour
{
    [SerializeField] private Text tutorialText;
    [SerializeField] private Button closeButton;
    [SerializeField] private Image panelBg;

    private void Start()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(Close);
    }

    public void DisplayTutorial()
    {
        string tutorialContent = "🕕 TỒN TẠI TỪ 18:00 PM ĐẾN 06:00 AM\n\n" +
                               "⚠️ NGHE TIẾNG THỞ GẬP → TÌM TỦ TRỐN NGAY!\n\n" +
                               "💡 GỢI Ý SỐNG SÓT:\n" +
                               "• Dùng Joystick di chuyển nhân vật\n" +
                               "• Vuốt nửa phải màn hình để xoay camera\n" +
                               "• Pha cà phê để hồi máu (+15 HP, cooldown 30s)\n" +
                               "• Chui vào tủ quần áo để trốn quái vật A-60\n" +
                               "• Tắt đèn để ẩn khỏi quái vật\n\n" +
                               "🧟 QUÁI VẬT A-60:\n" +
                               "• Hoạt động từ 18:00 đến 06:00\n" +
                               "• Phát tiếng thở gấp khi gần\n" +
                               "• Tấn công gây 25 sát thương\n" +
                               "• Không nhìn thấy bạn khi ở trong tủ";
        
        if (tutorialText != null)
            tutorialText.text = tutorialContent;
        
        gameObject.SetActive(true);
        Debug.Log("[TutorialPanel] Hiển thị hướng dẫn");
    }

    private void Close()
    {
        gameObject.SetActive(false);
        Debug.Log("[TutorialPanel] Đóng hướng dẫn");
    }
}
