using UnityEngine;

public class InteractPromptUI : MonoBehaviour
{
    [Header("Animation")]
    public float popSpeed = 12f;
    public float pulseSpeed = 4f;
    public float pulseAmount = 0.05f;

    private float currentScale = 0.7f;

    void OnEnable()
    {
        currentScale = 0.7f;
        transform.localScale = Vector3.one * currentScale;
    }

    void Update()
    {
        currentScale = Mathf.Lerp(currentScale, 1f, popSpeed * Time.deltaTime);
        float pulse = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
        transform.localScale = Vector3.one * (currentScale * pulse);
    }
}
