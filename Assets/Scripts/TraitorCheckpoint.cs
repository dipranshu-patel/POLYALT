using UnityEngine;

public class TraitorCheckpoint : MonoBehaviour
{
    [Header("Effects")]
    public GameObject explosionVFX;
    public Vector3 vfxOffset = new Vector3(0, 1f, 0);
    public AudioClip explosionSFX;

    [Header("Save")]
    public string saveID = "";

    private bool activated = false;

    void Start()
    {
        // If this trap already fired before, disable it so it doesn't explode again
        if (SaveManager.Instance != null && SaveManager.Instance.LoadObjectState(saveID))
        {
            activated = true;
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || activated) return;
        activated = true;

        // Save that this trap fired
        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveObjectState(saveID, true);

        if (explosionVFX != null)
        {
            GameObject effect = Instantiate(explosionVFX, transform.position + vfxOffset, Quaternion.identity);
            Destroy(effect, 3f);
        }

        if (explosionSFX != null)
            AudioManager.PlaySFX(explosionSFX, transform.position);

        other.GetComponent<PlayerController>()?.Die();
        gameObject.SetActive(false);
    }
}
