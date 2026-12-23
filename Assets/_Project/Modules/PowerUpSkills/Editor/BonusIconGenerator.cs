#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using System.IO;
using Game.Data;

namespace Game.Editor
{
    public static class BonusIconGenerator
    {
        private const string OutputFolder = "Assets/_Project/Modules/PowerUpSkills/Resources/UI";
        private const string ConfigPath = "Assets/_Project/Modules/PowerUpSkills/Data/BonusConfig.asset";
        private const int IconSize = 128;

        // Rendering happens far from scene origin to avoid objects from open scene.
        private static readonly Vector3 StudioOffset = new Vector3(10000f, 10000f, 10000f);

        private static readonly string[] PrefabPaths =
        {
            "Assets/_Project/Modules/PowerUpSkills/Prefabs/Bonuses/Bonus_Pistol.prefab",
            "Assets/_Project/Modules/PowerUpSkills/Prefabs/Bonuses/Bonus_Protection.prefab",
            "Assets/_Project/Modules/PowerUpSkills/Prefabs/Bonuses/Bonus_Slowdown.prefab"
        };

        private static readonly string[] IconPaths =
        {
            OutputFolder + "/Icon_Pistol.png",
            OutputFolder + "/Icon_Protection.png",
            OutputFolder + "/Icon_Slowdown.png"
        };

        [MenuItem("Tools/Generate 3D Bonus Icons", false, 10)]
        public static void GenerateIcons()
        {
            Directory.CreateDirectory(OutputFolder);

            var cameraObj = new GameObject("TempCamera");
            cameraObj.transform.position = StudioOffset + new Vector3(0f, 0f, -3f);
            cameraObj.transform.rotation = Quaternion.identity;
            var camera = cameraObj.AddComponent<Camera>();
            camera.orthographic = true;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 10f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.enabled = false;

            var lightObj = new GameObject("TempDirectionalLight");
            lightObj.transform.position = StudioOffset;
            lightObj.transform.rotation = Quaternion.Euler(35f, -30f, 0f);
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.shadows = LightShadows.None;

            var renderTexture = new RenderTexture(IconSize, IconSize, 24, RenderTextureFormat.ARGB32);
            renderTexture.antiAliasing = 4;
            camera.targetTexture = renderTexture;

            RenderTexture previousActive = RenderTexture.active;

            try
            {
                for (int i = 0; i < PrefabPaths.Length; i++)
                {
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPaths[i]);
                    if (prefab == null)
                    {
                        Debug.LogError($"BonusIconGenerator: missing prefab {PrefabPaths[i]}");
                        continue;
                    }

                    var instance = Object.Instantiate(prefab, StudioOffset, Quaternion.identity);

                    var renderers = instance.GetComponentsInChildren<Renderer>();
                    if (renderers.Length == 0)
                    {
                        Debug.LogError($"BonusIconGenerator: prefab {prefab.name} has no Renderer.");
                        Object.DestroyImmediate(instance);
                        continue;
                    }

                    Bounds bounds = renderers[0].bounds;
                    for (int r = 1; r < renderers.Length; r++)
                    {
                        bounds.Encapsulate(renderers[r].bounds);
                    }

                    // Center bounds in center of frame; frame fits larger dimension with 12% margin.
                    instance.transform.position += StudioOffset - bounds.center;
                    camera.orthographicSize = Mathf.Max(bounds.extents.x, bounds.extents.y) * 1.12f;

                    camera.Render();

                    // ReadPixels reads from RenderTexture.active, without this it goes to editor window buffer.
                    RenderTexture.active = renderTexture;
                    var texture = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, false);
                    texture.ReadPixels(new Rect(0, 0, IconSize, IconSize), 0, 0);
                    texture.Apply(false, false);
                    RenderTexture.active = previousActive;

                    File.WriteAllBytes(IconPaths[i], texture.EncodeToPNG());
                    Object.DestroyImmediate(texture);
                    Object.DestroyImmediate(instance);
                    Debug.Log($"Generated icon: {IconPaths[i]}");
                }
            }
            finally
            {
                RenderTexture.active = previousActive;
                camera.targetTexture = null;
                renderTexture.Release();
                Object.DestroyImmediate(renderTexture);
                Object.DestroyImmediate(cameraObj);
                Object.DestroyImmediate(lightObj);
            }

            AssetDatabase.Refresh();
            SetIconImport();
            AssignIconsToConfig();
        }

        [MenuItem("Tools/Configure Bonus Icon Import", false, 11)]
        public static void SetIconImport()
        {
            foreach (string path in IconPaths)
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    Debug.LogError($"BonusIconGenerator: missing importer for {path}");
                    continue;
                }

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.spritePixelsPerUnit = 100f;
                importer.SaveAndReimport();
            }
        }

        [MenuItem("Tools/Assign Bonus Icons To Config", false, 12)]
        public static void AssignIconsToConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<BonusConfig>(ConfigPath);
            if (config == null)
            {
                Debug.LogError($"BonusIconGenerator: missing asset {ConfigPath}");
                return;
            }

            var so = new SerializedObject(config);
            SerializedProperty bonuses = so.FindProperty("bonuses");

            // Order matches BonusType: Pistol, LifeProtection, Slowdown.
            for (int i = 0; i < IconPaths.Length && i < bonuses.arraySize; i++)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(IconPaths[i]);
                if (sprite == null)
                {
                    Debug.LogError($"BonusIconGenerator: {IconPaths[i]} is not a Sprite.");
                    continue;
                }
                bonuses.GetArrayElementAtIndex(i).FindPropertyRelative("iconUI").objectReferenceValue = sprite;
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            Debug.Log("Assigned UI icons to BonusConfig.");
        }
    }
}

#endif
