using UnityEngine;

public class MobileInputHandler : MonoBehaviour
{
    [SerializeField] private Joystick joystick;
    [SerializeField] private float rotationSensitivity = 2f;
    
    private Vector2 touchStartPos;
    private float rotationX = 0f;
    private float rotationY = 0f;
    private Camera mainCamera;
    private bool isTouchingRightSide = false;

    private void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
            mainCamera = GetComponent<Camera>();
    }

    private void Update()
    {
        HandleTouchInput();
    }

    private void HandleTouchInput()
    {
        // Xử lý touch input cho xoay camera (bên phải màn hình)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            // Kiểm tra xem touch ở bên phải màn hình (dành cho xoay camera)
            if (touch.position.x > Screen.width / 2f)
            {
                if (touch.phase == TouchPhase.Began)
                {
                    touchStartPos = touch.position;
                    isTouchingRightSide = true;
                }
                else if (touch.phase == TouchPhase.Moved && isTouchingRightSide)
                {
                    Vector2 delta = touch.position - touchStartPos;
                    
                    rotationY += delta.x * rotationSensitivity * Time.deltaTime;
                    rotationX -= delta.y * rotationSensitivity * Time.deltaTime;

                    rotationX = Mathf.Clamp(rotationX, -90f, 90f);

                    ApplyRotation();
                    touchStartPos = touch.position;
                }
                else if (touch.phase == TouchPhase.Ended)
                {
                    isTouchingRightSide = false;
                }
            }
        }
    }

    private void ApplyRotation()
    {
        if (mainCamera != null)
        {
            mainCamera.transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0f);
        }
    }

    public Vector2 GetMovementInput()
    {
        if (joystick != null)
            return joystick.Direction;
        return Vector2.zero;
    }

    public float GetRotationX() => rotationX;
    public float GetRotationY() => rotationY;
}
