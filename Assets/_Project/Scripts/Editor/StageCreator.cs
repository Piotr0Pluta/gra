#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Game.Core;
using Game.Scenery;
using Game.Obstacles;

namespace Game.Editor
{
    public static class StageCreator
    {
        private const string DataPath = "Assets/_Project/Modules/PowerUpSkills/Data";
        private const string StagesPath = DataPath + "/Stages";

        [MenuItem("Game/Create Stages &F1", priority = 1)]
        public static void CreateStages()
        {
            TerrainConfig terrain = AssetDatabase.LoadAssetAtPath<TerrainConfig>(DataPath + "/TerrainConfig.asset");
            StoneConfig stones = AssetDatabase.LoadAssetAtPath<StoneConfig>(DataPath + "/StoneConfig.asset");

            if (terrain == null)
            {
                Debug.LogError("StageCreator: TerrainConfig.asset not found at " + DataPath);
                return;
            }

            if (stones == null)
            {
                Debug.LogError("StageCreator: StoneConfig.asset not found at " + DataPath);
                return;
            }

            StageDefinition stage1 = CreateStage("Stage_01_Lowland", "Lowland", terrain, stones, 1.0f, new Vector2(0, 0));
            StageDefinition stage2 = CreateStage("Stage_02_Highland", "Highland", terrain, stones, 1.15f, new Vector2(250, 0));
            StageDefinition stage3 = CreateStage("Stage_03_Pass", "Pass", terrain, stones, 1.3f, new Vector2(500, 0));

            StageCatalog catalog = ScriptableObject.CreateInstance<StageCatalog>();
            AssetDatabase.CreateAsset(catalog, StagesPath + "/StageCatalog.asset");

            SerializedObject catalogSo = new SerializedObject(catalog);
            SerializedProperty stagesProp = catalogSo.FindProperty("stages");
            stagesProp.arraySize = 3;
            stagesProp.GetArrayElementAtIndex(0).objectReferenceValue = stage1;
            stagesProp.GetArrayElementAtIndex(1).objectReferenceValue = stage2;
            stagesProp.GetArrayElementAtIndex(2).objectReferenceValue = stage3;
            catalogSo.FindProperty("defaultStage").objectReferenceValue = stage1;
            catalogSo.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            EditorUtility.FocusProjectWindow();
            Debug.Log("StageCreator: Created StageCatalog and 3 stages.");
        }

        private static StageDefinition CreateStage(string id, string displayName, TerrainConfig terrain,
            StoneConfig stones, float speedMultiplier, Vector2 mapPosition)
        {
            StageDefinition stage = ScriptableObject.CreateInstance<StageDefinition>();
            AssetDatabase.CreateAsset(stage, StagesPath + "/" + id + ".asset");

            SerializedObject so = new SerializedObject(stage);
            so.FindProperty("stageId").stringValue = id;
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("terrain").objectReferenceValue = terrain;
            so.FindProperty("stones").objectReferenceValue = stones;
            so.FindProperty("speedMultiplier").floatValue = speedMultiplier;
            so.FindProperty("mapPosition").vector2Value = mapPosition;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(stage);
            return stage;
        }
    }
}
#endif
