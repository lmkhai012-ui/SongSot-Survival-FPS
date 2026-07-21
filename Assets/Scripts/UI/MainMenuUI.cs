using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button tutorialButton;
    [SerializeField] private Text titleText;
    [SerializeField] private Panel tutorialPanel;

    private void Start()
    {
        // Thiết lập tiêu đề
        titleText.text = "SỐNG SÓT: SURVIVAL";
        titleText.color = Color.red;
        titleText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        
        // Thiết lập các button
        if (startButton != null)
            startButton.onClick.AddListener(OnStartGame);
        
        if (tutorialButton != null)
            tutorialButton.onClick.AddListener(OnShowTutorial);
    }

    private void OnStartGame()
    {
        Debug.Log("[MainMenuUI] Bắt đầu trò chơi...");
        SceneManager.LoadScene("GameScene");
    }

    private void OnShowTutorial()
    {
        if (tutorialPanel != null)
        {
            tutorialPanel.gameObject.SetActive(true);
            tutorialPanel.DisplayTutorial();
            Debug.Log("[MainMenuUI] Hiển thị hướng dẫn");
        }
    }
}
