using UnityEngine;
using UnityEngine.UI;

public class CameraUI : MonoBehaviour
{
    public static CameraUI Instance { get; private set; }

    [Header("UI Buttons")]
    public Button viewWhiteButton;
    public Button viewBlackButton;
    public Button flipBoardButton;
    public Button viewTopButton;
    public Button resetButton;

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
        SetupButtons();
    }

    private void SetupButtons()
    {
        if (viewWhiteButton != null)
        {
            viewWhiteButton.onClick.AddListener(() => {
                if (CameraController.Instance != null)
                {
                    CameraController.Instance.ViewWhiteSide();
                    Debug.Log("Vista Brancas");
                }
            });
        }

        if (viewBlackButton != null)
        {
            viewBlackButton.onClick.AddListener(() => {
                if (CameraController.Instance != null)
                {
                    CameraController.Instance.ViewBlackSide();
                    Debug.Log("Vista Pretas");
                }
            });
        }

        if (flipBoardButton != null)
        {
            flipBoardButton.onClick.AddListener(() => {
                if (CameraController.Instance != null)
                {
                    CameraController.Instance.FlipBoard();
                    Debug.Log("Tabuleiro Invertido");
                }
            });
        }

        if (viewTopButton != null)
        {
            viewTopButton.onClick.AddListener(() => {
                if (CameraController.Instance != null)
                {
                    CameraController.Instance.ViewTopDown();
                    Debug.Log("Vista Superior");
                }
            });
        }

        if (resetButton != null)
        {
            resetButton.onClick.AddListener(() => {
                if (CameraController.Instance != null)
                {
                    CameraController.Instance.ResetCamera();
                    Debug.Log("Câmera Resetada");
                }
            });
        }
    }
}
