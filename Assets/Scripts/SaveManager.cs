using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Checkpoint position
    public void SaveCheckpoint(Vector3 pos)
    {
        PlayerPrefs.SetFloat("CP_X", pos.x);
        PlayerPrefs.SetFloat("CP_Y", pos.y);
        PlayerPrefs.SetFloat("CP_Z", pos.z);
        PlayerPrefs.Save();
    }

    public Vector3 LoadCheckpointPosition(Vector3 defaultPos)
    {
        if (!PlayerPrefs.HasKey("CP_X")) return defaultPos;
        return new Vector3(
            PlayerPrefs.GetFloat("CP_X"),
            PlayerPrefs.GetFloat("CP_Y"),
            PlayerPrefs.GetFloat("CP_Z")
        );
    }

    // Coins
    public void SaveCoins(int amount)
    {
        PlayerPrefs.SetInt("Coins", amount);
        PlayerPrefs.Save();
    }

    public int LoadCoins() => PlayerPrefs.GetInt("Coins", 0);

    // Player has key or not
    public void SavePlayerHasKey(bool hasKey)
    {
        PlayerPrefs.SetInt("PlayerHasKey", hasKey ? 1 : 0);
        PlayerPrefs.Save();
    }

    public bool LoadPlayerHasKey() => PlayerPrefs.GetInt("PlayerHasKey", 0) == 1;

    // Generic object state (checkpoints, chests, button, traitor)
    public void SaveObjectState(string id, bool activated)
    {
        if (string.IsNullOrEmpty(id)) return;
        PlayerPrefs.SetInt(id, activated ? 1 : 0);
        PlayerPrefs.Save();
    }

    public bool LoadObjectState(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;
        return PlayerPrefs.GetInt(id, 0) == 1;
    }

    public bool HasCheckpointSave() => PlayerPrefs.HasKey("CP_X");
    
    // Delete all save data
    public void DeleteSave()
    {
        bool hasFOV = PlayerPrefs.HasKey("Setting_FOV");
        float fov = PlayerPrefs.GetFloat("Setting_FOV", 60f);
        bool hasBGM = PlayerPrefs.HasKey("Setting_BGM");
        float bgm = PlayerPrefs.GetFloat("Setting_BGM", 0.1f);
        bool hasSFX = PlayerPrefs.HasKey("Setting_SFX");
        float sfx = PlayerPrefs.GetFloat("Setting_SFX", 1f);
        bool hasMuted = PlayerPrefs.HasKey("Setting_SFXMuted");
        int muted = PlayerPrefs.GetInt("Setting_SFXMuted", 0);
        bool hasSens = PlayerPrefs.HasKey("Setting_Sensitivity");
        float sens = PlayerPrefs.GetFloat("Setting_Sensitivity", 5f);

        PlayerPrefs.DeleteAll();

        if (hasFOV) PlayerPrefs.SetFloat("Setting_FOV", fov);
        if (hasBGM) PlayerPrefs.SetFloat("Setting_BGM", bgm);
        if (hasSFX) PlayerPrefs.SetFloat("Setting_SFX", sfx);
        if (hasMuted) PlayerPrefs.SetInt("Setting_SFXMuted", muted);
        if (hasSens) PlayerPrefs.SetFloat("Setting_Sensitivity", sens);

        PlayerPrefs.Save();
        Debug.Log("Save data deleted.");
    }
}
