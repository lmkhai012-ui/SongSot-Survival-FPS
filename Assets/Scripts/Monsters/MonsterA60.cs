using UnityEngine;

public class MonsterA60 : MonoBehaviour
{
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private int damagePerAttack = 25;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private AudioClip breathingSound;
    [SerializeField] private AudioClip attackSound;
    
    private float lastAttackTime = -999f;
    private float lastBreathTime = -999f;
    private GameTimer gameTimer;
    private Transform playerTransform;
    private PlayerHealth playerHealth;
    private Wardrobe wardrobeScript;
    private CharacterController charController;
    private AudioSource audioSource;
    private bool isActive = false;

    private void Start()
    {
        gameTimer = FindObjectOfType<GameTimer>();
        
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
        
        wardrobeScript = FindObjectOfType<Wardrobe>();
        charController = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
        
        Debug.Log("[MonsterA60] Khởi tạo quái vật A-60");
    }

    private void Update()
    {
        if (gameTimer == null || playerTransform == null)
            return;

        // Chỉ hoạt động vào ban đêm (18:00 - 06:00)
        isActive = gameTimer.IsNightTime();

        if (!isActive)
        {
            return;
        }

        // Nếu người chơi đang trốn trong tủ → không tấn công
        if (wardrobeScript != null && wardrobeScript.IsPlayerHidden())
        {
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        // Phát tiếng thở gấp khi gần (nhưng không quá gần để tránh lặp)
        if (distanceToPlayer < detectionRange && distanceToPlayer > 5f)
        {
            PlayBreathingSound();
        }

        // Đuổi theo nhân vật
        if (distanceToPlayer < detectionRange)
        {
            ChasePlayer();

            // Tấn công
            if (distanceToPlayer < attackRange && Time.time - lastAttackTime >= attackCooldown)
            {
                AttackPlayer();
            }
        }
    }

    private void ChasePlayer()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        
        if (charController != null)
        {
            charController.Move(direction * moveSpeed * Time.deltaTime);
        }
        else
        {
            transform.position += direction * moveSpeed * Time.deltaTime;
        }
        
        // Xoay quái vật hướng tới người chơi
        transform.rotation = Quaternion.LookRotation(direction);
    }

    private void AttackPlayer()
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damagePerAttack);
            lastAttackTime = Time.time;
            
            if (audioSource != null && attackSound != null)
                audioSource.PlayOneShot(attackSound);
            
            Debug.Log($"💀 [MonsterA60] Tấn công! Gây {damagePerAttack} sát thương!");
        }
    }

    private void PlayBreathingSound()
    {
        if (audioSource != null && breathingSound != null)
        {
            if (Time.time - lastBreathTime >= 2f) // Phát tiếng thở cách 2 giây
            {
                audioSource.PlayOneShot(breathingSound);
                lastBreathTime = Time.time;
                Debug.Log("👻 [MonsterA60] Tiếng thở gấp...");
            }
        }
    }

    public bool IsActive() => isActive;
}
