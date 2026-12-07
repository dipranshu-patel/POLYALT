using UnityEngine;

public class LadderClimb : MonoBehaviour
{
    [Header("Climb Settings")]
    public float climbSpeed = 3f;

    private bool playerInZone = false;
    private PlayerController playerController;
    private CharacterController cc;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerController = other.GetComponent<PlayerController>();
            cc = other.GetComponent<CharacterController>();
            playerInZone = true;
            playerController.isOnLadder = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            if (playerController != null)
                playerController.isOnLadder = false;
            playerController = null;
            cc = null;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (!playerInZone || playerController == null || cc == null) return;

        bool climbHeld = Input.GetKey(KeyCode.W) ||
                         (MobileControls.Instance != null && MobileControls.Instance.MoveInput.y > 0.2f);

        if (climbHeld)
        {
            cc.Move(Vector3.up * climbSpeed * Time.deltaTime);
        }
    }
}