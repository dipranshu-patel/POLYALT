using UnityEngine;

[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(Rigidbody))]
public class LoopingPlatform : MonoBehaviour
{
    public enum MoveType { Horizontal, UpDown }

    [Header("Platform Type")]
    public MoveType moveType = MoveType.Horizontal;

    public enum Direction { Left, Right, Forward, Backward }
    [Header("Horizontal Settings")]
    public Direction moveDirection = Direction.Left;
    public float moveDistance = 5f;

    [Header("UpDown Settings")]
    public float upDistance = 3f;
    public float downDistance = 2f;

    [Header("Speed")]
    public float moveSpeed = 3f;

    private Rigidbody rb;
    private Collider solidCollider;
    private Vector3 pointA;
    private Vector3 pointB;
    private bool movingToB = true;
    private Vector3 deltaPosition;

    // Player currently standing on this platform
    private CharacterController attachedPlayer = null;
    private PlayerController attachedPlayerController = null;

    // Fallback tracking for rising platforms catching a falling player
    private CharacterController nearbyPlayer = null;
    private PlayerController nearbyPlayerController = null;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.None;

        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            if (!col.isTrigger)
            {
                solidCollider = col;
                break;
            }
        }

        Vector3 start = transform.position;

        if (moveType == MoveType.Horizontal)
        {
            pointA = start;
            pointB = start + GetHorizontalDirection() * moveDistance;
        }
        else
        {
            pointA = start + Vector3.up * upDistance;
            pointB = start - Vector3.up * downDistance;
        }
    }

    void Update()
    {
        Vector3 oldPos = transform.position;
        Vector3 target = movingToB ? pointB : pointA;
        Vector3 newPos = Vector3.MoveTowards(oldPos, target, moveSpeed * Time.deltaTime);
        deltaPosition = newPos - oldPos;

        bool canCarry = attachedPlayer != null &&
                        attachedPlayer.enabled &&
                        (attachedPlayerController == null || !attachedPlayerController.IsJumping);

        if (deltaPosition.y >= 0f)
        {
            // Horizontal or UP: move player FIRST so platform never overtakes player's feet
            if (canCarry && deltaPosition != Vector3.zero)
            {
                attachedPlayer.Move(deltaPosition);
            }
            else if (deltaPosition.y > 0f && nearbyPlayer != null && nearbyPlayer.enabled &&
                     solidCollider != null && (nearbyPlayerController == null || !nearbyPlayerController.IsJumping))
            {
                // Catch a player falling onto a rising platform so they never clip through
                float feetY = nearbyPlayer.bounds.min.y;
                float oldTop = solidCollider.bounds.max.y;
                float newTop = oldTop + deltaPosition.y;

                if (feetY >= oldTop - 0.15f && feetY <= newTop + 0.02f)
                    nearbyPlayer.Move(new Vector3(0f, (newTop + 0.01f) - feetY, 0f));
            }

            transform.position = newPos;
            Physics.SyncTransforms();
        }
        else
        {
            // DOWN: move platform FIRST so collider clears space, then move player with it
            transform.position = newPos;
            Physics.SyncTransforms();

            if (canCarry && deltaPosition != Vector3.zero)
                attachedPlayer.Move(deltaPosition);
        }

        if (Vector3.Distance(newPos, target) < 0.02f)
            movingToB = !movingToB;
    }

    public void AttachPlayer(CharacterController cc, PlayerController pc)
    {
        attachedPlayer = cc;
        attachedPlayerController = pc;
    }

    public void DetachPlayer(PlayerController pc)
    {
        if (attachedPlayerController == pc)
        {
            attachedPlayer = null;
            attachedPlayerController = null;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (nearbyPlayer == null)
        {
            nearbyPlayer = other.GetComponent<CharacterController>();
            nearbyPlayerController = other.GetComponent<PlayerController>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        nearbyPlayer = null;
        nearbyPlayerController = null;
    }

    public Vector3 GetDeltaPosition() => deltaPosition;

    private Vector3 GetHorizontalDirection()
    {
        switch (moveDirection)
        {
            case Direction.Left: return Vector3.left;
            case Direction.Right: return Vector3.right;
            case Direction.Forward: return Vector3.forward;
            case Direction.Backward: return Vector3.back;
            default: return Vector3.left;
        }
    }

    private void OnDrawGizmos()
    {
        Vector3 start = transform.position;
        Gizmos.color = Color.yellow;

        if (moveType == MoveType.UpDown)
        {
            Gizmos.DrawLine(start + Vector3.up * upDistance, start - Vector3.up * downDistance);
        }
        else
        {
            Vector3 end = start + GetHorizontalDirection() * moveDistance;
            Gizmos.DrawLine(start, end);
            Gizmos.DrawSphere(end, 0.2f);
        }
    }
}