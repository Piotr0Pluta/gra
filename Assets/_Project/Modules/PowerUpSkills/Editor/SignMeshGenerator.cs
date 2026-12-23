#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class SignMeshGenerator
    {
        private const float FrontZ = -0.04f;
        private const float BackZ = 0.04f;
        private const float VisualScale = 1.5f;
        private const string MeshFolder = "Assets/_Project/Modules/PowerUpSkills/Art/Meshes";
        private const string MaterialFolder = "Assets/_Project/Modules/PowerUpSkills/Art/Materials";
        private const string PrefabFolder = "Assets/_Project/Modules/PowerUpSkills/Prefabs/Bonuses";
        private const string DataPath = "Assets/_Project/Modules/PowerUpSkills/Data/BonusConfig.asset";

        [MenuItem("Game/Bonuses/Generate meshes, materials and prefabs")]
        public static void GenerateAll()
        {
            EnsureFolder("Assets/_Project/Modules/PowerUpSkills/Art");
            EnsureFolder(MeshFolder);
            EnsureFolder(MaterialFolder);
            EnsureFolder("Assets/_Project/Modules/PowerUpSkills/Prefabs");
            EnsureFolder(PrefabFolder);

            Mesh crosshair = SaveMesh("Sign_Crosshair.asset", BuildCrosshair());
            Mesh shield = SaveMesh("Sign_Shield.asset", BuildShield());
            Mesh hourglass = SaveMesh("Sign_Hourglass.asset", BuildHourglass());

            Material pistolMaterial = SaveMaterial("M_Sign_Pistol.mat", new Color(0.95f, 0.30f, 0.25f, 1f));
            Material protectionMaterial = SaveMaterial("M_Sign_Protection.mat", new Color(1f, 0.80f, 0.20f, 1f));
            Material slowdownMaterial = SaveMaterial("M_Sign_Slowdown.mat", new Color(0.25f, 0.65f, 0.95f, 1f));

            RoadBonus pistolPrefab = SavePrefab("Bonus_Pistol.prefab", "Bonus_Pistol", BonusType.Pistol, crosshair, pistolMaterial);
            RoadBonus protectionPrefab = SavePrefab("Bonus_Protection.prefab", "Bonus_Protection", BonusType.LifeProtection, shield, protectionMaterial);
            RoadBonus slowdownPrefab = SavePrefab("Bonus_Slowdown.prefab", "Bonus_Slowdown", BonusType.Slowdown, hourglass, slowdownMaterial);

            AssetDatabase.SaveAssets();
            AssignToConfig(pistolPrefab, protectionPrefab, slowdownPrefab);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("SignMeshGenerator: generated meshes, materials, prefabs, and bonus config.");
        }

        private static void AssignToConfig(RoadBonus pistol, RoadBonus protection, RoadBonus slowdown)
        {
            Game.Data.BonusConfig config = AssetDatabase.LoadAssetAtPath<Game.Data.BonusConfig>(DataPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<Game.Data.BonusConfig>();
                AssetDatabase.CreateAsset(config, DataPath);
            }

            SerializedObject configSO = new SerializedObject(config);
            SerializedProperty bonuses = configSO.FindProperty("bonuses");
            bonuses.arraySize = 3;
            SetDescription(bonuses.GetArrayElementAtIndex(0), BonusType.Pistol, pistol, new Color(0.95f, 0.30f, 0.25f, 1f));
            SetDescription(bonuses.GetArrayElementAtIndex(1), BonusType.LifeProtection, protection, new Color(1f, 0.80f, 0.20f, 1f));
            SetDescription(bonuses.GetArrayElementAtIndex(2), BonusType.Slowdown, slowdown, new Color(0.25f, 0.65f, 0.95f, 1f));
            configSO.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);

            BonusSpawner spawner = UnityEngine.Object.FindAnyObjectByType<BonusSpawner>();
            if (spawner != null)
            {
                SerializedObject spawnerSO = new SerializedObject(spawner);
                SerializedProperty property = spawnerSO.FindProperty("config");
                if (property != null)
                {
                    property.objectReferenceValue = config;
                    spawnerSO.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(spawner);
                }
            }

            Game.HUD hud = UnityEngine.Object.FindAnyObjectByType<Game.HUD>();
            if (hud != null)
            {
                SerializedObject hudSO = new SerializedObject(hud);
                SerializedProperty property = hudSO.FindProperty("config");
                if (property != null)
                {
                    property.objectReferenceValue = config;
                    hudSO.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(hud);
                }
            }
        }

        private static void SetDescription(SerializedProperty element, BonusType type, RoadBonus prefab, Color color)
        {
            element.FindPropertyRelative("type").enumValueIndex = (int)type;
            element.FindPropertyRelative("prefab").objectReferenceValue = prefab;
            element.FindPropertyRelative("signColor").colorValue = color;
        }

        private static Mesh SaveMesh(string fileName, Mesh mesh)
        {
            string path = MeshFolder + "/" + fileName;
            Mesh old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (old != null)
            {
                AssetDatabase.DeleteAsset(path);
            }
            mesh.name = System.IO.Path.GetFileNameWithoutExtension(fileName);
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return AssetDatabase.LoadAssetAtPath<Mesh>(path);
        }

        private static Material SaveMaterial(string fileName, Color color)
        {
            string path = MaterialFolder + "/" + fileName;
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = Shader.Find("Universal Render Pipeline/Lit");
            material.color = color;
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Smoothness", 0.3f);
            material.enableInstancing = true;
            Color emission = color * 0.4f;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static RoadBonus SavePrefab(string fileName, string rootName, BonusType type, Mesh mesh, Material material)
        {
            string path = PrefabFolder + "/" + fileName;
            GameObject old = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (old != null)
            {
                AssetDatabase.DeleteAsset(path);
            }

            GameObject root = new GameObject(rootName);
            root.tag = "Bonus";
            root.transform.localScale = Vector3.one;
            RoadBonus bonus = root.AddComponent<RoadBonus>();
            bonus.Type = type;

            GameObject sign = new GameObject("sign");
            sign.transform.SetParent(root.transform, false);
            sign.transform.localPosition = Vector3.zero;
            MeshFilter filter = sign.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = sign.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            renderer.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab.GetComponent<RoadBonus>();
        }

        private static Mesh BuildCrosshair()
        {
            Builder b = new Builder();
            b.AddRing(Vector2.zero, 0.36f, 0.28f, 24);
            b.AddBox(new Vector2(0f, 0.28f), new Vector2(0.06f, 0.32f));
            b.AddBox(new Vector2(0f, -0.28f), new Vector2(0.06f, 0.32f));
            b.AddBox(new Vector2(-0.28f, 0f), new Vector2(0.32f, 0.06f));
            b.AddBox(new Vector2(0.28f, 0f), new Vector2(0.32f, 0.06f));
            b.AddCircle(Vector2.zero, 0.05f, 8);
            return b.Build("Sign_Crosshair");
        }

        private static Mesh BuildShield()
        {
            Builder b = new Builder();
            b.AddPolygon(new[]
            {
                new Vector2(-0.30f, 0.36f), new Vector2(0.30f, 0.36f),
                new Vector2(0.30f, 0.05f), new Vector2(0.25f, -0.10f),
                new Vector2(0.15f, -0.25f), new Vector2(0f, -0.40f),
                new Vector2(-0.15f, -0.25f), new Vector2(-0.25f, -0.10f),
                new Vector2(-0.30f, 0.05f)
            });
            b.AddBox(new Vector2(0f, 0.08f), new Vector2(0.30f, 0.08f), FrontZ - 0.03f, BackZ - 0.03f);
            b.AddBox(new Vector2(0f, 0.08f), new Vector2(0.08f, 0.30f), FrontZ - 0.03f, BackZ - 0.03f);
            return b.Build("Sign_Shield");
        }

        private static Mesh BuildHourglass()
        {
            Builder b = new Builder();
            b.AddPolygon(new[]
            {
                new Vector2(-0.23f, 0.32f), new Vector2(0.23f, 0.32f),
                new Vector2(0.03f, 0f), new Vector2(-0.03f, 0f)
            });
            b.AddPolygon(new[]
            {
                new Vector2(-0.03f, 0f), new Vector2(0.03f, 0f),
                new Vector2(0.23f, -0.32f), new Vector2(-0.23f, -0.32f)
            });
            b.AddBox(new Vector2(0f, 0.36f), new Vector2(0.60f, 0.08f));
            b.AddBox(new Vector2(0f, -0.36f), new Vector2(0.60f, 0.08f));
            return b.Build("Sign_Hourglass");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            string parent = path.Substring(0, slash);
            string folder = path.Substring(slash + 1);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }

        private sealed class Builder
        {
            private readonly List<Vector3> vertices = new List<Vector3>(512);
            private readonly List<Vector3> normals = new List<Vector3>(512);
            private readonly List<Vector2> uvs = new List<Vector2>(512);
            private readonly List<int> triangles = new List<int>(768);

            public void AddRing(Vector2 center, float outer, float inner, int segments)
            {
                for (int i = 0; i < segments; i++)
                {
                    float a0 = i * Mathf.PI * 2f / segments;
                    float a1 = (i + 1) * Mathf.PI * 2f / segments;
                    AddQuad(new Vector2(Mathf.Cos(a0) * outer, Mathf.Sin(a0) * outer) + center,
                        new Vector2(Mathf.Cos(a1) * outer, Mathf.Sin(a1) * outer) + center,
                        new Vector2(Mathf.Cos(a1) * inner, Mathf.Sin(a1) * inner) + center,
                        new Vector2(Mathf.Cos(a0) * inner, Mathf.Sin(a0) * inner) + center);
                }
            }

            public void AddCircle(Vector2 center, float radius, int segments)
            {
                for (int i = 0; i < segments; i++)
                {
                    float a0 = i * Mathf.PI * 2f / segments;
                    float a1 = (i + 1) * Mathf.PI * 2f / segments;
                    AddPolygon(new[]
                    {
                        center,
                        center + new Vector2(Mathf.Cos(a0) * radius, Mathf.Sin(a0) * radius),
                        center + new Vector2(Mathf.Cos(a1) * radius, Mathf.Sin(a1) * radius)
                    });
                }
            }

            public void AddBox(Vector2 center, Vector2 size)
            {
                AddBox(center, size, FrontZ, BackZ);
            }

            public void AddBox(Vector2 center, Vector2 size, float front, float back)
            {
                float x = size.x * 0.5f;
                float y = size.y * 0.5f;
                AddPolygon(new[]
                {
                    center + new Vector2(-x, -y), center + new Vector2(x, -y),
                    center + new Vector2(x, y), center + new Vector2(-x, y)
                }, front, back);
            }

            public void AddPolygon(Vector2[] polygon)
            {
                AddPolygon(polygon, FrontZ, BackZ);
            }

            public void AddPolygon(Vector2[] polygon, float front, float back)
            {
                int start = vertices.Count;
                for (int i = 0; i < polygon.Length; i++) AddVertex(polygon[i], front, Vector3.back);
                for (int i = 0; i < polygon.Length; i++) AddVertex(polygon[i], back, Vector3.forward);
                for (int i = 1; i < polygon.Length - 1; i++)
                {
                    triangles.Add(start); triangles.Add(start + i + 1); triangles.Add(start + i);
                    int backStart = start + polygon.Length;
                    triangles.Add(backStart); triangles.Add(backStart + i); triangles.Add(backStart + i + 1);
                }
                for (int i = 0; i < polygon.Length; i++)
                {
                    int next = (i + 1) % polygon.Length;
                    AddSide(polygon[i], polygon[next], front, back);
                }
            }

            private void AddQuad(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
            {
                AddPolygon(new[] { a, b, c, d });
            }

            private void AddSide(Vector2 a, Vector2 b, float front, float back)
            {
                int start = vertices.Count;
                Vector3 edge = new Vector3(b.x - a.x, b.y - a.y, 0f).normalized;
                Vector3 normal = new Vector3(edge.y, -edge.x, 0f);
                AddVertex(a, front, normal); AddVertex(b, front, normal);
                AddVertex(b, back, normal); AddVertex(a, back, normal);
                triangles.Add(start); triangles.Add(start + 1); triangles.Add(start + 2);
                triangles.Add(start); triangles.Add(start + 2); triangles.Add(start + 3);
            }

            private void AddVertex(Vector2 xy, float z, Vector3 normal)
            {
                vertices.Add(new Vector3(xy.x * VisualScale, xy.y * VisualScale, z));
                normals.Add(normal);
                uvs.Add(new Vector2(xy.x + 0.5f, xy.y + 0.5f));
            }

            public Mesh Build(string name)
            {
                Mesh mesh = new Mesh { name = name };
                mesh.SetVertices(vertices);
                mesh.SetNormals(normals);
                mesh.SetUVs(0, uvs);
                mesh.SetTriangles(triangles, 0, true);
                mesh.RecalculateBounds();
                if (triangles.Count / 3 > 400) throw new InvalidOperationException(name + " has too many triangles.");
                return mesh;
            }
        }
    }
}

#endif
