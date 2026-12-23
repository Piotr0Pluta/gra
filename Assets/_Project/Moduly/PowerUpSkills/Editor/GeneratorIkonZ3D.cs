#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using System.IO;
using Game.Data;

namespace Game.Editor
{
    public static class GeneratorIkonZ3D
    {
        private const string KatalogWyjsciowy = "Assets/_Project/Moduly/PowerUpSkills/Art/UI";
        private const string SciezkaKonfiguracji = "Assets/_Project/Moduly/PowerUpSkills/Dane/KonfiguracjaBonusow.asset";
        private const int RozmiarIkony = 128;

        // Renderowanie odbywa sie daleko od poczatku sceny, zeby do kadru nie wpadly obiekty z otwartej sceny.
        private static readonly Vector3 PrzesuniecieStudia = new Vector3(10000f, 10000f, 10000f);

        private static readonly string[] SciezkiPrefabow =
        {
            "Assets/_Project/Moduly/PowerUpSkills/Prefabs/Bonusy/Bonus_Pistolet.prefab",
            "Assets/_Project/Moduly/PowerUpSkills/Prefabs/Bonusy/Bonus_Ochrona.prefab",
            "Assets/_Project/Moduly/PowerUpSkills/Prefabs/Bonusy/Bonus_Spowolnienie.prefab"
        };

        private static readonly string[] SciezkiIkon =
        {
            KatalogWyjsciowy + "/Ikona_Pistolet.png",
            KatalogWyjsciowy + "/Ikona_Ochrona.png",
            KatalogWyjsciowy + "/Ikona_Spowolnienie.png"
        };

        [MenuItem("Tools/Generate 3D Bonus Icons", false, 10)]
        public static void GenerateIcons()
        {
            Directory.CreateDirectory(KatalogWyjsciowy);

            var cameraObj = new GameObject("TempCamera");
            cameraObj.transform.position = PrzesuniecieStudia + new Vector3(0f, 0f, -3f);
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
            lightObj.transform.position = PrzesuniecieStudia;
            lightObj.transform.rotation = Quaternion.Euler(35f, -30f, 0f);
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.shadows = LightShadows.None;

            var renderTexture = new RenderTexture(RozmiarIkony, RozmiarIkony, 24, RenderTextureFormat.ARGB32);
            renderTexture.antiAliasing = 4;
            camera.targetTexture = renderTexture;

            RenderTexture poprzedniAktywny = RenderTexture.active;

            try
            {
                for (int i = 0; i < SciezkiPrefabow.Length; i++)
                {
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SciezkiPrefabow[i]);
                    if (prefab == null)
                    {
                        Debug.LogError($"GeneratorIkonZ3D: brak prefabu {SciezkiPrefabow[i]}");
                        continue;
                    }

                    var instancja = Object.Instantiate(prefab, PrzesuniecieStudia, Quaternion.identity);

                    var renderery = instancja.GetComponentsInChildren<Renderer>();
                    if (renderery.Length == 0)
                    {
                        Debug.LogError($"GeneratorIkonZ3D: prefab {prefab.name} nie ma Renderera.");
                        Object.DestroyImmediate(instancja);
                        continue;
                    }

                    Bounds granice = renderery[0].bounds;
                    for (int r = 1; r < renderery.Length; r++)
                    {
                        granice.Encapsulate(renderery[r].bounds);
                    }

                    // Srodek granic w srodku kadru; kadr dopasowany do wiekszego wymiaru z 12% marginesu.
                    instancja.transform.position += PrzesuniecieStudia - granice.center;
                    camera.orthographicSize = Mathf.Max(granice.extents.x, granice.extents.y) * 1.12f;

                    camera.Render();

                    // ReadPixels czyta z RenderTexture.active, bez tego trafia do bufora okna edytora.
                    RenderTexture.active = renderTexture;
                    var tekstura = new Texture2D(RozmiarIkony, RozmiarIkony, TextureFormat.RGBA32, false);
                    tekstura.ReadPixels(new Rect(0, 0, RozmiarIkony, RozmiarIkony), 0, 0);
                    tekstura.Apply(false, false);
                    RenderTexture.active = poprzedniAktywny;

                    File.WriteAllBytes(SciezkiIkon[i], tekstura.EncodeToPNG());
                    Object.DestroyImmediate(tekstura);
                    Object.DestroyImmediate(instancja);
                    Debug.Log($"Wygenerowano ikone: {SciezkiIkon[i]}");
                }
            }
            finally
            {
                RenderTexture.active = poprzedniAktywny;
                camera.targetTexture = null;
                renderTexture.Release();
                Object.DestroyImmediate(renderTexture);
                Object.DestroyImmediate(cameraObj);
                Object.DestroyImmediate(lightObj);
            }

            AssetDatabase.Refresh();
            UstawImportIkon();
            PrzypiszIkonyDoKonfiguracji();
        }

        [MenuItem("Tools/Configure Bonus Icon Import", false, 11)]
        public static void UstawImportIkon()
        {
            foreach (string sciezka in SciezkiIkon)
            {
                var importer = AssetImporter.GetAtPath(sciezka) as TextureImporter;
                if (importer == null)
                {
                    Debug.LogError($"GeneratorIkonZ3D: brak importera dla {sciezka}");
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
        public static void PrzypiszIkonyDoKonfiguracji()
        {
            var konfiguracja = AssetDatabase.LoadAssetAtPath<KonfiguracjaBonusow>(SciezkaKonfiguracji);
            if (konfiguracja == null)
            {
                Debug.LogError($"GeneratorIkonZ3D: brak assetu {SciezkaKonfiguracji}");
                return;
            }

            var so = new SerializedObject(konfiguracja);
            SerializedProperty bonusy = so.FindProperty("bonusy");

            // Kolejnosc zgodna z TypBonusu: Pistolet, OchronaZycia, Spowolnienie.
            for (int i = 0; i < SciezkiIkon.Length && i < bonusy.arraySize; i++)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SciezkiIkon[i]);
                if (sprite == null)
                {
                    Debug.LogError($"GeneratorIkonZ3D: {SciezkiIkon[i]} nie jest Sprite'em.");
                    continue;
                }
                bonusy.GetArrayElementAtIndex(i).FindPropertyRelative("ikonaUI").objectReferenceValue = sprite;
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(konfiguracja);
            AssetDatabase.SaveAssets();
            Debug.Log("Przypisano ikony UI do KonfiguracjaBonusow.");
        }
    }
}

#endif
