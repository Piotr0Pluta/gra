#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Sceneria.Editor
{
    public static class GeneratorDrzew
    {
        private const string MeshFolder = "Assets/_Project/Moduly/PowerUpSkills/Art/Meshes";
        private const string MaterialFolder = "Assets/_Project/Moduly/PowerUpSkills/Art/Materials";
        private const string PrefabFolder = "Assets/_Project/Moduly/PowerUpSkills/Prefabs/Sceneria";
        private const string ShaderName = "Game/DrzewoWiatr";
        private const int MaxTriangles = 250;

        private sealed class MeshData
        {
            public readonly List<Vector3> Vertices = new List<Vector3>(768);
            public readonly List<Vector3> Normals = new List<Vector3>(768);
            public readonly List<Color> Colors = new List<Color>(768);
            public readonly List<int> Indices = new List<int>(768);
        }

        [MenuItem("Tools/Game/Generuj Drzewa")]
        public static void GenerujDrzewa()
        {
            EnsureFolders();
            Shader shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogError("Nie znaleziono shadera " + ShaderName + ". Odśwież import shadera i uruchom generator ponownie.");
                return;
            }

            CleanSceneObjects();

            Mesh mesh1 = CreateMesh("Drzewo_1_Swierk", BuildSpruce());
            Mesh mesh2 = CreateMesh("Drzewo_2_Lisciaste", BuildDeciduous());
            Mesh mesh3 = CreateMesh("Drzewo_3_Brzoza", BuildBirch());

            Material material1 = CreateMaterial("Drzewo_1", shader, new Color(0.12f, 0.34f, 0.08f, 1f), 0.10f, 1.2f, 0.42f, 2.2f, 6.15f);
            Material material2 = CreateMaterial("Drzewo_2", shader, new Color(0.16f, 0.52f, 0.10f, 1f), 0.16f, 1.5f, 0.35f, 2.4f, 6.4f);
            Material material3 = CreateMaterial("Drzewo_3", shader, new Color(0.46f, 0.78f, 0.20f, 1f), 0.22f, 1.8f, 0.32f, 3.0f, 7.2f);

            CreatePrefab("Drzewo_1", mesh1, material1);
            CreatePrefab("Drzewo_2", mesh2, material2);
            CreatePrefab("Drzewo_3", mesh3, material3);

            CreateSceneSpawnerRoot();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Wygenerowano trzy niskopolygonowe drzewa, materiały, prefaby i punkt SpawnerDrzew.");
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets/_Project/Moduly/PowerUpSkills/Art", "Meshes");
            EnsureFolder("Assets/_Project/Moduly/PowerUpSkills/Art", "Materials");
            EnsureFolder("Assets/_Project/Moduly/PowerUpSkills/Prefabs", "Sceneria");
        }

        private static void EnsureFolder(string parent, string child)
        {
            string path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, child);
        }

        private static void CleanSceneObjects()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            GameObject keeper = null;
            GameObject[] sceneObjects = Resources.FindObjectsOfTypeAll<GameObject>();
            for (int i = 0; i < sceneObjects.Length; i++)
            {
                GameObject go = sceneObjects[i];
                if (!go.scene.IsValid() || go.scene != activeScene)
                    continue;

                bool spawnerRoot = go.name == "SpawnerDrzew";
                bool oldTree = go.name == "Drzewo_1" || go.name == "Drzewo_2" || go.name == "Drzewo_3" || go.name.StartsWith("Drzewo_");
                if (spawnerRoot)
                {
                    if (keeper == null)
                    {
                        keeper = go;
                    }
                    else
                    {
                        UnityEngine.Object.DestroyImmediate(go);
                    }
                }
                else if (oldTree)
                {
                    UnityEngine.Object.DestroyImmediate(go);
                }
            }

            if (keeper == null)
            {
                keeper = new GameObject("SpawnerDrzew");
                keeper.transform.position = Vector3.zero;
                keeper.isStatic = false;
            }

            EditorSceneManager.MarkSceneDirty(activeScene);
        }

        private static Mesh CreateMesh(string assetName, MeshData data)
        {
            int triangleCount = data.Indices.Count / 3;
            if (triangleCount > MaxTriangles)
            {
                Debug.LogError(assetName + " przekracza limit " + MaxTriangles + " trójkątów: " + triangleCount);
                throw new InvalidOperationException(assetName + " ma za dużo trójkątów.");
            }

            string path = MeshFolder + "/" + assetName + ".asset";
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                mesh = new Mesh { name = assetName };
                AssetDatabase.CreateAsset(mesh, path);
            }
            else
            {
                mesh.Clear();
            }

            mesh.SetVertices(data.Vertices);
            mesh.SetNormals(data.Normals);
            mesh.SetColors(data.Colors);
            mesh.SetTriangles(data.Indices, 0, true);
            mesh.RecalculateBounds();
            Bounds bounds = mesh.bounds;
            bounds.Expand(new Vector3(1f, 0f, 1f));
            bounds.min = new Vector3(bounds.min.x, 0f, bounds.min.z);
            mesh.bounds = bounds;
            EditorUtility.SetDirty(mesh);
            return mesh;
        }

        private static Material CreateMaterial(string assetName, Shader shader, Color baseColor, float windStrength, float windSpeed, float frequency, float trunkHeight, float treeHeight)
        {
            string path = MaterialFolder + "/" + assetName + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader) { name = assetName };
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                material.shader = shader;
            }

            material.enableInstancing = true;
            material.SetColor("_BaseColor", baseColor);
            material.SetFloat("_SilaWiatru", windStrength);
            material.SetFloat("_PredkoscWiatru", windSpeed);
            material.SetFloat("_CzestotliwoscWiatru", frequency);
            material.SetFloat("_WysokoscPnia", trunkHeight);
            material.SetFloat("_WysokoscDrzewa", treeHeight);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void CreatePrefab(string assetName, Mesh mesh, Material material)
        {
            string path = PrefabFolder + "/" + assetName + ".prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
                AssetDatabase.DeleteAsset(path);

            GameObject root = new GameObject(assetName);
            root.isStatic = false;
            MeshFilter filter = root.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = root.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void CreateSceneSpawnerRoot()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.IsValid() && !string.IsNullOrEmpty(activeScene.path))
                EditorSceneManager.SaveScene(activeScene);
        }

        private static MeshData BuildSpruce()
        {
            MeshData data = new MeshData();
            AddPrismSegment(data, 0f, 2.2f, 0.28f, 0.25f, 6, Color.Lerp(new Color(0.22f, 0.12f, 0.05f), new Color(0.34f, 0.18f, 0.07f), 0.5f));
            AddCone(data, 2.0f, 2.0f, 1.25f, new Color(0.08f, 0.24f, 0.04f));
            AddCone(data, 2.9f, 2.0f, 1.05f, new Color(0.10f, 0.30f, 0.05f));
            AddCone(data, 3.8f, 1.8f, 0.78f, new Color(0.13f, 0.36f, 0.06f));
            AddCone(data, 4.65f, 1.5f, 0.52f, new Color(0.16f, 0.42f, 0.08f));
            return data;
        }

        private static MeshData BuildDeciduous()
        {
            MeshData data = new MeshData();
            AddPrismSegment(data, 0f, 1.2f, 0.30f, 0.27f, 6, new Color(0.28f, 0.14f, 0.06f));
            AddPrismSegment(data, 1.2f, 2.45f, 0.27f, 0.22f, 6, new Color(0.34f, 0.17f, 0.07f));
            AddIcosphere(data, new Vector3(-0.34f, 3.0f, 0f), new Vector3(1.05f, 0.90f, 0.90f), 7, new Color(0.12f, 0.42f, 0.07f));
            AddIcosphere(data, new Vector3(0.42f, 3.42f, 0.06f), new Vector3(1.00f, 0.95f, 0.82f), 19, new Color(0.16f, 0.50f, 0.08f));
            AddIcosphere(data, new Vector3(0.02f, 4.12f, -0.02f), new Vector3(0.78f, 0.75f, 0.70f), 31, new Color(0.20f, 0.56f, 0.10f));
            return data;
        }

        private static MeshData BuildBirch()
        {
            MeshData data = new MeshData();
            AddPrismSegment(data, 0f, 1.25f, 0.18f, 0.16f, 6, new Color(0.86f, 0.86f, 0.75f));
            AddPrismSegment(data, 1.25f, 2.5f, 0.16f, 0.14f, 6, new Color(0.14f, 0.12f, 0.08f));
            AddPrismSegment(data, 2.5f, 3.75f, 0.14f, 0.11f, 6, new Color(0.90f, 0.90f, 0.79f));
            AddIcosphere(data, new Vector3(-0.28f, 4.18f, 0f), new Vector3(0.62f, 1.10f, 0.58f), 43, new Color(0.34f, 0.66f, 0.15f));
            AddIcosphere(data, new Vector3(0.30f, 4.78f, 0.02f), new Vector3(0.56f, 0.95f, 0.52f), 59, new Color(0.48f, 0.76f, 0.20f));
            return data;
        }

        private static void AddPrismSegment(MeshData data, float y0, float y1, float radius0, float radius1, int sides, Color color)
        {
            for (int i = 0; i < sides; i++)
            {
                float a0 = Mathf.PI * 2f * i / sides;
                float a1 = Mathf.PI * 2f * (i + 1) / sides;
                Vector3 b0 = new Vector3(Mathf.Cos(a0) * radius0, y0, Mathf.Sin(a0) * radius0);
                Vector3 b1 = new Vector3(Mathf.Cos(a1) * radius0, y0, Mathf.Sin(a1) * radius0);
                Vector3 t0 = new Vector3(Mathf.Cos(a0) * radius1, y1, Mathf.Sin(a0) * radius1);
                Vector3 t1 = new Vector3(Mathf.Cos(a1) * radius1, y1, Mathf.Sin(a1) * radius1);
                AddTriangle(data, b0, t0, t1, color);
                AddTriangle(data, b0, t1, b1, color);
            }
        }

        private static void AddCone(MeshData data, float baseY, float height, float baseRadius, Color color)
        {
            int sides = 8;
            Vector3 center = new Vector3(0f, baseY, 0f);
            Vector3 apex = new Vector3(0f, baseY + height, 0f);
            for (int i = 0; i < sides; i++)
            {
                float a0 = Mathf.PI * 2f * i / sides;
                float a1 = Mathf.PI * 2f * (i + 1) / sides;
                Vector3 p0 = new Vector3(Mathf.Cos(a0) * baseRadius, baseY, Mathf.Sin(a0) * baseRadius);
                Vector3 p1 = new Vector3(Mathf.Cos(a1) * baseRadius, baseY, Mathf.Sin(a1) * baseRadius);
                AddTriangle(data, p0, apex, p1, color);
                AddTriangle(data, center, p1, p0, color);
            }
        }

        private static void AddIcosphere(MeshData data, Vector3 center, Vector3 scale, int seed, Color color)
        {
            float phi = (1f + Mathf.Sqrt(5f)) * 0.5f;
            Vector3[] baseVertices =
            {
                new Vector3(-1f, phi, 0f), new Vector3(1f, phi, 0f), new Vector3(-1f, -phi, 0f), new Vector3(1f, -phi, 0f),
                new Vector3(0f, -1f, phi), new Vector3(0f, 1f, phi), new Vector3(0f, -1f, -phi), new Vector3(0f, 1f, -phi),
                new Vector3(phi, 0f, -1f), new Vector3(phi, 0f, 1f), new Vector3(-phi, 0f, -1f), new Vector3(-phi, 0f, 1f)
            };
            int[,] faces =
            {
                { 0, 11, 5 }, { 0, 5, 1 }, { 0, 1, 7 }, { 0, 7, 10 }, { 0, 10, 11 },
                { 1, 5, 9 }, { 5, 11, 4 }, { 11, 10, 2 }, { 10, 7, 6 }, { 7, 1, 8 },
                { 3, 9, 4 }, { 3, 4, 2 }, { 3, 2, 6 }, { 3, 6, 8 }, { 3, 8, 9 },
                { 4, 9, 5 }, { 2, 4, 11 }, { 6, 2, 10 }, { 8, 6, 7 }, { 9, 8, 1 }
            };
            Vector3[] vertices = new Vector3[baseVertices.Length];
            for (int i = 0; i < baseVertices.Length; i++)
            {
                Vector3 normalized = baseVertices[i].normalized;
                float jitter = 0.94f + (((i * 37 + seed * 17) % 13) / 100f);
                vertices[i] = center + Vector3.Scale(normalized * jitter, scale);
            }

            for (int i = 0; i < faces.GetLength(0); i++)
            {
                Vector3 a = vertices[faces[i, 0]];
                Vector3 b = vertices[faces[i, 1]];
                Vector3 c = vertices[faces[i, 2]];
                Vector3 normal = Vector3.Cross(b - a, c - a);
                if (Vector3.Dot(normal, (a + b + c) / 3f - center) < 0f)
                    AddTriangle(data, a, c, b, color);
                else
                    AddTriangle(data, a, b, c, color);
            }
        }

        private static void AddTriangle(MeshData data, Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            int start = data.Vertices.Count;
            data.Vertices.Add(a);
            data.Vertices.Add(b);
            data.Vertices.Add(c);
            data.Normals.Add(normal);
            data.Normals.Add(normal);
            data.Normals.Add(normal);
            data.Colors.Add(color);
            data.Colors.Add(color);
            data.Colors.Add(color);
            data.Indices.Add(start);
            data.Indices.Add(start + 1);
            data.Indices.Add(start + 2);
        }
    }
}

#endif
