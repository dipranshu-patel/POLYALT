using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Flag Models")]
    public GameObject redFlagVisual;
    public GameObject greenFlagVisual;

    [Header("Save")]
    public string saveID = "";

    private bool activated = false;

    void Start()
    {
        // If this checkpoint was already activated in a prev session, restore green flag
        if (SaveManager.Instance != null && SaveManager.Instance.LoadObjectState(saveID))
        {
            activated = true;
            if (redFlagVisual != null) redFlagVisual.SetActive(false);
            if (greenFlagVisual != null) greenFlagVisual.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || activated) return;
        activated = true;

        // Save respawn position
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
            player.currentCheckpoint = transform.position + Vector3.up * 1f;

        // Swap flags: hide red, show green
        if (redFlagVisual != null) redFlagVisual.SetActive(false);
        if (greenFlagVisual != null) greenFlagVisual.SetActive(true);

        // Save to disk
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveObjectState(saveID, true);
            SaveManager.Instance.SaveCheckpoint(transform.position + Vector3.up * 1f);
        }
    }
}
