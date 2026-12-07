using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DefaultExecutionOrder(-60)]
public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance;

    [Header("Mobile UI")]
    [Tooltip("Parent panel containing MobileMoveZone, MobileLookZone, MobilePauseButton, and JumpButton")]
    public GameObject mobileControlsRoot;
    public GameObject mobilePauseButton;
    public GameObject mobileJumpButton;

    [Header("Testing on PC")]
    public bool testMobileInEditor = false;

    public Vector2 MoveInput { get; private set; }
    public Vector2 CameraDelta { get; private set; }
    public bool JumpTriggered { get; private set; }

    private static bool hasDetectedTouch = false;
    public static bool IsMobileMode
    {
        get
        {
            if (Application.isMobilePlatform || hasDetectedTouch) return true;
            if (Instance != null && Instance.testMobileInEditor) return true;
            return false;
        }
    }

    private bool queuedJumpButton = false;
    private bool lastMobileShown = false;

    void Awake()
    {
        Instance = this;
        hasDetectedTouch = false;
    }

    void Start()
    {
        UpdateMobileVisibility(true);
    }

    void Update()
    {
        JumpTriggered = queuedJumpButton;
        queuedJumpButton = false;

        if (AnyTouchActive())
            hasDetectedTouch = true;

        UpdateMobileVisibility(false);

        if (Time.timeScale == 0f)
        {
            MoveInput = Vector2.zero;
            CameraDelta = Vector2.zero;
            JumpTriggered = false;
            queuedJumpButton = false;
        }
    }

    private bool AnyTouchActive()
    {
        if (Input.touchCount > 0) return true;
#if ENABLE_INPUT_SYSTEM
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            return true;
#endif
        return false;
    }

    public void SetMoveInput(Vector2 input)
    {
        MoveInput = Time.timeScale == 0f ? Vector2.zero : input;
    }

    public void AddCameraDelta(Vector2 delta)
    {
        if (Time.timeScale > 0f)
            CameraDelta += delta;
    }

    public Vector2 ConsumeCameraDelta()
    {
        Vector2 d = CameraDelta;
        CameraDelta = Vector2.zero;
        return d;
    }

    public void OnMobileJumpPressed()
    {
        if (Time.timeScale > 0f)
            queuedJumpButton = true;
    }

    private void UpdateMobileVisibility(bool force)
    {
        bool show = IsMobileMode;
        if (force || show != lastMobileShown)
        {
            lastMobileShown = show;
            if (mobileControlsRoot != null) mobileControlsRoot.SetActive(show);
            if (mobilePauseButton != null) mobilePauseButton.SetActive(show);
            if (mobileJumpButton != null) mobileJumpButton.SetActive(show);
        }
    }
}