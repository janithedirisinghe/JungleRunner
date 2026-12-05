using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Lanes")]
    public float laneDistance = 2f;
    public float laneChangeSpeed = 12f;
    private int currentLane = 1;

    [Header("Run")]
    public float forwardSpeed = 8f;
    public float maxSpeed = 24f;
    public float acceleration = 0.1f;

    [Header("Jump / Gravity")]
    public float jumpForce = 8f;
    public float gravity = -24f;
    private float verticalVelocity;

    [Header("Slide")]
    public float slideDuration = 0.8f;
    private bool isSliding;
    private float slideTimer;
    private float defaultHeight;

    [Header("Swipe")]
    public float minSwipeDistance = 50f;

    private CharacterController controller;
    private Vector2 touchStart;
    public Animator animator;

    [Header("Lane Change Tilt")]
    public Transform characterModel;
    public float tiltAngle = 15f;
    public float tiltSpeed = 10f;

    // tutorial hooks
    public static event Action LaneChanged;
    public static event Action Jumped;
    public static event Action Slid;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        defaultHeight = controller.height;

        if (GetComponent<CoinMagnet>() == null) gameObject.AddComponent<CoinMagnet>();
        if (EffectsManager.Instance != null) EffectsManager.Instance.AttachDustTrail(transform);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm != null && (gm.IsDying || gm.IsGameOver)) return;   // freeze during death

        float targetMax = (DifficultyManager.Instance != null)
            ? DifficultyManager.Instance.TargetSpeed : maxSpeed;
        forwardSpeed = Mathf.MoveTowards(forwardSpeed, targetMax, acceleration * Time.deltaTime);
        forwardSpeed = Mathf.Min(forwardSpeed, maxSpeed);

        HandleInput();
        HandleSlideTimer();
        Move();
        HandleTilt();
    }

    void HandleTilt()
    {
        float targetX = (currentLane - 1) * laneDistance;
        float diff = targetX - transform.position.x;
        float targetTilt = 0f;
        if (Mathf.Abs(diff) > 0.1f)
            targetTilt = diff > 0 ? -tiltAngle : tiltAngle;

        if (characterModel != null)
        {
            Vector3 rot = characterModel.localEulerAngles;
            float currentTilt = rot.z > 180f ? rot.z - 360f : rot.z;
            float newTilt = Mathf.Lerp(currentTilt, targetTilt, tiltSpeed * Time.deltaTime);
            characterModel.localEulerAngles = new Vector3(rot.x, rot.y, newTilt);
        }
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))  MoveLane(-1);
        if (Input.GetKeyDown(KeyCode.RightArrow)) MoveLane(1);
        if (Input.GetKeyDown(KeyCode.UpArrow))    Jump();
        if (Input.GetKeyDown(KeyCode.DownArrow))  StartSlide();

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
                touchStart = touch.position;
            else if (touch.phase == TouchPhase.Ended)
                DetectSwipe(touchStart, touch.position);
        }
    }

    void DetectSwipe(Vector2 start, Vector2 end)
    {
        Vector2 delta = end - start;
        if (delta.magnitude < minSwipeDistance) return;
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            MoveLane(delta.x > 0 ? 1 : -1);
        else if (delta.y > 0) Jump();
        else StartSlide();
    }

    void MoveLane(int direction)
    {
        int newLane = Mathf.Clamp(currentLane + direction, 0, 2);
        if (newLane != currentLane)
        {
            currentLane = newLane;
            TrySetTrigger(direction < 0 ? "StrafeLeft" : "StrafeRight");
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySwoosh();
            LaneChanged?.Invoke();
        }
    }

    void Jump()
    {
        // during the tutorial freeze, just acknowledge the gesture
        if (Time.timeScale < 0.01f)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();
            Jumped?.Invoke();
            return;
        }
        if (controller.isGrounded)
        {
            verticalVelocity = jumpForce;
            TrySetTrigger("Jump");
            if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();
            Jumped?.Invoke();
        }
    }

    void StartSlide()
    {
        // during the tutorial freeze, just acknowledge the gesture
        if (Time.timeScale < 0.01f)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySlide();
            Slid?.Invoke();
            return;
        }
        if (!isSliding)
        {
            isSliding = true;
            slideTimer = slideDuration;
            controller.height = defaultHeight * 0.5f;
            TrySetTrigger("Slide");
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySlide();
            Slid?.Invoke();
        }
    }

    void HandleSlideTimer()
    {
        if (!isSliding) return;
        slideTimer -= Time.deltaTime;
        if (slideTimer <= 0f)
        {
            isSliding = false;
            controller.height = defaultHeight;
        }
    }

    void Move()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -1f;
        verticalVelocity += gravity * Time.deltaTime;

        float targetX = (currentLane - 1) * laneDistance;
        float newX = Mathf.Lerp(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime);
        float lateral = newX - transform.position.x;

        controller.Move(new Vector3(
            lateral,
            verticalVelocity * Time.deltaTime,
            forwardSpeed * Time.deltaTime));
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!hit.gameObject.CompareTag("Obstacle")) return;

        var gm = GameManager.Instance;
        if (gm != null && gm.PlayerInvincible) return;

        if (PowerUpManager.Instance != null && PowerUpManager.Instance.TryConsumeShield())
        {
            hit.gameObject.SetActive(false);
            if (EffectsManager.Instance != null)
                EffectsManager.Instance.PowerBurst(hit.point);
            Haptics.Medium();
            return;
        }

        if (gm != null) gm.GameOver();
    }

    // ── Death / Revive hooks (called by GameManager) ──────────────
    public void OnDeath()
    {
        TrySetTrigger("Die");   // optional "Die" trigger in your Animator
    }

    public void ReviveReset()
    {
        controller.enabled = false;

        // find safe ground a bit ahead, back in the center lane
        float z = transform.position.z + 3f;
        float y = 1.2f;
        if (Physics.Raycast(new Vector3(0f, 10f, z), Vector3.down, out RaycastHit hitInfo, 30f))
            y = hitInfo.point.y + 1.1f;

        transform.position = new Vector3(0f, y, z);
        currentLane = 1;
        verticalVelocity = 0f;
        isSliding = false;
        controller.height = defaultHeight;
        forwardSpeed = Mathf.Min(forwardSpeed, 10f);   // ease back in

        controller.enabled = true;
    }

    // set animator triggers without errors if the parameter doesn't exist
    void TrySetTrigger(string name)
    {
        if (animator == null) return;
        foreach (var p in animator.parameters)
            if (p.type == AnimatorControllerParameterType.Trigger && p.name == name)
            {
                animator.SetTrigger(name);
                return;
            }
    }
}
