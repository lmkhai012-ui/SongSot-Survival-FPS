using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    
    private PlayerHealth playerHealth;
    private GameTimer gameTimer;
    private bool isGameOver = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
        gameTimer = FindObjectOfType<GameTimer>();
        
        Time.timeScale = 1f;
        Debug.Log("[GameManager] Khởi tạo Game Manager");
    }

    private void Update()
    {
        // Kiểm tra Game Over
        if (playerHealth != null && playerHealth.IsDead && !isGameOver)
        {
            OnGameOver();
        }

        // Kiểm tra Win Condition (sống sót đến 06:00)
        if (gameTimer != null && gameTimer.GetGameHour() >= 6f && gameTimer.GetGameHour() < 18f)
        {
            // TODO: Hiển thị màn hình Win
        }
    }

    private void OnGameOver()
    {
        isGameOver = true;
        Debug.Log("[GameManager] GAME OVER - Bạn đã chết!");
        
        // TODO: Hiển thị Game Over screen
        // Sau 3 giây, tải lại scene
        Invoke(nameof(ReloadScene), 3f);
    }

    private void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public static GameManager Instance => instance;
}
