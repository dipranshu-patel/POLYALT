using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float jumpHeight = 2.2f;
    public float gravity = -25f;

    [Header("Respawn")]
    public Vector3 currentCheckpoint;

    [Header("Animation")]
    public Animator animator;

    public CameraFollow cameraFollow;
    public bool isOnLadder = false;
    public bool isOnMovingPlatform = false;
    public bool IsJumping => velocity.y > 0.01f;

    private CharacterController controller;
    private RagdollController ragdoll;
    private Vector3 velocity;

    private float coyoteTime = 0.12f;
    private float coyoteTimer = 0f;

    private LoopingPlatform currentPlatform = null;
    private LoopingPlatform hitPlatformThisFrame = null;
    private float platformGraceTime = 0.05f;
    private float platformGraceTimer = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        controller.minMoveDistance = 0f; // Ensures smooth tiny frame steps on moving platforms
        ragdoll = GetComponent<RagdollController>();
        currentCheckpoint = transform.position;

        if (SaveManager.Instance != null)
        {
            currentCheckpoint = SaveManager.Instance.LoadCheckpointPosition(transform.position);
            RespawnAtCheckpoint();
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // Block input if ragdolling
        if (ragdoll != null && ragdoll.IsRagdolling()) return;

        hitPlatformThisFrame = null;

        bool wasOnPlatform = currentPlatform != null;
        bool isGroundedBeforeMove = controller.isGrounded || wasOnPlatform;

        // Coyote time - grace window for jump
        if (isGroundedBeforeMove)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        bool canJump = coyoteTimer > 0f;

        bool jumpPressed = Input.GetButtonDown("Jump") || (MobileControls.Instance != null && MobileControls.Instance.JumpTriggered);

        if (isOnLadder)
        {
            DetachPlatform();
            velocity.y = 0f;
            velocity.x = 0f;
            velocity.z = 0f;
        }
        else if (wasOnPlatform && velocity.y <= 0f)
        {
            // Keep player gently pressed onto the moving platform surface
            velocity.y = -3f;
            velocity.x = Mathf.MoveTowards(velocity.x, 0, 4f * Time.deltaTime);
            velocity.z = Mathf.MoveTowards(velocity.z, 0, 4f * Time.deltaTime);

            if (jumpPressed && canJump)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                coyoteTimer = 0f;
                DetachPlatform();
            }
        }
        else
        {
            if (controller.isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
                velocity.x = 0f;
                velocity.z = 0f;
            }
            else
            {
                velocity.x = Mathf.MoveTowards(velocity.x, 0, 4f * Time.deltaTime);
                velocity.z = Mathf.MoveTowards(velocity.z, 0, 4f * Time.deltaTime);
            }

            if (jumpPressed && canJump)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                coyoteTimer = 0f;
                DetachPlatform();
            }

            velocity.y += gravity * Time.deltaTime;
        }

        // Horizontal movement (PC WASD + mobile left drag)
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        if (MobileControls.Instance != null && MobileControls.Instance.MoveInput != Vector2.zero)
        {
            moveX = MobileControls.Instance.MoveInput.x;
            moveZ = MobileControls.Instance.MoveInput.y;
        }

        Vector3 move = Vector3.zero;
        if (!isOnLadder)
        {
            float camYaw = cameraFollow != null ? cameraFollow.yaw : 0f;
            Quaternion camRot = Quaternion.Euler(0, camYaw, 0);
            Vector3 rawMove = camRot * Vector3.right * moveX + camRot * Vector3.forward * moveZ;
            move = Vector3.ClampMagnitude(rawMove, 1f);
            controller.Move(move * moveSpeed * Time.deltaTime);

            if (move.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(move);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 15f * Time.deltaTime);
            }
        }

        controller.Move(velocity * Time.deltaTime);

        // Update platform attachment from actual floor collisions this frame
        if (hitPlatformThisFrame != null && velocity.y <= 0.01f)
        {
            if (currentPlatform != hitPlatformThisFrame)
                DetachPlatform();

            currentPlatform = hitPlatformThisFrame;
            currentPlatform.AttachPlayer(controller, this);
            platformGraceTimer = platformGraceTime;
        }
        else if (currentPlatform != null)
        {
            if (velocity.y > 0.01f)
            {
                DetachPlatform();
            }
            else
            {
                platformGraceTimer -= Time.deltaTime;
                if (platformGraceTimer <= 0f)
                    DetachPlatform();
            }
        }

        isOnMovingPlatform = currentPlatform != null;

        // Animations
        bool groundedNow = controller.isGrounded || isOnMovingPlatform;
        if (animator != null)
        {
            animator.SetFloat("Speed", move.magnitude);
            animator.SetBool("IsGrounded", groundedNow);
            animator.SetBool("IsJumping", velocity.y > 0.1f && !groundedNow);
        }
    }

    private void DetachPlatform()
    {
        if (currentPlatform != null)
        {
            currentPlatform.DetachPlayer(this);
            currentPlatform = null;
        }
        isOnMovingPlatform = false;
        platformGraceTimer = 0f;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // TrollPlatform detection
        if (hit.moveDirection.y < -0.3f)
        {
            TrollPlatform tp = hit.collider.GetComponent<TrollPlatform>();
            if (tp != null) tp.TriggerTrap();
        }

        // Moving platform floor detection (normal.y > 0.5 means standing on top, not touching side walls)
        if (hit.normal.y > 0.5f)
        {
            LoopingPlatform lp = hit.collider.GetComponentInParent<LoopingPlatform>();
            if (lp != null)
                hitPlatformThisFrame = lp;
        }
    }

    public void Die()
    {
        DetachPlatform();
        if (ragdoll != null)
            ragdoll.EnableRagdoll();
        else
            RespawnAtCheckpoint();
    }

    private void DieFromVoid()
    {
        RespawnAtCheckpoint();
    }

    public void RespawnAtCheckpoint()
    {
        DetachPlatform();
        if (GameManager.Instance != null) GameManager.Instance.ClearInteractPrompts();
        if (controller != null) controller.enabled = false;
        transform.position = currentCheckpoint;
        velocity = Vector3.zero;
        if (controller != null) controller.enabled = true;
    }

    public void Launch(Vector3 direction, float force, bool triggerRagdoll = true)
    {
        Vector3 launchVelocity = direction.normalized * force;

        if (triggerRagdoll && ragdoll != null)
        {
            DetachPlatform();
            ragdoll.EnableRagdollWithForce(launchVelocity);
        }
        else
        {
            if (launchVelocity.y > 0.01f) DetachPlatform();
            velocity = launchVelocity;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("KillZone"))
            DieFromVoid();
    }
}