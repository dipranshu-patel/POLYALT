using TMPro;
using UnityEngine;

public class PlatformTextSwitcher : MonoBehaviour
{
    [TextArea]
    public string pcText = "Hold W to climb the ladder";

    [TextArea]
    public string mobileText = "Drag upward to climb the ladder";

    private TMP_Text tmpText;
    private bool lastMobileState;

    void Start()
    {
        tmpText = GetComponent<TMP_Text>();
        ApplyText(MobileControls.IsMobileMode);
    }

    void Update()
    {
        if (MobileControls.IsMobileMode != lastMobileState)
            ApplyText(MobileControls.IsMobileMode);
    }

    private void ApplyText(bool isMobile)
    {
        lastMobileState = isMobile;
        if (tmpText != null)
            tmpText.text = isMobile ? mobileText : pcText;
    }
}