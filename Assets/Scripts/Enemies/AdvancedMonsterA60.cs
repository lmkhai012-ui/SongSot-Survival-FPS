using UnityEngine;
using System.Collections;
using SongSot.Monsters;
using SongSot.Events;

public class AdvancedMonsterA60 : MonoBehaviour
{
    [SerializeField] private MonsterA60Config config;
    [SerializeField] private GameObject jumpscarePrefab; // Prefab cho Jumpscare screen
    
    private MonsterA60State currentState = MonsterA60State.Idle;
    private GameTimer gameTimer;
    private Transform playerTransform;
    private PlayerHealth playerHealth;
    private Wardrobe wardrobeScript;
    private CharacterController charController;
    private AudioSource audioSource;
    private Animator animator; // Nếu có animation
    
    private float lastAttackTime = -999f;
    private float stateChangeTime = 0f;
    private bool hasPlayedWarningSound = false;
    private bool isHunting = false;

    private void Start()
    {
        // Tìm các thành phần cần thiết
        gameTimer = FindObjectOfType<GameTimer>();
        wardrobeScript = FindObjectOfType<Wardrobe>();
        charController = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }

        // Load config nếu chưa được gán
        if (config == null)
        {
            config = Resources.Load<MonsterA60Config>("MonsterA60Config");
        }

