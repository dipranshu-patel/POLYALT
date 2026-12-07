using System.Collections;
using UnityEngine;

public class TrollPlatform : MonoBehaviour
{
    public enum TrollType { ShiftAway, FallDown }

    [Header("Type")]
    public TrollType trollType = TrollType.ShiftAway;

    [Header("Shift Settings")]
    public Vector3 shiftOffset = new Vector3(10f, 0, 0); // Direction to shift
    public float shiftSpeed = 60f;

    [Header("Fall Settings")]
    public float delayBeforeFall = 0.3f; // Brief pause before falling
    public float fallSpeed = 60f;

    [Header("Auto-Reset Settings")]
    public float resetDelay = 5f;

    private bool triggered = false;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    // Called by playercontroller's OnControllerColliderHit
    public void TriggerTrap()
    {
        if (triggered) return;
        triggered = true;

        if (trollType == TrollType.ShiftAway)
            StartCoroutine(ShiftRoutine());
        else
            StartCoroutine(FallRoutine());
    }

    IEnumerator ShiftRoutine()
    {
        Vector3 targetPos = transform.position + shiftOffset;
        while (Vector3.Distance(transform.position, targetPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, shiftSpeed * Time.deltaTime);
            yield return null;
        }

        // Wait, then snap back to starting position
        yield return new WaitForSeconds(resetDelay);
        transform.position = startPos;
        triggered = false;
    }

    IEnumerator FallRoutine()
    {
        yield return new WaitForSeconds(delayBeforeFall);

        // Fall for 1.5s
        float timer = 0f;
        while (timer < 1.5f)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
            timer += Time.deltaTime;
            yield return null;
        }

        // Wait, then snap back to starting position
        yield return new WaitForSeconds(resetDelay);
        transform.position = startPos;
        triggered = false;
    }
}
