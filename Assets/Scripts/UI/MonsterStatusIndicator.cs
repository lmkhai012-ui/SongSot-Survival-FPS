using UnityEngine;
using SongSot.Events;
using SongSot.Monsters;

public class MonsterStatusIndicator : MonoBehaviour
{
    [SerializeField] private CanvasGroup warningIndicator;
    [SerializeField] private CanvasGroup rushingIndicator;
    [SerializeField] private Image warningImage;
    [SerializeField] private Image rushingImage;
    [SerializeField] private Text statusText;
    
    private AdvancedMonsterA60 monsterA60;
    private float warningAlpha = 0f;
    private float rushingAlpha = 0f;

    private void Start()
    {
        monsterA60 = FindObjectOfType<AdvancedMonsterA60>();
        
        // Đăng ký sự kiện
        GameEvents.OnMonsterWarning += OnMonsterWarning;
        GameEvents.OnMonsterRushing += OnMonsterRushing;
        GameEvents.OnMonsterSpawn += OnMonsterSpawn;
        GameEvents.OnMonsterDespawn += OnMonsterDespawn;
        
        if (warningIndicator != null)
            warningIndicator.alpha = 0f;
        if (rushingIndicator != null)
            rushingIndicator.alpha = 0f;
        
        Debug.Log("[MonsterStatusIndicator] Khởi tạo chỉ báo trạng thái quái vật");
    }

    private void OnDestroy()
    {
        // Hủy đăng ký sự kiện
        GameEvents.OnMonsterWarning -= OnMonsterWarning;
        GameEvents.OnMonsterRushing -= OnMonsterRushing;
        GameEvents.OnMonsterSpawn -= OnMonsterSpawn;
        GameEvents.OnMonsterDespawn -= OnMonsterDespawn;
    }

    private void Update()
    {
        // Làm mờ dần chỉ báo cảnh báo
        if (warningIndicator != null)
        {
            warningAlpha = Mathf.Lerp(warningAlpha, 0f, Time.deltaTime * 2f);
            warningIndicator.alpha = warningAlpha;
        }
        
        // Làm mờ dần chỉ báo lao qua
        if (rushingIndicator != null)
        {
            rushingAlpha = Mathf.Lerp(rushingAlpha, 0f, Time.deltaTime * 2f);
            rushingIndicator.alpha = rushingAlpha;
        }
    }

    private void OnMonsterWarning(float intensity)
    {
        if (warningIndicator != null)
        {
            warningAlpha = intensity;
        }
        
        if (statusText != null)
        {
            statusText.text = "⚠️ CẢNH BÁO: Nghe tiếng thở gấp...";
            statusText.color = Color.yellow;
        }
        
        Debug.Log($"[MonsterStatusIndicator] Cảnh báo: {intensity}");
    }

    private void OnMonsterRushing()
    {
        if (rushingIndicator != null)
        {
            rushingAlpha = 1f;
        }
        
        if (statusText != null)
        {
            statusText.text = "💀 JUMPSCARE! LÃO QUA!";
            statusText.color = Color.red;
        }
        
        Debug.Log("[MonsterStatusIndicator] LÃO QUA!");
    }

    private void OnMonsterSpawn()
    {
        if (statusText != null)
        {
            statusText.text = "👁️ A-60 CÓ PHÁT HIỆN BẠN...";
            statusText.color = new Color(1f, 0.5f, 0f); // Orange
        }
    }

    private void OnMonsterDespawn()
    {
        if (statusText != null)
        {
            statusText.text = "";
        }
    }
}
