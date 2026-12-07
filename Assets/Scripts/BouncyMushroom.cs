using UnityEngine;

public class BouncyMushroom : MonoBehaviour
{
    [Header("Launch Settings")]
    public float bounceForce = 28f;
    public float upwardBias = 0.75f;

    [Header("Effects")]
    public GameObject bounceVFX;
    public Vector3 vfxOffset = new Vector3(0, 0.5f, 0);
    public AudioClip bounceSFX;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Vector3 bounceDir = (other.transform.position - transform.position).normalized;

            bounceDir.y = upwardBias;
            bounceDir = bounceDir.normalized;

            player.Launch(bounceDir, bounceForce, false);
        }

        if (bounceVFX != null)
        {
            GameObject effect = Instantiate(bounceVFX, transform.position + vfxOffset, Quaternion.identity);
            Destroy(effect, 2f);
        }

        if (bounceSFX != null)
            AudioManager.PlaySFX(bounceSFX, transform.position);
    }
}
