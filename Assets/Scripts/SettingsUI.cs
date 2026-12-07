using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("Controls")]
    public Slider fovSlider;
    public TextMeshProUGUI fovValueText;

    public Slider bgmSlider;
    public TextMeshProUGUI bgmValueText;

    public Slider sfxSlider;
    public TextMeshProUGUI sfxValueText;

    public Toggle sfxMuteToggle;

    public Slider sensitivitySlider;
    public TextMeshProUGUI sensitivityValueText;

    [Header("Navigation")]
    public PauseManager pauseManager;
    public GameObject returnPanel; // Used in MainMenu later

    private CameraFollow camFollow;

    private float savedFOV;
    private float savedBGM;
    private float savedSFX;
    private bool savedSFXMuted;
    private float savedSensitivity;

    private bool appliedChanges = false;
    private bool initialized = false;

    void Awake()
    {
        if (fovSlider != null) fovSlider.onValueChanged.AddListener(OnFOVChanged);
        if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(OnBGMChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        if (sfxMuteToggle != null) sfxMuteToggle.onValueChanged.AddListener(OnSFXMutedChanged);
        if (sensitivitySlider != null) sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
    }

    void OnEnable()
    {
        if (camFollow == null)
            camFollow = FindAnyObjectByType<CameraFollow>();

        appliedChanges = false;

        float defaultFOV = camFollow != null ? camFollow.fieldOfView : 60f;
        float defaultSens = camFollow != null ? camFollow.rotateSpeed : 5f;
        float defaultBGM = AudioManager.Instance != null ? AudioManager.Instance.volume : 0.1f;

        savedFOV = PlayerPrefs.GetFloat("Setting_FOV", defaultFOV);
        savedBGM = PlayerPrefs.GetFloat("Setting_BGM", defaultBGM);
        savedSFX = PlayerPrefs.GetFloat("Setting_SFX", 1f);
        savedSFXMuted = PlayerPrefs.GetInt("Setting_SFXMuted", 0) == 1;
        savedSensitivity = PlayerPrefs.GetFloat("Setting_Sensitivity", defaultSens);

        if (fovSlider != null) fovSlider.SetValueWithoutNotify(savedFOV);
        if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(savedBGM);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(savedSFX);
        if (sfxMuteToggle != null) sfxMuteToggle.SetIsOnWithoutNotify(savedSFXMuted);
        if (sensitivitySlider != null) sensitivitySlider.SetValueWithoutNotify(savedSensitivity);

        ApplyValuesToGame(savedFOV, savedBGM, savedSFX, savedSFXMuted, savedSensitivity);
        UpdateAllLabels(savedFOV, savedBGM, savedSFX, savedSensitivity);
        initialized = true;
    }

    void OnDisable()
    {
        if (initialized && !appliedChanges)
            ApplyValuesToGame(savedFOV, savedBGM, savedSFX, savedSFXMuted, savedSensitivity);
    }

    private void OnFOVChanged(float val)
    {
        if (camFollow != null) camFollow.fieldOfView = val;
        if (fovValueText != null) fovValueText.text = Mathf.RoundToInt(val).ToString();
    }

    private void OnBGMChanged(float val)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetBGMVolume(val);
        if (bgmValueText != null) bgmValueText.text = Mathf.RoundToInt(val * 100f) + "%";
    }

    private void OnSFXChanged(float val)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSFXVolume(val);
        if (sfxValueText != null) sfxValueText.text = Mathf.RoundToInt(val * 100f) + "%";
    }

    private void OnSFXMutedChanged(bool muted)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSFXMuted(muted);
        if (sfxSlider != null) sfxSlider.interactable = !muted;
    }

    private void OnSensitivityChanged(float val)
    {
        if (camFollow != null) camFollow.rotateSpeed = val;
        if (sensitivityValueText != null) sensitivityValueText.text = val.ToString("0.0");
    }

    private void ApplyValuesToGame(float fov, float bgm, float sfx, bool muted, float sens)
    {
        if (camFollow != null)
        {
            camFollow.fieldOfView = fov;
            camFollow.rotateSpeed = sens;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetBGMVolume(bgm);
            AudioManager.Instance.SetSFXVolume(sfx);
            AudioManager.Instance.SetSFXMuted(muted);
        }

        if (sfxSlider != null)
            sfxSlider.interactable = !muted;
    }

    private void UpdateAllLabels(float fov, float bgm, float sfx, float sens)
    {
        if (fovValueText != null) fovValueText.text = Mathf.RoundToInt(fov).ToString();
        if (bgmValueText != null) bgmValueText.text = Mathf.RoundToInt(bgm * 100f) + "%";
        if (sfxValueText != null) sfxValueText.text = Mathf.RoundToInt(sfx * 100f) + "%";
        if (sensitivityValueText != null) sensitivityValueText.text = sens.ToString("0.0");
    }

    public void ApplySettings()
    {
        float fov = fovSlider != null ? fovSlider.value : savedFOV;
        float bgm = bgmSlider != null ? bgmSlider.value : savedBGM;
        float sfx = sfxSlider != null ? sfxSlider.value : savedSFX;
        bool muted = sfxMuteToggle != null ? sfxMuteToggle.isOn : savedSFXMuted;
        float sens = sensitivitySlider != null ? sensitivitySlider.value : savedSensitivity;

        PlayerPrefs.SetFloat("Setting_FOV", fov);
        PlayerPrefs.SetFloat("Setting_BGM", bgm);
        PlayerPrefs.SetFloat("Setting_SFX", sfx);
        PlayerPrefs.SetInt("Setting_SFXMuted", muted ? 1 : 0);
        PlayerPrefs.SetFloat("Setting_Sensitivity", sens);
        PlayerPrefs.Save();

        appliedChanges = true;
        ClosePanel();
    }

    public void CancelSettings()
    {
        appliedChanges = false;
        ClosePanel();
    }

    private void ClosePanel()
    {
        if (pauseManager != null)
        {
            pauseManager.CloseSettings();
        }
        else
        {
            gameObject.SetActive(false);
            if (returnPanel != null) returnPanel.SetActive(true);
        }
    }
}