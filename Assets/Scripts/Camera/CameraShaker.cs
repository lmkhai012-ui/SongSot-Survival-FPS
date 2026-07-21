using UnityEngine;
using SongSot.Events;

public class CameraShaker : MonoBehaviour
{
    private Camera mainCamera;
    private Vector3 originalPosition;
    private float shakeIntensity = 0f;
    private float shakeDuration = 0f;
    private float shakeTimer = 0f;

    private void Start()
    {
        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
            mainCamera = Camera.main;
        
        originalPosition = mainCamera.transform.localPosition;
        
        // Đăng ký sự kiện
        GameEvents.OnCameraShake += OnCameraShake;
        Debug.Log("[CameraShaker] Đã đăng ký sự kiện Camera Shake");
    }

    private void OnDestroy()
    {
        // Hủy đăng ký sự kiện
        GameEvents.OnCameraShake -= OnCameraShake;
    }

    private void Update()
    {
        if (shakeTimer > 0)
        {
            ApplyCameraShake();
            shakeTimer -= Time.deltaTime;
        }
        else
        {
            mainCamera.transform.localPosition = originalPosition;
        }
    }

    private void ApplyCameraShake()
    {
        Vector3 randomShake = Random.insideUnitSphere * shakeIntensity;
        mainCamera.transform.localPosition = originalPosition + randomShake;
    }

    private void OnCameraShake(float intensity, float duration)
    {
        shakeIntensity = intensity;
        shakeDuration = duration;
        shakeTimer = duration;
        Debug.Log($"[CameraShaker] Rung màn hình: {intensity} cường độ, {duration} giây");
    }
}