        Debug.Log("[AdvancedMonsterA60] Khởi tạo quái vật A-60 cao cấp");
    }

    private void Update()
    {
        if (gameTimer == null || playerTransform == null)
            return;

        // Chỉ hoạt động vào ban đêm (18:00 - 06:00)
        bool isNight = gameTimer.IsNightTime();
        
        if (!isNight)
        {
            if (currentState != MonsterA60State.Idle)
            {
                ChangeState(MonsterA60State.Idle);
            }
            return;
        }

        // Nếu người chơi bị chết hoặc trốn trong tủ → không làm gì
        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (wardrobeScript != null && wardrobeScript.IsPlayerHidden())
        {
            if (currentState == MonsterA60State.Rushing)
            {
                ChangeState(MonsterA60State.Despawn);
            }
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        // State Machine cho A-60
        switch (currentState)
        {
            case MonsterA60State.Idle:
                HandleIdleState(distanceToPlayer);
                break;
            case MonsterA60State.Warning:
                HandleWarningState(distanceToPlayer);
                break;
            case MonsterA60State.Rushing:
                HandleRushingState(distanceToPlayer);
                break;
            case MonsterA60State.Attacking:
                HandleAttackingState(distanceToPlayer);
                break;
            case MonsterA60State.Despawn:
                HandleDespawnState();
                break;
        }
    }

    /// <summary>
    /// Xử lý trạng thái Idle (chờ)
    /// </summary>
    private void HandleIdleState(float distance)
    {
        // Nếu phát hiện người chơi gần → chuyển sang Warning
        if (distance < config.detectionRange)
        {
            ChangeState(MonsterA60State.Warning);
            GameEvents.RaiseMonsterSpawn();
            Debug.Log($"🔔 [A-60] Phát hiện người chơi! Khoảng cách: {distance:F1}m");
        }
    }

    /// <summary>
    /// Xử lý trạng thái Warning (cảnh báo)
    /// </summary>
    private void HandleWarningState(float distance)
    {
        float elapsedTime = Time.time - stateChangeTime;

        // Phát tiếng rít/cảnh báo nếu chưa phát
        if (!hasPlayedWarningSound)
        {
            PlayWarningSound();
            hasPlayedWarningSound = true;
        }

        // Phát tiếng thở gấp/gầm rú tăng dần
        if (elapsedTime > 1f && elapsedTime < config.warningDuration - 1f)
        {
            PlayBreathingSound();
        }

        // Sau khi cảnh báo xong → lao qua
        if (elapsedTime >= config.warningDuration)
        {
            ChangeState(MonsterA60State.Rushing);
            GameEvents.RaiseMonsterRushing();
            Debug.Log("💨 [A-60] LÃO QUA VỚI TỐC ĐỘ CỰC NHANH!");
        }
    }

    /// <summary>
    /// Xử lý trạng thái Rushing (lao qua - Jumpscare)
    /// </summary>
    private void HandleRushingState(float distance)
    {
        float elapsedTime = Time.time - stateChangeTime;

        // Phát tiếng lao qua
        if (elapsedTime < 0.5f)
        {
            PlayRushingSound();
        }

        // Di chuyển với tốc độ cực nhanh
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        if (charController != null)
        {
            charController.Move(direction * config.rushingSpeed * Time.deltaTime);
        }
        else
        {
            transform.position += direction * config.rushingSpeed * Time.deltaTime;
        }

        // Xoay hướng đến người chơi
        transform.rotation = Quaternion.LookRotation(direction);

        // Nếu gây thiệt hại → Game Over
        if (distance < config.attackRange)
        {
            TriggerJumpscare();
        }

        // Sau khi lao qua xong → biến mất
        if (elapsedTime >= config.rushDuration)
        {
            ChangeState(MonsterA60State.Despawn);
        }
    }

    /// <summary>
    /// Xử lý trạng thái Attacking (tấn công trực tiếp)
    /// </summary>
    private void HandleAttackingState(float distance)
    {
        if (distance > config.attackRange * 2)
        {
            ChangeState(MonsterA60State.Rushing);
            return;
        }

        // Tiếp tục đuổi theo
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        if (charController != null)
        {
            charController.Move(direction * config.chaseSpeed * Time.deltaTime);
        }
        else
        {
            transform.position += direction * config.chaseSpeed * Time.deltaTime;
        }

        transform.rotation = Quaternion.LookRotation(direction);

        // Tấn công nếu gần đủ
        if (distance < config.attackRange && Time.time - lastAttackTime >= config.attackCooldown)
        {
            AttackPlayer();
        }
    }

    /// <summary>
    /// Xử lý trạng thái Despawn (biến mất)
    /// </summary>
    private void HandleDespawnState()
    {
        float elapsedTime = Time.time - stateChangeTime;

        // Làm mờ dần (nếu có renderer)
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / config.despawnDelay);
            Color color = renderer.material.color;
            color.a = alpha;
            renderer.material.color = color;
        }

        // Sau khi biến mất → quay lại Idle
        if (elapsedTime >= config.despawnDelay)
        {
            ChangeState(MonsterA60State.Idle);
            GameEvents.RaiseMonsterDespawn();
            Debug.Log("👻 [A-60] Biến mất vào bóng tối...");
            
            // Reset về vị trí ban đầu
            transform.position = GetSpawnPosition();
        }
    }

    /// <summary>
    /// Phát sự kiện Jumpscare - Game Over
    /// </summary>
    private void TriggerJumpscare()
    {
        Debug.Log("💀 [A-60] JUMPSCARE! GAME OVER!");
        
        // Phát tiếng gầm rú kinh dị
        PlayScreamSound();
        
        // Rung màn hình
        GameEvents.RaiseCameraShake(config.cameraShakeIntensity, config.cameraShakeDuration);
        
        // Hiển thị Jumpscare screen
        if (jumpscarePrefab != null)
        {
            Instantiate(jumpscarePrefab);
        }
        
        // Gây sát thương chết người
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(config.damageOnRush);
        }
        
        // Biến mất
        ChangeState(MonsterA60State.Despawn);
    }

    /// <summary>
    /// Tấn công người chơi
    /// </summary>
    private void AttackPlayer()
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(config.damageOnAttack);
            lastAttackTime = Time.time;
            Debug.Log($"💥 [A-60] Tấn công! Gây {config.damageOnAttack} sát thương!");
        }
    }

    /// <summary>
    /// Đổi trạng thái và phát sự kiện
    /// </summary>
    private void ChangeState(MonsterA60State newState)
    {
        if (currentState == newState)
            return;

        Debug.Log($"[A-60] Đổi trạng thái: {currentState} → {newState}");
        currentState = newState;
        stateChangeTime = Time.time;
        hasPlayedWarningSound = false;

        // Reset Animator nếu có
        if (animator != null)
        {
            animator.SetInteger("State", (int)newState);
        }
    }

    // ========== ÂM THANH ==========

    private void PlayWarningSound()
    {
        if (audioSource != null && config.warningSound != null)
        {
            audioSource.PlayOneShot(config.warningSound, 0.7f);
            Debug.Log("🔔 [A-60] Phát tiếng rít cảnh báo");
        }
    }

    private void PlayBreathingSound()
    {
        if (audioSource != null && config.breathingSound != null)
        {
            if (!audioSource.isPlaying) // Chỉ phát nếu không có âm thanh nào đang chơi
            {
                audioSource.PlayOneShot(config.breathingSound, 0.8f);
                Debug.Log("🌬️ [A-60] Phát tiếng thở gấp");
            }
        }
    }

    private void PlayRushingSound()
    {
        if (audioSource != null && config.rushingSound != null)
        {
            audioSource.PlayOneShot(config.rushingSound, 1f);
            Debug.Log("💨 [A-60] Phát tiếng lao qua");
        }
    }

    private void PlayScreamSound()
    {
        if (audioSource != null && config.screamSound != null)
        {
            audioSource.PlayOneShot(config.screamSound, 1f);
            Debug.Log("😱 [A-60] Phát tiếng gầm rú");
        }
    }

    /// <summary>
    /// Lấy vị trí spawn ban đầu
    /// </summary>
    private Vector3 GetSpawnPosition()
    {
        // Có thể lưu vị trí ban đầu hoặc spawn ngẫu nhiên
        return new Vector3(0, 0, -10); // Vị trí mặc định
    }

    public MonsterA60State GetCurrentState() => currentState;
    public bool IsHunting() => currentState == MonsterA60State.Warning || currentState == MonsterA60State.Rushing || currentState == MonsterA60State.Attacking;
}
