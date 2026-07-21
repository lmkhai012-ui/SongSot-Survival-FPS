using UnityEngine;

public class Wardrobe : InteractiveObject
{
    [SerializeField] private Transform hideSpot;
    [SerializeField] private float hideDuration = 10f;
    
    private bool playerHidden = false;
    private float hideStartTime;

    protected override void Start()
    {
        base.Start();
        interactName = "[TRỐN TỦ]";
        Debug.Log("[Wardrobe] Khởi tạo tủ quần áo");
    }

    private void Update()
    {
        base.Update();
        
        // Tự động thoát tủ sau khoảng thời gian
        if (playerHidden && Time.time - hideStartTime >= hideDuration)
        {
            ExitHiding();
        }
    }

    public override void Interact()
    {
        if (!playerHidden)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null && hideSpot != null)
            {
                player.transform.position = hideSpot.position;
                playerHidden = true;
                hideStartTime = Time.time;
                
                Debug.Log("🧟 [Wardrobe] Đã chui vào tủ! Quái vật A-60 không thấy được bạn.");
            }
        }
    }

    private void ExitHiding()
    {
        playerHidden = false;
        Debug.Log("[Wardrobe] Thoát khỏi tủ.");
    }

    public bool IsPlayerHidden() => playerHidden;
}
