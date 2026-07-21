using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private MobileInputHandler inputHandler;
    [SerializeField] private Camera playerCamera;

    private Vector3 velocity;
    private float gravity = -9.81f;

    private void Start()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();
        
        if (inputHandler == null)
            inputHandler = FindObjectOfType<MobileInputHandler>();
        
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        if (inputHandler == null || characterController == null || playerCamera == null)
            return;

        Vector2 input = inputHandler.GetMovementInput();
        
        // Tính hướng di chuyển dựa trên hướng của camera
        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;
        
        // Loại bỏ thành phần Y để tránh di chuyển lên/xuống
        forward.y = 0;
        right.y = 0;
        
        forward = forward.normalized;
        right = right.normalized;
        
        Vector3 moveDirection = (forward * input.y + right * input.x).normalized;

        // Áp dụng trọng lực
        velocity.y += gravity * Time.deltaTime;

        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Di chuyển
        characterController.Move((moveDirection * moveSpeed + velocity) * Time.deltaTime);
    }
}
