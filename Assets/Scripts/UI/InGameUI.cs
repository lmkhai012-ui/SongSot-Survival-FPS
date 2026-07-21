using UnityEngine;
using UnityEngine.UI;

public class InGameUI : MonoBehaviour
{
    [SerializeField] private Text healthText;
    [SerializeField] private Text timeText;
    [SerializeField] private Button interactButton;
    [SerializeField] private CanvasGroup interactCanvas;

    private PlayerHealth playerHealth;
    private GameTimer gameTimer;

    private void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
        gameTimer = FindObjectOfType<GameTimer>();
        
        if (interactButton != null)
            interactButton.onClick.AddListener(OnInteract);
        
        HideInteractButton();
        Debug.Log("[InGameUI] Khởi tạo giao diện trong game");
    }

    private void Update()
    {
        if (playerHealth != null && healthText != null)
        {
            healthText.text = $"❤️ {playerHealth.CurrentHealth}/{playerHealth.MaxHealth}";
        }
        
        if (gameTimer != null && timeText != null)
        {
            timeText.text = gameTimer.GetGameTime();
        }
    }

    public void ShowInteractButton(string actionName)
    {
        if (interactButton != null && interactCanvas != null)
        {
            interactButton.GetComponentInChildren<Text>().text = actionName;
            interactCanvas.alpha = 1f;
            interactCanvas.blocksRaycasts = true;
        }
    }

    public void HideInteractButton()
    {
        if (interactCanvas != null)
        {
            interactCanvas.alpha = 0f;
            interactCanvas.blocksRaycasts = false;
        }
    }

    private void OnInteract()
    {
        Debug.Log("[InGameUI] Nút tương tác được bấm");
    }
}
