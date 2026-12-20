using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRunner : MonoBehaviour
{
    private Vector2 touchStartPos;
    private bool isSwiping = false;
    private float minSwipeDistance = 50f;
    public float forwardSpeed = 12f;
    public float maxSpeed = 28f;
    public float speedIncreaseRate = 0.25f;
    public float laneDistance = 2f;
    public float laneSwitchSpeed = 10f;

    [Header("Jump & Slide")]
    public float jumpForce = 7.5f;
    public float gravity = -20f;
    public float slideDuration = 0.6f;

    private int currentLane = 1; // 0 = Left, 1 = Middle, 2 = Right
    private float verticalVelocity = 0f;
    private float groundY = 1.5f;
    private bool isSliding = false;
    private float slideTimer = 0f;
    private Vector3 originalScale;

    void Start()
    {
        groundY = transform.position.y;
        originalScale = transform.localScale;
    }

    void Update()
    {
        DetectSwipe();

        // Always move forward along Z axis
        // Gradually increase speed up to maxSpeed
        if (forwardSpeed < maxSpeed)
    {
    forwardSpeed += speedIncreaseRate * Time.deltaTime;
    }
        Vector3 move = Vector3.forward * forwardSpeed * Time.deltaTime;
        transform.Translate(move, Space.World);

        bool isGrounded = transform.position.y <= groundY + 0.05f;

        if (Keyboard.current != null)
        {
            // Left / Right lane switching
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)
                currentLane = Mathf.Min(2, currentLane + 1);

            if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame)
                currentLane = Mathf.Max(0, currentLane - 1);

            // Jump (Space, W, or Up Arrow)
            if (isGrounded && !isSliding && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame))
            {
                verticalVelocity = jumpForce;
            }

            // Slide (S or Down Arrow)
            if (isGrounded && !isSliding && (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame))
            {
                StartSlide();
            }
        }

        // Apply Gravity & vertical position
        Vector3 pos = transform.position;
        if (pos.y > groundY || verticalVelocity > 0f)
        {
            verticalVelocity += gravity * Time.deltaTime;
            pos.y += verticalVelocity * Time.deltaTime;

            if (pos.y <= groundY)
            {
                pos.y = groundY;
                verticalVelocity = 0f;
            }
        }

        // Smoothly slide into the target lane
        float targetX = (currentLane - 1) * laneDistance;
        pos.x = Mathf.Lerp(pos.x, targetX, laneSwitchSpeed * Time.deltaTime);
        transform.position = pos;

        // Handle Slide timer
        if (isSliding)
        {
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0f)
            {
                isSliding = false;
                transform.localScale = originalScale;
                groundY = 1.5f;
            }
        }
    }

    void DetectSwipe()
    {
        if (Input.touchCount > 0)
        {
            UnityEngine.Touch touch = Input.GetTouch(0);

            if (touch.phase == UnityEngine.TouchPhase.Began)
            {
                touchStartPos = touch.position;
                isSwiping = true;
            }
            else if (touch.phase == UnityEngine.TouchPhase.Ended && isSwiping)
            {
                Vector2 delta = touch.position - touchStartPos;
                isSwiping = false;

                if (delta.magnitude < minSwipeDistance) return;

                bool isGrounded = transform.position.y <= groundY + 0.05f;

                if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                {
                    if (delta.x > 0)
                        currentLane = Mathf.Min(2, currentLane + 1);
                    else
                        currentLane = Mathf.Max(0, currentLane - 1);
                }
                else
                {
                    if (delta.y > 0 && isGrounded && !isSliding)
                        verticalVelocity = jumpForce;
                    else if (delta.y < 0 && isGrounded && !isSliding)
                        StartSlide();
                }
            }
        }
    }

    void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;
        transform.localScale = new Vector3(originalScale.x, originalScale.y * 0.5f, originalScale.z);
        groundY = 1.0f; // Keep capsule resting on the road while crouched
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerGameOver();
            }
        }
    }
}