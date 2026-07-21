namespace SongSot.Monsters
{
    /// <summary>
    /// Enum quản lý trạng thái của quái vật A-60
    /// </summary>
    public enum MonsterA60State
    {
        /// <summary>Trạng thái chờ (không hoạt động)</summary>
        Idle = 0,
        
        /// <summary>Trạng thái cảnh báo (phát tiếng rít/gầm rú)</summary>
        Warning = 1,
        
        /// <summary>Trạng thái lao qua (Jumpscare + tốc độ cực nhanh)</summary>
        Rushing = 2,
        
        /// <summary>Trạng thái biến mất (sau khi lao qua)</summary>
        Despawn = 3,
        
        /// <summary>Trạng thái tấn công trực tiếp</summary>
        Attacking = 4
    }
}
