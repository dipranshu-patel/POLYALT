using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("FOV")]
    public float fieldOfView = 60f;

    [Header("Target")]
    public Transform target;

    [Header("Settings")]
    public Vector3 offset = new Vector3(0, 2, -5);
    public float lookHeightOffset = 2.5f;
    public float smoothTime = 0.05f;
    public float rotateSpeed = 5f;

    [Header("Pitch Limits")]
    public float minPitch = -30f;
    public float maxPitch = 60f;

    public float yaw = 0f;
    private float pitch = 15f;
    private Camera cam;
    private Vector3 smoothedTargetPos;
    private Vector3 targetVelocity = Vector3.zero;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (target != null)
            smoothedTargetPos = target.position;
    }

    void LateUpdate()
    {
        if (target == null) return;

        bool pcMouseLook = !MobileControls.IsMobileMode && Input.touchCount == 0 && Input.GetMouseButton(1);

        if (pcMouseLook)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            yaw += Input.GetAxis("Mouse X") * rotateSpeed;
            pitch -= Input.GetAxis("Mouse Y") * rotateSpeed;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (MobileControls.Instance != null)
        {
            Vector2 mobileDelta = MobileControls.Instance.ConsumeCameraDelta();
            if (mobileDelta != Vector2.zero)
            {
                yaw += mobileDelta.x * rotateSpeed;
                pitch -= mobileDelta.y * rotateSpeed;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }
        }

        if (smoothTime <= 0f || Vector3.Distance(smoothedTargetPos, target.position) > 8f)
        {
            smoothedTargetPos = target.position;
            targetVelocity = Vector3.zero;
        }
        else
        {
            smoothedTargetPos = Vector3.SmoothDamp(smoothedTargetPos, target.position, ref targetVelocity, smoothTime);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        transform.position = smoothedTargetPos + rotation * offset;
        transform.LookAt(smoothedTargetPos + Vector3.up * lookHeightOffset);

        if (cam != null)
            cam.fieldOfView = fieldOfView;
    }
}