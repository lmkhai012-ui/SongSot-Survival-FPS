using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private float gameStartHour = 18f; // Bắt đầu lúc 18:00 (6 PM)
    [SerializeField] private float realTimeRatio = 60f; // 1 phút ngoài đời = 1 giờ trong game
    
    private float gameTime;
    private bool isNightTime = true;
    private bool wasNightTime = true;

    public delegate void TimeChangedHandler(float gameTime, bool isNight);
    public event TimeChangedHandler OnTimeChanged;

    private void Start()
    {
        gameTime = gameStartHour;
        Debug.Log($"[GameTimer] Khởi tạo thời gian: {gameTime:F0}:00");
    }

    private void Update()
    {
        // Cập nhật thời gian game: 1 phút ngoài đời = 1 giờ trong game
        gameTime += (Time.deltaTime / realTimeRatio);

        // Reset về 0 khi qua nửa đêm
        if (gameTime >= 24f)
        {
            gameTime -= 24f;
        }

        CheckTimeOfDay();
    }

    private void CheckTimeOfDay()
    {
        // Ban đêm: 18:00 đến 06:00 (quái vật hoạt động)
        isNightTime = gameTime >= 18f || gameTime < 6f;

        if (isNightTime != wasNightTime)
        {
            wasNightTime = isNightTime;
            OnTimeChanged?.Invoke(gameTime, isNightTime);
            
            if (isNightTime)
                Debug.Log("🌙 [GameTimer] Đã vào ban đêm - Quái vật bắt đầu xuất hiện!");
            else
                Debug.Log("☀️ [GameTimer] Đã vào ban ngày - An toàn!");
        }
    }

    public string GetGameTime()
    {
        int hours = (int)gameTime;
        int minutes = (int)((gameTime - hours) * 60);
        return $"🕕 {hours:D2}:{minutes:D2}";
    }

    public bool IsNightTime() => isNightTime;
    public float GetGameHour() => gameTime;
}
