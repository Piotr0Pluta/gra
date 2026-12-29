using System;
using UnityEditor;
using UnityEngine;
using Game.SkateShop.Character;

namespace Game.Editor
{
    public static class SkaterPrefabConfigurator
    {
        private const string PrefabPath = "Assets/_Project/Modules/SkateShop/Prefabs/PF_SkaterBoy.prefab";

        [MenuItem("Tools/SkateShop/Configure Skater Prefab")]
        public static void ConfigureSkaterPrefab()
        {
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(PrefabPath);
            if (prefabRoot == null)
                throw new InvalidOperationException("Could not load prefab: " + PrefabPath);

            try
            {
                Transform hatSlot = FindChild(prefabRoot.transform, "HatSlot");
                Transform boardSlot = FindChild(prefabRoot.transform, "BoardSlot");
                if (hatSlot == null || boardSlot == null)
                    throw new InvalidOperationException("PF_SkaterBoy must contain HatSlot and BoardSlot.");

                SkaterAppearance appearance = prefabRoot.GetComponent<SkaterAppearance>();
                if (appearance == null)
                    appearance = prefabRoot.AddComponent<SkaterAppearance>();

                SkaterTurntable turntable = prefabRoot.GetComponent<SkaterTurntable>();
                if (turntable == null)
                    turntable = prefabRoot.AddComponent<SkaterTurntable>();

                MeshRenderer[] outfitRenderers = FindOutfitRenderers(prefabRoot.transform);
                if (outfitRenderers.Length == 0)
                    throw new InvalidOperationException("PF_SkaterBoy contains no Outfit_Shirt_*, Outfit_Pants_* or Outfit_Shoes_* renderers.");

                SerializedObject serializedAppearance = new SerializedObject(appearance);
                serializedAppearance.FindProperty("hatSlotFilter").objectReferenceValue = hatSlot.GetComponent<MeshFilter>();
                serializedAppearance.FindProperty("hatSlotRenderer").objectReferenceValue = hatSlot.GetComponent<MeshRenderer>();
                serializedAppearance.FindProperty("boardSlotFilter").objectReferenceValue = boardSlot.GetComponent<MeshFilter>();
                serializedAppearance.FindProperty("boardSlotRenderer").objectReferenceValue = boardSlot.GetComponent<MeshRenderer>();

                SerializedProperty outfitProperty = serializedAppearance.FindProperty("outfitRenderers");
                outfitProperty.arraySize = outfitRenderers.Length;
                for (int i = 0; i < outfitRenderers.Length; i++)
                    outfitProperty.GetArrayElementAtIndex(i).objectReferenceValue = outfitRenderers[i];

                serializedAppearance.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(appearance);
                EditorUtility.SetDirty(turntable);

                bool saved = false;
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, PrefabPath, out saved);
                if (!saved)
                    throw new InvalidOperationException("Unity did not save the configured prefab: " + PrefabPath);

                AssetDatabase.SaveAssets();
                Debug.Log("Configured PF_SkaterBoy: SkaterAppearance, SkaterTurntable, HatSlot, BoardSlot and " + outfitRenderers.Length + " outfit renderers.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        private static Transform FindChild(Transform parent, string childName)
        {
            if (parent.name == childName)
                return parent;

            for (int i = 0; i < parent.childCount; i++)
            {
                Transform result = FindChild(parent.GetChild(i), childName);
                if (result != null)
                    return result;
            }

            return null;
        }

        private static MeshRenderer[] FindOutfitRenderers(Transform root)
        {
            MeshRenderer[] allRenderers = root.GetComponentsInChildren<MeshRenderer>(true);
            Array.Sort(allRenderers, CompareOutfitRenderers);

            int count = 0;
            for (int i = 0; i < allRenderers.Length; i++)
            {
                if (IsOutfitRenderer(allRenderers[i]))
                    count++;
            }

            MeshRenderer[] result = new MeshRenderer[count];
            int resultIndex = 0;
            for (int i = 0; i < allRenderers.Length; i++)
            {
                if (IsOutfitRenderer(allRenderers[i]))
                    result[resultIndex++] = allRenderers[i];
            }

            return result;
        }

        private static int CompareOutfitRenderers(MeshRenderer left, MeshRenderer right)
        {
            int categoryComparison = GetOutfitCategory(left).CompareTo(GetOutfitCategory(right));
            if (categoryComparison != 0)
                return categoryComparison;
            return string.CompareOrdinal(left.name, right.name);
        }

        private static int GetOutfitCategory(MeshRenderer renderer)
        {
            if (renderer.name.StartsWith("Outfit_Shirt_", StringComparison.Ordinal))
                return 0;
            if (renderer.name.StartsWith("Outfit_Pants_", StringComparison.Ordinal))
                return 1;
            return 2;
        }

        private static bool IsOutfitRenderer(MeshRenderer renderer)
        {
            return renderer.name.StartsWith("Outfit_Shirt_", StringComparison.Ordinal)
                || renderer.name.StartsWith("Outfit_Pants_", StringComparison.Ordinal)
                || renderer.name.StartsWith("Outfit_Shoes_", StringComparison.Ordinal);
        }
    }
}
