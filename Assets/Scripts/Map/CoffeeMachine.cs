using UnityEngine;

public class CoffeeMachine : InteractiveObject
{
    [SerializeField] private int healAmount = 15;
    [SerializeField] private float cooldownTime = 30f;
    [SerializeField] private AudioClip brewSound;
    
    private float lastUseTime = -999f;
    private AudioSource audioSource;

    protected override void Start()
    {
        base.Start();
        interactName = "[PHA CÀ PHÊ] +15 HP";
        audioSource = GetComponent<AudioSource>();
        Debug.Log("[CoffeeMachine] Khởi tạo máy pha cà phê");
    }

    public override void Interact()
    {
        if (Time.time - lastUseTime >= cooldownTime)
        {
            PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
                
                if (audioSource != null && brewSound != null)
                    audioSource.PlayOneShot(brewSound);
                
                Debug.Log("☕ [CoffeeMachine] Pha cà phê thành công! Hồi +15 HP");
                lastUseTime = Time.time;
            }
        }
        else
        {
            float remainingCooldown = cooldownTime - (Time.time - lastUseTime);
            Debug.Log($"⏳ [CoffeeMachine] Máy pha còn hạn chế. Chờ {remainingCooldown:F1} giây nữa.");
        }
    }
}
