using UnityEngine;

public abstract class InteractiveObject : MonoBehaviour
{
    [SerializeField] protected string interactName = "Tương tác";
    [SerializeField] protected float interactRange = 2f;
    
    protected Collider interactCollider;
    protected InGameUI inGameUI;
    private bool isNearby = false;
    private Transform playerTransform;

    protected virtual void Start()
    {
        interactCollider = GetComponent<Collider>();
        inGameUI = FindObjectOfType<InGameUI>();
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
    }

    private void Update()
    {
        CheckPlayerNearby();
    }

    private void CheckPlayerNearby()
    {
        if (playerTransform == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        
        if (distanceToPlayer <= interactRange && !isNearby)
        {
            isNearby = true;
            if (inGameUI != null)
                inGameUI.ShowInteractButton(interactName);
            Debug.Log($"[{gameObject.name}] Gần vật tương tác: {interactName}");
        }
        else if (distanceToPlayer > interactRange && isNearby)
        {
            isNearby = false;
            if (inGameUI != null)
                inGameUI.HideInteractButton();
        }
    }

    public abstract void Interact();
}
