using UnityEngine;
using System;

namespace SongSot.Monsters
{
    /// <summary>
    /// ScriptableObject chứa dữ liệu cấu hình A-60
    /// </summary>
    [CreateAssetMenu(fileName = "MonsterA60Config", menuName = "SongSot/Monster A-60 Config")]
    public class MonsterA60Config : ScriptableObject
    {
        [Header("Thông số Di chuyển")]
        [SerializeField] public float detectionRange = 20f;
        [SerializeField] public float chaseSpeed = 8f;
        [SerializeField] public float rushingSpeed = 25f;
        [SerializeField] public float attackRange = 2f;

        [Header("Sát thương")]
        [SerializeField] public int damageOnRush = 100; // Game Over
        [SerializeField] public int damageOnAttack = 25;
        [SerializeField] public float attackCooldown = 2f;

        [Header("Thời gian & Pha hoạt động")]
        [SerializeField] public float warningDuration = 3f; // Kéo dài cảnh báo 3 giây
        [SerializeField] public float rushDuration = 5f; // Lao qua trong 5 giây
        [SerializeField] public float despawnDelay = 2f; // Biến mất sau 2 giây

        [Header("Âm thanh cảnh báo")]
        [SerializeField] public AudioClip warningSound; // Rít/nhiễu sóng
        [SerializeField] public AudioClip breathingSound; // Tiếng thở gấp
        [SerializeField] public AudioClip rushingSound; // Tiếng lao qua
        [SerializeField] public AudioClip screamSound; // Tiếng gầm rú

        [Header("Hiệu ứng hình ảnh")]
        [SerializeField] public float cameraShakeIntensity = 0.5f;
        [SerializeField] public float cameraShakeDuration = 0.3f;
    }
}
