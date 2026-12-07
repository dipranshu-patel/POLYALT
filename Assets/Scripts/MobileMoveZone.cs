using UnityEngine;
using UnityEngine.EventSystems;

public class MobileMoveZone : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public float moveDragRadiusPercent = 0.08f;
    public float deadZone = 0.18f;

    private int activePointerId = -1;
    private Vector2 startPos;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (Time.timeScale == 0f || activePointerId != -1) return;

        activePointerId = eventData.pointerId;
        startPos = eventData.position;

        if (MobileControls.Instance != null)
            MobileControls.Instance.SetMoveInput(Vector2.zero);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (Time.timeScale == 0f || eventData.pointerId != activePointerId) return;

        float moveRadius = Mathf.Max(50f, Screen.height * moveDragRadiusPercent);
        Vector2 delta = eventData.position - startPos;

        if (delta.magnitude > moveRadius)
        {
            startPos = eventData.position - delta.normalized * moveRadius;
            delta = eventData.position - startPos;
        }

        Vector2 normalized = Vector2.ClampMagnitude(delta / moveRadius, 1f);
        Vector2 output = normalized.magnitude < deadZone ? Vector2.zero : normalized;

        if (MobileControls.Instance != null)
            MobileControls.Instance.SetMoveInput(output);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointerId)
            ResetZone();
    }

    void OnDisable() => ResetZone();

    private void ResetZone()
    {
        activePointerId = -1;
        if (MobileControls.Instance != null)
            MobileControls.Instance.SetMoveInput(Vector2.zero);
    }
}