using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class CoinPopup : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI amountText;
    public Image coinIcon;

    [Header("Colors")]
    public Color gainColor = new Color(1f, 1f, 1f); // White
    public Color lossColor = new Color(1f, 0.25f, 0.25f); // Red

    [Header("Animation")]
    public float floatSpeed = 50f;
    public float lifetime = 1.2f;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private float elapsed = 0f;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        rectTransform = GetComponent<RectTransform>();
    }

    public void Setup(int amount)
    {
        if (amountText == null) return;

        if (amount > 0)
        {
            amountText.text = $"+{amount}";
            amountText.color = gainColor;
        }
        else
        {
            amountText.text = $"{amount}";
            amountText.color = lossColor;
        }
    }

    void Update()
    {
        elapsed += Time.deltaTime;

        // Float upward
        if (rectTransform != null)
            rectTransform.anchoredPosition += Vector2.up * floatSpeed * Time.deltaTime;

        // Fade out smoothly
        if (canvasGroup != null)
        {
            float fadeStart = lifetime * 0.4f;
            if (elapsed > fadeStart)
            {
                float t = (elapsed - fadeStart) / (lifetime - fadeStart);
                canvasGroup.alpha = Mathf.Clamp01(1f - t);
            }
        }

        if (elapsed >= lifetime)
            Destroy(gameObject);
    }
}
