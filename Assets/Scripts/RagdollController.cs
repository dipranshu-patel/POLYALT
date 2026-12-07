using System.Collections;
using UnityEngine;

public class RagdollController : MonoBehaviour
{
    [Header("Character Hips Bone")]
    public Transform hipsTransform;

    [Header("Timing")]
    public float minRagdollTime = 0.8f;
    public float maxRagdollTime = 4f;
    public float stoppedThreshold = 0.12f; // Speed below this means char has stopped moving

    [Header("Void Safety")]
    public float voidYLevel = -12f; // If ragdoll goes below this Y level force respawn

    private Rigidbody[] ragdollRigidbodies;
    private Collider ragdollColliders;
    private Animator animator;
    private CharacterController charController;
    private PlayerController playerController;
    private bool isRagdolling = false;

    
    void Awake()
    {
        ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentInChildren<Collider>(true);
        animator = GetComponentInChildren<Animator>();
        charController = GetComponent<CharacterController>();
        playerController = GetComponent<PlayerController>();
    }

    void Start()
    {
        SetRagdollActive(false); // Begin with ragdoll physics turned off
    }

    private void SetRagdollActive(bool on)
    {
        foreach (Rigidbody rb in ragdollRigidbodies)
            rb.isKinematic = !on;

        if (animator != null) 
            animator.enabled = !on;

        if (charController != null) 
            charController.enabled = !on;
    }

    public void EnableRagdoll()
    {
        EnableRagdollWithForce(Vector3.zero);
    }

    public void EnableRagdollWithForce(Vector3 force)
    {
        if (isRagdolling) return;
        isRagdolling = true;

        SetRagdollActive(true);

        if (force != Vector3.zero && hipsTransform != null)
        {
            Rigidbody hipsRb = hipsTransform.GetComponent<Rigidbody>();
            if (hipsRb != null)
                hipsRb.AddForce(force, ForceMode.Impulse);
        }

        StartCoroutine(WaitAndRecover());
    }

    private IEnumerator WaitAndRecover()
    {
        float elapsed = 0f;

        while (elapsed < maxRagdollTime)
        {
            elapsed += Time.deltaTime;

            // If ragdoll fell into void, recover immediately
            if (hipsTransform != null && hipsTransform.position.y < voidYLevel)
                break;

            // After min time, check if char has stopped moving
            if (elapsed >= minRagdollTime)
            {
                bool stopped = true;
                foreach (Rigidbody rb in ragdollRigidbodies)
                {
                    if (rb.linearVelocity.magnitude > stoppedThreshold)
                    {
                        stopped = false; 
                        break;
                    }
                }
                if (stopped) break;
            }
            yield return null;
        }
        // Small natural pause before getting up
        yield return new WaitForSeconds(0.25f);

        Recover();
    }

    private void Recover()
    {
        isRagdolling = false;

        if (hipsTransform != null)
            transform.position = hipsTransform.position;

        SetRagdollActive(false);

        playerController.RespawnAtCheckpoint();
    }

    public bool IsRagdolling()
    {
        return isRagdolling;
    }
}
