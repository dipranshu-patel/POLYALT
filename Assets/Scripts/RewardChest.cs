using System.Collections;
using UnityEngine;

public class RewardChest : MonoBehaviour
{
    [Header("Reward")]
    public int coinReward = 3;

    [Header("Animation")]
    public Animator chestAnimator;
    public string openTriggerName = "Open";

    [Header("Coin Inside (Child Models)")]
    public GameObject[] coinsInside;

    [Header("Effects")]
    public GameObject openVFX;
    public Vector3 vfxOffset = new Vector3(0, 0.5f, 0);
    public AudioClip openSFX;

    [Header("Save")]
    public string saveID = "";

    private bool isOpened = false;
    private bool playerInRange = false;

    void Start()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.LoadObjectState(saveID))
        {
            isOpened = true;

            if (coinsInside != null)
                foreach (GameObject coin in coinsInside)
                    if (coin != null) coin.SetActive(false);

            if (chestAnimator != null)
                chestAnimator.SetTrigger(openTriggerName);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (playerInRange && !isOpened && Input.GetKeyDown(KeyCode.E))
            Interact();
    }

    public void Interact()
    {
        if (!playerInRange || isOpened) return;

        isOpened = true;
        if (GameManager.Instance != null)
            GameManager.Instance.SetInteractPrompt(this, false);
        StartCoroutine(OpenChestRoutine());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (!isOpened && GameManager.Instance != null)
                GameManager.Instance.SetInteractPrompt(this, true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (GameManager.Instance != null)
                GameManager.Instance.SetInteractPrompt(this, false);
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SetInteractPrompt(this, false);
    }

    IEnumerator OpenChestRoutine()
    {
        if (chestAnimator != null)
            chestAnimator.SetTrigger(openTriggerName);

        yield return new WaitForSeconds(1.0f);

        if (openSFX != null)
            AudioManager.PlaySFX(openSFX, transform.position);

        if (openVFX != null)
        {
            GameObject effect = Instantiate(openVFX, transform.position + vfxOffset, Quaternion.identity);
            Destroy(effect, 3f);
        }

        yield return new WaitForSeconds(0.4f);

        if (GameManager.Instance != null)
            GameManager.Instance.AddCoins(coinReward);

        if (coinsInside != null)
            foreach (GameObject coin in coinsInside)
                if (coin != null) coin.SetActive(false);

        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveObjectState(saveID, true);
    }
}