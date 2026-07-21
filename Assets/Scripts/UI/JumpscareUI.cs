using UnityEngine;
using SongSot.Events;

public class JumpscareUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float displayDuration = 2f;
    [SerializeField] private AudioClip jumpscareSoundFX;
    
    private float displayTimer = 0f;
    private AudioSource audioSource;

    private void Start()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        // Phát âm thanh Jumpscare
        if (jumpscareSoundFX != null)
        {
            audioSource.PlayOneShot(jumpscareSoundFX);
        }
        
        // Làm mờ dần sau khoảng thời gian
        displayTimer = displayDuration;
        
        Debug.Log("[JumpscareUI] Jumpscare screen hiển thị!");
    }

    private void Update()
    {
        displayTimer -= Time.deltaTime;
        
        if (displayTimer <= 0)
        {
            FadeOut();
        }
    }

    private void FadeOut()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha -= Time.deltaTime * 2f;
            
            if (canvasGroup.alpha <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
