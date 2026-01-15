using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }

    [Header("Target")]
    public Transform target;
    public Vector3 boardCenter = new Vector3(3.5f, 0f, 3.5f);

    [Header("Orbit Settings")]
    [Range(2f, 20f)]
    public float distance = 10f;
    [Range(-89f, 89f)]
    public float pitch = 45f;
    public float yaw = 45f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 100f;
    public float mouseRotationSpeed = 1.5f;

    [Header("Zoom Settings")]
    public float minDistance = 5f;
    public float maxDistance = 20f;
    public float zoomSpeed = 2f;

    [Header("Smooth Movement")]
    public bool smoothMovement = true;
    public float smoothSpeed = 5f;

    [Header("Input")]
    public KeyCode rotateLeftKey = KeyCode.Q;
    public KeyCode rotateRightKey = KeyCode.E;
    public KeyCode zoomInKey = KeyCode.Z;
    public KeyCode zoomOutKey = KeyCode.X;
    public KeyCode resetKey = KeyCode.C;
    public KeyCode flipBoardKey = KeyCode.F;

    private Vector3 currentVelocity;
    private float currentDistance;
    private float currentPitch;
    private float currentYaw;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (target == null)
        {
            GameObject boardCenterObj = new GameObject("BoardCenter");
            boardCenterObj.transform.position = boardCenter;
            target = boardCenterObj.transform;
        }

        currentDistance = distance;
        currentPitch = pitch;
        currentYaw = yaw;

        UpdateCameraPosition();
    }

    private void LateUpdate()
    {
        HandleInput();
        UpdateCameraPosition();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            yaw += mouseX * mouseRotationSpeed * rotationSpeed * Time.deltaTime;
            pitch -= mouseY * mouseRotationSpeed * rotationSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, -89f, 89f);
        }

        if (Input.GetKey(rotateLeftKey))
        {
            yaw -= rotationSpeed * Time.deltaTime;
        }
        if (Input.GetKey(rotateRightKey))
        {
            yaw += rotationSpeed * Time.deltaTime;
        }

        if (Input.GetKey(zoomInKey))
        {
            distance -= zoomSpeed * Time.deltaTime;
        }
        if (Input.GetKey(zoomOutKey))
        {
            distance += zoomSpeed * Time.deltaTime;
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;

        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        if (Input.GetKeyDown(resetKey))
        {
            ResetCamera();
        }

        if (Input.GetKeyDown(flipBoardKey))
        {
            FlipBoard();
        }
    }

    private void UpdateCameraPosition()
    {
        if (target == null) return;

        if (smoothMovement)
        {
            currentDistance = Mathf.Lerp(currentDistance, distance, smoothSpeed * Time.deltaTime);
            currentPitch = Mathf.Lerp(currentPitch, pitch, smoothSpeed * Time.deltaTime);
            currentYaw = Mathf.Lerp(currentYaw, yaw, smoothSpeed * Time.deltaTime);
        }
        else
        {
            currentDistance = distance;
            currentPitch = pitch;
            currentYaw = yaw;
        }

        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, 0f, -currentDistance);

        transform.position = target.position + offset;
        transform.LookAt(target.position);
    }

    public void RotateToAngle(float targetYaw, float targetPitch, float targetDistance, float duration = 1f)
    {
        StopAllCoroutines();
        StartCoroutine(SmoothRotateCoroutine(targetYaw, targetPitch, targetDistance, duration));
    }

    private System.Collections.IEnumerator SmoothRotateCoroutine(float targetYaw, float targetPitch, float targetDistance, float duration)
    {
        float startYaw = yaw;
        float startPitch = pitch;
        float startDistance = distance;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);

            yaw = Mathf.Lerp(startYaw, targetYaw, t);
            pitch = Mathf.Lerp(startPitch, targetPitch, t);
            distance = Mathf.Lerp(startDistance, targetDistance, t);

            yield return null;
        }

        yaw = targetYaw;
        pitch = targetPitch;
        distance = targetDistance;
    }

    public void ResetCamera()
    {
        RotateToAngle(45f, 45f, 10f, 0.5f);
    }

    public void FlipBoard()
    {
        float newYaw = (yaw + 180f) % 360f;
        RotateToAngle(newYaw, pitch, distance, 0.8f);
    }

    public void ViewWhiteSide()
    {
        RotateToAngle(45f, 45f, 10f, 0.8f);
    }

    public void ViewBlackSide()
    {
        RotateToAngle(225f, 45f, 10f, 0.8f);
    }

    public void ViewTopDown()
    {
        RotateToAngle(0f, 89f, 15f, 0.8f);
    }
}
