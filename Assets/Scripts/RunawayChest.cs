using System.Collections;
using UnityEngine;

public class RunawayChest : MonoBehaviour
{
    [Header("Runaway Settings")]
    public float triggerRadius = 3.5f; // How close player must get to trigger a jump
    public float escapeDistance = 5f; // How far chest jumps each time
    public int movesBeforeExplode = 3; // Jumps before explosion
    public float cooldownBetweenMoves = 0.8f; // Seconds between each jump

    [Header("Explosion")]
    public GameObject explosionVFX;
    public Vector3 vfxOffset = new Vector3(0, 0.5f, 0);
    public AudioClip explosionSFX;
    public float killRadius = 5f;

    private Transform playerTransform;
    private int movesCount = 0;
    private bool exploded = false;
    private bool onCooldown = false;
    private bool chestIsActive = false;

    // Activation: outer trigger starts tracking the player
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerTransform = other.transform;
        chestIsActive = true;
    }

    void Update()
    {
        if (!chestIsActive || exploded || playerTransform == null || onCooldown) return;

        float dist = Vector3.Distance(transform.position, playerTransform.position);
        if (dist < triggerRadius)
        {
            movesCount++;
            if (movesCount >= movesBeforeExplode)
                StartCoroutine(Explode());
            else
                StartCoroutine(JumpAway());
        }
    }

    IEnumerator JumpAway()
    {
        onCooldown = true;
        // Snap to a new position away from the player
        Vector3 awayDir = (transform.position - playerTransform.position).normalized;
        awayDir.y = 0;
        transform.position += awayDir * escapeDistance;
        yield return new WaitForSeconds(cooldownBetweenMoves);
        onCooldown = false;
    }

    IEnumerator Explode()
    {
        exploded = true;

        if (explosionVFX != null)
        {
            GameObject effect = Instantiate(explosionVFX, transform.position + vfxOffset, Quaternion.identity);
            Destroy(effect, 3f);
        }
        if (explosionSFX != null)
            AudioManager.PlaySFX(explosionSFX, transform.position);

        if (Vector3.Distance(transform.position, playerTransform.position) < killRadius)
            playerTransform.GetComponent<PlayerController>()?.Die();

        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
    }
}
