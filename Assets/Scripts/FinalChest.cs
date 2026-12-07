using System.Collections;
using UnityEngine;

public class FinalChest : MonoBehaviour
{
    [Header("Coin Requirement")]
    public int coinsRequired = 10;

    [Header("Animation")]
    public Animator chestAnimator;
    public string openTriggerName = "Open";

    [Header("Key")]
    public GameObject keyVisual;
    public Vector3 keyOffset = new Vector3(0, 0.5f, 0);

    [Header("Effects")]
    public AudioClip openSFX;

    [Header("Locked UI")]
    public GameObject lockedUI;

    [Header("Save")]
    public string saveID = "";

    private bool opened = false;
    private bool playerInRange = false;

    void Start()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.LoadObjectState(saveID))
        {
            opened = true;
            gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (playerInRange && !opened && Input.GetKeyDown(KeyCode.E))
            Interact();
    }

    public void Interact()
    {
        if (!playerInRange || opened) return;

        if (GameManager.Instance.coinsCollected < coinsRequired)
        {
            if (lockedUI != null)
                StartCoroutine(ShowThenHide(lockedUI, 2.5f));
            return;
        }

        opened = true;
        if (GameManager.Instance != null)
            GameManager.Instance.SetInteractPrompt(this, false);
        StartCoroutine(OpenChest());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (!opened && GameManager.Instance != null)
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

    IEnumerator OpenChest()
    {
        if (chestAnimator != null)
            chestAnimator.SetTrigger(openTriggerName);

        yield return new WaitForSeconds(1f);

        if (openSFX != null)
            AudioManager.PlaySFX(openSFX, transform.position);

        if (keyVisual != null)
        {
            keyVisual.SetActive(true);
            keyVisual.transform.position = transform.position + keyOffset;
        }

        yield return new WaitForSeconds(0.4f);

        GameManager.Instance.SetPlayerHasKey(true);

        if (keyVisual != null)
            keyVisual.SetActive(false);

        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveObjectState(saveID, true);
    }

    IEnumerator ShowThenHide(GameObject obj, float duration)
    {
        obj.SetActive(true);
        yield return new WaitForSeconds(duration);
        obj.SetActive(false);
    }
}