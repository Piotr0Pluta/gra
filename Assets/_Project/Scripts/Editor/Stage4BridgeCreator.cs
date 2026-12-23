#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Game.Core;

namespace Game.Editor
{
    public static class Stage4BridgeCreator
    {
        private const string StagesPath = "Assets/_Project/Modules/PowerUpSkills/Data/Stages";

        [MenuItem("Game/Create Stage 04 Bridge &F2", priority = 2)]
        public static void CreateStage4()
        {
            StageCatalog catalog = AssetDatabase.LoadAssetAtPath<StageCatalog>(StagesPath + "/StageCatalog.asset");
            if (catalog == null)
            {
                Debug.LogError("Stage4BridgeCreator: StageCatalog.asset not found at " + StagesPath);
                return;
            }

            // Load existing stage to reuse configs
            StageDefinition stage3 = AssetDatabase.LoadAssetAtPath<StageDefinition>(StagesPath + "/Stage_03_Pass.asset");
            if (stage3 == null)
            {
                Debug.LogError("Stage4BridgeCreator: Stage_03_Pass.asset not found.");
                return;
            }

            StageDefinition stage4 = ScriptableObject.CreateInstance<StageDefinition>();
            stage4.name = "Stage_04_Bridge";
            AssetDatabase.CreateAsset(stage4, StagesPath + "/Stage_04_Bridge.asset");

            // Populate all fields
            SerializedObject so = new SerializedObject(stage4);
            so.FindProperty("stageId").stringValue = "Stage_04_Bridge";
            so.FindProperty("displayName").stringValue = "Skok przez Most";
            so.FindProperty("terrain").objectReferenceValue = stage3.Terrain;
            so.FindProperty("stones").objectReferenceValue = stage3.Stones;
            so.FindProperty("speedMultiplier").floatValue = 1.45f;
            so.FindProperty("mapPosition").vector2Value = new Vector2(700, 0);
            so.FindProperty("difficulty").enumValueFlag = (int)StageDifficulty.Hard;
            so.FindProperty("startSpeed").floatValue = 18f;
            so.FindProperty("obstacleDensity").floatValue = 1.6f;
            so.FindProperty("districtName").stringValue = "Most";
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(stage4);

            // Add to catalog
            SerializedObject catalogSo = new SerializedObject(catalog);
            SerializedProperty stagesProp = catalogSo.FindProperty("stages");
            int oldCount = stagesProp.arraySize;
            stagesProp.arraySize = oldCount + 1;
            stagesProp.GetArrayElementAtIndex(oldCount).objectReferenceValue = stage4;
            catalogSo.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            EditorUtility.FocusProjectWindow();
            Debug.Log("Stage4BridgeCreator: Created Stage_04_Bridge and added to StageCatalog.");
        }
    }
}
#endif