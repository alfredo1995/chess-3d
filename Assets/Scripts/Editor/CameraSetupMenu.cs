using UnityEngine;
using UnityEditor;

public class CameraSetupMenu
{
    [MenuItem("Chess/Setup Camera System")]
    public static void SetupCameraSystem()
    {
        Camera mainCamera = Camera.main;
        
        if (mainCamera == null)
        {
            Debug.LogError("Main Camera não encontrada!");
            return;
        }

        CameraController controller = mainCamera.GetComponent<CameraController>();
        if (controller == null)
        {
            controller = mainCamera.gameObject.AddComponent<CameraController>();
            Debug.Log("✅ CameraController adicionado!");
        }

        GameObject targetObj = GameObject.Find("BoardCenter");
        if (targetObj == null)
        {
            targetObj = new GameObject("BoardCenter");
            targetObj.transform.position = new Vector3(3.5f, 0f, 3.5f);
            Debug.Log("✅ BoardCenter criado!");
        }
        controller.target = targetObj.transform;

        GameObject presetsObj = GameObject.Find("CameraPresets");
        if (presetsObj == null)
        {
            presetsObj = new GameObject("CameraPresets");
            presetsObj.AddComponent<CameraPresets>();
            Debug.Log("✅ CameraPresets criado!");
        }

        EditorUtility.SetDirty(mainCamera.gameObject);
        EditorUtility.SetDirty(targetObj);
        EditorUtility.SetDirty(presetsObj);

        Debug.Log("========================================");
        Debug.Log("✅ CÂMERA CONFIGURADA COM SUCESSO!");
        Debug.Log("========================================");
        Debug.Log("CONTROLES:");
        Debug.Log("- Botão Direito do Mouse: Rotacionar");
        Debug.Log("- Scroll: Zoom");
        Debug.Log("- Q/E: Rotação horizontal");
        Debug.Log("- Z/X: Zoom in/out");
        Debug.Log("- C: Resetar câmera");
        Debug.Log("- F: Inverter tabuleiro");
        Debug.Log("");
        Debug.Log("PRESETS:");
        Debug.Log("- 1: Vista Brancas");
        Debug.Log("- 2: Vista Pretas");
        Debug.Log("- 3: Vista Lateral Esquerda");
        Debug.Log("- 4: Vista Lateral Direita");
        Debug.Log("- 5: Vista Superior");
        Debug.Log("========================================");
    }
}
