using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public class NetcodeDefineSymbol
{
    private const string NETCODE_SYMBOL = "UNITY_NETCODE_GAMEOBJECTS";

    static NetcodeDefineSymbol()
    {
        CheckNetcodePackage();
    }

    private static void CheckNetcodePackage()
    {
        bool hasNetcode = System.Type.GetType("Unity.Netcode.NetworkManager, Unity.Netcode.Runtime") != null;
        
        BuildTargetGroup buildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
        string defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
        
        bool hasSymbol = defines.Contains(NETCODE_SYMBOL);

        if (hasNetcode && !hasSymbol)
        {
            defines += ";" + NETCODE_SYMBOL;
            PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, defines);
            Debug.Log("[Netcode] Unity Netcode for GameObjects detected! Multiplayer enabled.");
        }
        else if (!hasNetcode && hasSymbol)
        {
            defines = defines.Replace(";" + NETCODE_SYMBOL, "");
            defines = defines.Replace(NETCODE_SYMBOL, "");
            PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, defines);
            Debug.LogWarning("[Netcode] Unity Netcode for GameObjects not found. Multiplayer disabled.");
        }
    }
}
