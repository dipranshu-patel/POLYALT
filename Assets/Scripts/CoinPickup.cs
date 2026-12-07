using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [Header("Settings")]
    public bool isFakeCoin = false;
    public int coinDelta = 1;
    public float rotateSpeed = 90f;

    [Header("Effects")]
    public GameObject collectVFX;
    public AudioClip collectSFX;

    [Header("Save")]
    public string saveID = "";

    void Start()
    {
        // If this coin collected in a prev session, remove it
        if (SaveManager.Instance != null && SaveManager.Instance.LoadObjectState(saveID))
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveObjectState(saveID, true);

        if (collectVFX != null)
            Instantiate(collectVFX, transform.position, Quaternion.identity);
        if (collectSFX != null)
            AudioManager.PlaySFX(collectSFX, transform.position);

        // Update coin count
        if (isFakeCoin)
            GameManager.Instance.AddCoins(-Mathf.Abs(coinDelta));
        else
            GameManager.Instance.AddCoins(Mathf.Abs(coinDelta));

        Destroy(gameObject);
    }
}
