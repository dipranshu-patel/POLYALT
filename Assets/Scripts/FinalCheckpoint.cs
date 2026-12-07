using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalCheckpoint : MonoBehaviour
{
    [Header("Flag Models")]
    public GameObject redFlag;
    public GameObject greenFlag;

    [Header("Flag Rise Animation")]
    public float flagRiseTargetY = 0f;
    public float flagRiseSpeed = 3f;

    [Header("No Key UI")]
    public GameObject noKeyUI;
    public float noKeyUIDisplayTime = 2.5f;

    [Header("End Game UI")]
    public GameObject thanksUI;
    public float thanksDisplayTime = 3f;
    public GameObject creditsUI;
    public float creditsDisplayTime = 5f;
    public string mainMenuSceneName = "MainMenu";

    [Header("Fade Black")]
    public CanvasGroup fadeBlack;
    public float fadeDuration = 1.5f;

    [Header("Effects")]
    public AudioClip activateSFX;
    public GameObject activateVFX;
    public Vector3 vfxOffset = new Vector3(0, 1f, 0);

    [Header("Save")]
    public string saveID = "";

    private bool playerInRange = false;
    private bool activated = false;

    void Start()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.LoadObjectState(saveID))
        {
            activated = true;
            if (redFlag != null) redFlag.SetActive(false);
            if (greenFlag != null) greenFlag.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (!activated && GameManager.Instance != null)
                GameManager.Instance.SetInteractPrompt(this, true, true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (GameManager.Instance != null)
                GameManager.Instance.SetInteractPrompt(this, false, true);
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SetInteractPrompt(this, false, true);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (!playerInRange || activated) return;

        if (Input.GetKeyDown(KeyCode.E))
            Interact();
    }

    public void Interact()
    {
        if (!playerInRange || activated) return;

        if (!GameManager.Instance.playerHasKey)
        {
            if (noKeyUI != null)
                StartCoroutine(ShowThenHide(noKeyUI, noKeyUIDisplayTime));
            return;
        }

        activated = true;
        GameManager.Instance.SetPlayerHasKey(false);
        GameManager.Instance.SetInteractPrompt(this, false, true);

        Vector3 spawnPos = transform.position + Vector3.up * 1f;

        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
            player.currentCheckpoint = spawnPos;

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveObjectState(saveID, true);
            SaveManager.Instance.SaveCheckpoint(spawnPos);
        }

        StartCoroutine(ActivateSequence());
    }

    IEnumerator ActivateSequence()
    {
        if (activateSFX != null)
            AudioManager.PlaySFX(activateSFX, transform.position);

        if (redFlag != null)
            redFlag.SetActive(true);
        yield return StartCoroutine(RiseFlag(redFlag));

        if (activateVFX != null)
        {
            GameObject effect = Instantiate(activateVFX, transform.position + vfxOffset, Quaternion.identity);
            Destroy(effect, 3f);
        }

        yield return new WaitForSeconds(0.4f);

        if (redFlag != null) redFlag.SetActive(false);
        if (greenFlag != null) greenFlag.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        yield return StartCoroutine(FadeToBlack());

        if (thanksUI != null)
            thanksUI.SetActive(true);
        yield return new WaitForSeconds(thanksDisplayTime);

        if (thanksUI != null) thanksUI.SetActive(false);
        if (creditsUI != null) creditsUI.SetActive(true);
        yield return new WaitForSeconds(creditsDisplayTime);

        if (creditsUI != null) creditsUI.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    IEnumerator FadeToBlack()
    {
        if (fadeBlack == null) yield break;

        fadeBlack.blocksRaycasts = true;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeBlack.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        fadeBlack.alpha = 1f;
    }

    IEnumerator RiseFlag(GameObject flag)
    {
        if (flag == null) yield break;

        Vector3 startPos = flag.transform.localPosition;
        Vector3 targetPos = new Vector3(startPos.x, flagRiseTargetY, startPos.z);

        while (Vector3.Distance(flag.transform.localPosition, targetPos) > 0.011f)
        {
            flag.transform.localPosition = Vector3.MoveTowards(flag.transform.localPosition, targetPos, flagRiseSpeed * Time.deltaTime);
            yield return null;
        }

        flag.transform.localPosition = targetPos;
    }

    IEnumerator ShowThenHide(GameObject obj, float duration)
    {
        obj.SetActive(true);
        yield return new WaitForSeconds(duration);
        obj.SetActive(false);
    }
}