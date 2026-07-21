using UnityEngine;

namespace SongSot.Events
{
    /// <summary>
    /// Lớp quản lý các sự kiện (Event) của hệ thống trò chơi
    /// </summary>
    public static class GameEvents
    {
        // Sự kiện cảnh báo từ A-60
        public delegate void MonsterWarningHandler(float intensity);
        public static event MonsterWarningHandler OnMonsterWarning;
        
        // Sự kiện A-60 lao qua (Jumpscare)
        public delegate void MonsterRushingHandler();
        public static event MonsterRushingHandler OnMonsterRushing;
        
        // Sự kiện yêu cầu rung màn hình
        public delegate void CameraShakeHandler(float intensity, float duration);
        public static event CameraShakeHandler OnCameraShake;
        
        // Sự kiện A-60 xuất hiện
        public delegate void MonsterSpawnHandler();
        public static event MonsterSpawnHandler OnMonsterSpawn;
        
        // Sự kiện A-60 biến mất
        public delegate void MonsterDespawnHandler();
        public static event MonsterDespawnHandler OnMonsterDespawn;

        // Phương thức để phát sự kiện
        public static void RaiseMonsterWarning(float intensity)
        {
            OnMonsterWarning?.Invoke(intensity);
        }

        public static void RaiseMonsterRushing()
        {
            OnMonsterRushing?.Invoke();
        }

        public static void RaiseCameraShake(float intensity, float duration)
        {
            OnCameraShake?.Invoke(intensity, duration);
        }

        public static void RaiseMonsterSpawn()
        {
            OnMonsterSpawn?.Invoke();
        }

        public static void RaiseMonsterDespawn()
        {
            OnMonsterDespawn?.Invoke();
        }
    }
}
