using UnityEngine;
using UnityEditor;
using Game.Data;

public static class DebugBonusConfig
{
    public static void Execute()
    {
        string path = "Assets/_Project/Modules/PowerUpSkills/Data/BonusConfig.asset";
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var asset = AssetDatabase.LoadAssetAtPath<BonusConfig>(path);
        if (asset != null)
        {
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
        }
    }
}
