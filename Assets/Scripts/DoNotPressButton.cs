using System.Collections;
using UnityEngine;

public class DoNotPressButton : MonoBehaviour
{
    [Header("Reward")]
    public int coinReward = 3;

    [Header("Button Animation")]
    public float pressDepth = 0.15f;

    [Header("Effects")]
    public GameObject partyConfettiVFX;
    public Vector3 vfxOffset = new Vector3(0, 0.5f, 0);
    public AudioClip rewardSFX;

    [Header("Save")]
    public string saveID = "";

    private bool pressed = false;

    void Start()
    {
        // If btn was already pressed before, disable it so coins aren't given again
        if (SaveManager.Instance != null && SaveManager.Instance.LoadObjectState(saveID))
        {
            pressed = true;
            gameObject.SetActive(false);
        }
    }

    // Player steps on the button top surface
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || pressed) return;
        pressed = true;

        // Save immediately when pressed
        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveObjectState(saveID, true);

        StartCoroutine(PressRoutine());
    }

    IEnumerator PressRoutine()
    {
        // Physically press down
        transform.position += Vector3.down * pressDepth;

        yield return new WaitForSeconds(0.2f);

        if (partyConfettiVFX != null)
        {
            GameObject effect = Instantiate(partyConfettiVFX, transform.position + vfxOffset, Quaternion.identity);
            Destroy(effect, 4f);
        }

        if (rewardSFX != null)
            AudioManager.PlaySFX(rewardSFX, transform.position);

        if(GameManager.Instance != null)
            GameManager.Instance.AddCoins(coinReward);

        yield return new WaitForSeconds(0.5f);

        // Spring back up
        transform.position += Vector3.up * pressDepth;
    }
}
