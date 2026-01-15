using UnityEngine;

public class CameraPresets : MonoBehaviour
{
    public static CameraPresets Instance { get; private set; }

    [Header("Presets Hotkeys")]
    public KeyCode viewWhiteKey = KeyCode.Alpha1;
    public KeyCode viewBlackKey = KeyCode.Alpha2;
    public KeyCode viewLeftKey = KeyCode.Alpha3;
    public KeyCode viewRightKey = KeyCode.Alpha4;
    public KeyCode viewTopKey = KeyCode.Alpha5;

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

    private void Update()
    {
        if (CameraController.Instance == null) return;

        if (Input.GetKeyDown(viewWhiteKey))
        {
            CameraController.Instance.RotateToAngle(0f, 35f, 12f, 0.8f);
            Debug.Log("Vista Brancas");
        }

        if (Input.GetKeyDown(viewBlackKey))
        {
            CameraController.Instance.RotateToAngle(180f, 35f, 12f, 0.8f);
            Debug.Log("Vista Pretas");
        }

        if (Input.GetKeyDown(viewLeftKey))
        {
            CameraController.Instance.RotateToAngle(315f, 30f, 12f, 0.8f);
            Debug.Log("Vista Lateral Esquerda");
        }

        if (Input.GetKeyDown(viewRightKey))
        {
            CameraController.Instance.RotateToAngle(135f, 30f, 12f, 0.8f);
            Debug.Log("Vista Lateral Direita");
        }

        if (Input.GetKeyDown(viewTopKey))
        {
            CameraController.Instance.RotateToAngle(0f, 89f, 15f, 0.8f);
            Debug.Log("Vista Superior");
        }
    }
}
