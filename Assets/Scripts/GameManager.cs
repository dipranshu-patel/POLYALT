using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Coin UI")]
    public TextMeshProUGUI coinText;
    public int coinsCollected = 0;
    public int coinsRequiredForChest = 10;

    [Header("Coin Popup")]
    public CoinPopup coinPopupPrefab;
    public Transform popupSpawnPoint;

    [Header("Key UI & Popup")]
    public GameObject keyHUDIcon;
    public CoinPopup keyPopupPrefab;

    [Header("Interact Prompt UI (PC)")]
    public GameObject interactPromptUI;

    [Header("Mobile Interact Buttons")]
    public GameObject mobileOpenButton;
    public GameObject mobileUseButton;

    [HideInInspector]
    public bool playerHasKey = false;

    private int popupStackIndex = 0;
    private float lastPopupTime = -10f;

    private HashSet<Object> activeChests = new HashSet<Object>();
    private HashSet<Object> activeFinalCheckpoints = new HashSet<Object>();
    private bool lastMobileState = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (SaveManager.Instance != null)
        {
            coinsCollected = SaveManager.Instance.LoadCoins();
            playerHasKey = SaveManager.Instance.LoadPlayerHasKey();
        }

        UpdateCoinUI();
        UpdateKeyUI();
        lastMobileState = MobileControls.IsMobileMode;
        RefreshInteractUI();
    }

    void Update()
    {
        if (MobileControls.IsMobileMode != lastMobileState)
        {
            lastMobileState = MobileControls.IsMobileMode;
            RefreshInteractUI();
        }
    }

    public void AddCoins(int amount)
    {
        coinsCollected = Mathf.Max(0, coinsCollected + amount);
        UpdateCoinUI();

        if (amount != 0)
        {
            CoinPopup popup = SpawnPopup(coinPopupPrefab);
            if (popup != null) popup.Setup(amount);
        }

        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveCoins(coinsCollected);
    }

    private CoinPopup SpawnPopup(CoinPopup prefab)
    {
        if (prefab == null || popupSpawnPoint == null) return null;

        if (Time.time - lastPopupTime > 0.5f)
            popupStackIndex = 0;

        CoinPopup popup = Instantiate(prefab, popupSpawnPoint);
        RectTransform rt = popup.GetComponent<RectTransform>();
        if (rt != null)
            rt.anchoredPosition = new Vector2(0f, -popupStackIndex * 45f);

        lastPopupTime = Time.time;
        popupStackIndex = (popupStackIndex + 1) % 4;
        return popup;
    }

    public bool HasEnoughCoins()
    {
        return coinsCollected >= coinsRequiredForChest;
    }

    public void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = coinsCollected.ToString();
    }

    public void UpdateKeyUI()
    {
        if (keyHUDIcon != null)
            keyHUDIcon.SetActive(playerHasKey);
    }

    public void SetPlayerHasKey(bool value)
    {
        playerHasKey = value;
        UpdateKeyUI();

        if (value)
            SpawnPopup(keyPopupPrefab);

        if (SaveManager.Instance != null)
            SaveManager.Instance.SavePlayerHasKey(value);
    }

    public void SetInteractPrompt(Object source, bool show, bool isFinalCheckpoint = false)
    {
        if (source == null) return;

        HashSet<Object> targetSet = isFinalCheckpoint ? activeFinalCheckpoints : activeChests;

        if (show)
            targetSet.Add(source);
        else
            targetSet.Remove(source);

        RefreshInteractUI();
    }

    public void ClearInteractPrompts()
    {
        activeChests.Clear();
        activeFinalCheckpoints.Clear();
        RefreshInteractUI();
    }

    public void RefreshInteractUI()
    {
        bool hasChest = activeChests.Count > 0;
        bool hasCheckpoint = activeFinalCheckpoints.Count > 0;
        bool mobile = MobileControls.IsMobileMode;

        if (interactPromptUI != null)
            interactPromptUI.SetActive(!mobile && (hasChest || hasCheckpoint));

        if (mobileOpenButton != null)
            mobileOpenButton.SetActive(mobile && hasChest);

        if (mobileUseButton != null)
            mobileUseButton.SetActive(mobile && hasCheckpoint);
    }

    public void OnMobileOpenPressed()
    {
        foreach (Object obj in new List<Object>(activeChests))
        {
            if (obj is RewardChest rc)
            {
                rc.Interact();
                break;
            }
            if (obj is FinalChest fc)
            {
                fc.Interact();
                break;
            }
        }
    }

    public void OnMobileUsePressed()
    {
        foreach (Object obj in new List<Object>(activeFinalCheckpoints))
        {
            if (obj is FinalCheckpoint fcp)
            {
                fcp.Interact();
                break;
            }
        }
    }
}