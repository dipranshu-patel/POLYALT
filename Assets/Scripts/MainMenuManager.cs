using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    [Header("Buttons")]
    public GameObject continueButton;
    public GameObject exitButton;

    [Header("Scene Name")]
    public string gameSceneName = "MainGame";

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);

        // Show Continue ONLY if player has activated at least one checkpoint
        bool hasSave = SaveManager.Instance != null
            ? SaveManager.Instance.HasCheckpointSave()
            : PlayerPrefs.HasKey("CP_X");

        if (continueButton != null)
            continueButton.SetActive(hasSave);

        if (exitButton != null)
        {
            bool isWeb = Application.platform == RuntimePlatform.WebGLPlayer;
            exitButton.SetActive(!isWeb);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (creditsPanel != null && creditsPanel.activeSelf)
                CloseCredits();
            else if (settingsPanel != null && settingsPanel.activeSelf)
                CloseSettings();
        }
    }

    public void ContinueGame()
    {
        PauseManager.showIntroOnLoad = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void NewGame()
    {
        if (SaveManager.Instance != null)
            SaveManager.Instance.DeleteSave();

        PauseManager.showIntroOnLoad = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void OpenCredits()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit");
        Application.Quit();
    }
}