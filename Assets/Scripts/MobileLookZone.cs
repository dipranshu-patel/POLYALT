using UnityEngine;
using UnityEngine.EventSystems;

public class MobileLookZone : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public float sensitivity = 25f;

    private int activePointerId = -1;
    private Vector2 lastPos;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (Time.timeScale == 0f || activePointerId != -1) return;

        activePointerId = eventData.pointerId;
        lastPos = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (Time.timeScale == 0f || eventData.pointerId != activePointerId) return;

        Vector2 delta = eventData.position - lastPos;
        lastPos = eventData.position;

        // Ignore huge single-frame touch teleport spikes from mobile browsers
        if (delta.magnitude > Screen.height * 0.25f) return;

        float scale = sensitivity / Mathf.Max(1f, Screen.height);
        if (MobileControls.Instance != null)
            MobileControls.Instance.AddCameraDelta(delta * scale);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointerId)
            activePointerId = -1;
    }

    void OnDisable() => activePointerId = -1;
}