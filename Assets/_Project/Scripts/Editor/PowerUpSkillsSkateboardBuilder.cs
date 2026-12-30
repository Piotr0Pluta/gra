#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

namespace Game.Editor
{
    public static class PowerUpSkillsSkateboardBuilder
    {
        private const string Root = "Assets/_Project/Modules/PowerUpSkills";
        private const string Meshes = Root + "/Art/Meshes";
        private const string Materials = Root + "/Art/Materials";
        private const string Prefabs = Root + "/Prefabs";
        private const string ScenePath = "Assets/_Project/Scenes/PowerUpSkills.unity";
        private const string BoardMeshPath = "Assets/_Project/Modules/SkateShop/Art/Meshes/Mesh_Board_Standard.asset";
        private const string BoardMaterialPath = "Assets/_Project/Modules/SkateShop/Art/Materials/M_Board_Garage.mat";
        private const string StoneConfigPath = Root + "/Data/StoneConfig.asset";

        [MenuItem("Game/PowerUpSkills/Build Skateboard And Barriers")]
        public static void Build()
        {
            EnsureFolder(Meshes);
            EnsureFolder(Materials);
            EnsureFolder(Prefabs + "/Player");
            EnsureFolder(Prefabs + "/Obstacles");

            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            CleanSceneDuplicates(scene);

            Mesh barrierMesh = CreateBarrierMesh();
            Material barrierMaterial = CreateBarrierMaterial();
            GameObject skateboardPrefab = CreateSkateboardPrefab();
            GameObject barrierPrefab = CreateBarrierPrefab(barrierMesh, barrierMaterial);
            ConfigureScene(scene, skateboardPrefab);

            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            float boardHeight = GetBoardHeight();
            Debug.Log("PowerUpSkills builder complete. boardHeight=" + boardHeight.ToString("F4") + ", barrierWidth=2.0000, barrierPrefab=" + AssetDatabase.GetAssetPath(barrierPrefab));
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }

        private static void CleanSceneDuplicates(Scene scene)
        {
            List<GameObject> players = FindSceneRoots(scene, "Player");
            for (int i = 1; i < players.Count; i++)
            {
                Undo.DestroyObjectImmediate(players[i]);
            }

            List<GameObject> namedSpawners = FindSceneRoots(scene, "StoneSpawner");
            for (int i = 1; i < namedSpawners.Count; i++)
            {
                Undo.DestroyObjectImmediate(namedSpawners[i]);
            }

            List<MonoBehaviour> stoneSpawners = new List<MonoBehaviour>();
            MonoBehaviour[] behaviours = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i].GetType().Name == "StoneSpawner" && behaviours[i].gameObject.scene == scene)
                {
                    stoneSpawners.Add(behaviours[i]);
                }
            }
            for (int i = 1; i < stoneSpawners.Count; i++)
            {
                Undo.DestroyObjectImmediate(stoneSpawners[i]);
            }

            Light[] lights = UnityEngine.Object.FindObjectsOfType<Light>(true);
            bool keptLight = false;
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].gameObject.scene != scene)
                {
                    continue;
                }
                if (!keptLight)
                {
                    keptLight = true;
                }
                else
                {
                    Undo.DestroyObjectImmediate(lights[i]);
                }
            }
        }

        private static List<GameObject> FindSceneRoots(Scene scene, string objectName)
        {
            List<GameObject> result = new List<GameObject>();
            GameObject[] objects = UnityEngine.Object.FindObjectsOfType<GameObject>(true);
            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i].scene == scene && objects[i].transform.parent == null && objects[i].name == objectName)
                {
                    result.Add(objects[i]);
                }
            }
            return result;
        }

        private static GameObject CreateSkateboardPrefab()
        {
            string path = Prefabs + "/Player/PF_Skateboard.prefab";
            DeleteAssetIfExists(path);

            Mesh boardMesh = AssetDatabase.LoadAssetAtPath<Mesh>(BoardMeshPath);
            Material boardMaterial = AssetDatabase.LoadAssetAtPath<Material>(BoardMaterialPath);
            if (boardMesh == null || boardMaterial == null)
            {
                throw new InvalidOperationException("Missing shared SkateShop board mesh or material.");
            }

            GameObject root = new GameObject("PF_Skateboard");
            root.transform.localScale = Vector3.one;
            GameObject model = new GameObject("Model");
            model.transform.SetParent(root.transform, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            model.transform.localScale = Vector3.one;

            MeshFilter filter = model.AddComponent<MeshFilter>();
            filter.sharedMesh = boardMesh;
            MeshRenderer renderer = model.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = boardMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.BlendProbes;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static Mesh CreateBarrierMesh()
        {
            string path = Meshes + "/Mesh_Barrier.asset";
            DeleteAssetIfExists(path);

            const float width = 2f;
            const float post = 0.08f;
            const float depth = 0.20f;
            const float top = 1.30f;
            const float barBottom = 1.10f;
            const int stripeCount = 8;

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            List<Color> colors = new List<Color>();
            Color white = Color.white;
            Color red = new Color(0.75f, 0.03f, 0.02f, 1f);

            AddBox(vertices, triangles, colors, new Vector3(-width * 0.5f + post * 0.5f, top * 0.5f, 0f), new Vector3(post, top, depth), white);
            AddBox(vertices, triangles, colors, new Vector3(width * 0.5f - post * 0.5f, top * 0.5f, 0f), new Vector3(post, top, depth), white);
            float stripeWidth = width / stripeCount;
            for (int i = 0; i < stripeCount; i++)
            {
                float x = -width * 0.5f + stripeWidth * (i + 0.5f);
                AddBox(vertices, triangles, colors, new Vector3(x, (barBottom + top) * 0.5f, 0f), new Vector3(stripeWidth + 0.001f, top - barBottom, depth), (i % 2 == 0) ? white : red);
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_Barrier";
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.SetColors(colors);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static void AddBox(List<Vector3> vertices, List<int> triangles, List<Color> colors, Vector3 center, Vector3 size, Color color)
        {
            Vector3 h = size * 0.5f;
            int start = vertices.Count;
            vertices.Add(center + new Vector3(-h.x, -h.y, -h.z));
            vertices.Add(center + new Vector3(h.x, -h.y, -h.z));
            vertices.Add(center + new Vector3(-h.x, h.y, -h.z));
            vertices.Add(center + new Vector3(h.x, h.y, -h.z));
            vertices.Add(center + new Vector3(-h.x, -h.y, h.z));
            vertices.Add(center + new Vector3(h.x, -h.y, h.z));
            vertices.Add(center + new Vector3(-h.x, h.y, h.z));
            vertices.Add(center + new Vector3(h.x, h.y, h.z));
            for (int i = 0; i < 8; i++)
            {
                colors.Add(color);
            }
            AddQuad(triangles, start + 1, start + 3, start + 7, start + 5);
            AddQuad(triangles, start + 0, start + 4, start + 6, start + 2);
            AddQuad(triangles, start + 2, start + 6, start + 7, start + 3);
            AddQuad(triangles, start + 0, start + 1, start + 5, start + 4);
            AddQuad(triangles, start + 4, start + 5, start + 7, start + 6);
            AddQuad(triangles, start + 0, start + 2, start + 3, start + 1);
        }

        private static void AddQuad(List<int> triangles, int a, int b, int c, int d)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
            triangles.Add(a); triangles.Add(c); triangles.Add(d);
        }

        private static Material CreateBarrierMaterial()
        {
            string path = Materials + "/M_Barrier.mat";
            DeleteAssetIfExists(path);
            Shader shader = Shader.Find("Game/TerrainVertexColor");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }
            Material material = new Material(shader);
            material.name = "M_Barrier";
            material.enableInstancing = true;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", Color.white);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject CreateBarrierPrefab(Mesh mesh, Material material)
        {
            string path = Prefabs + "/Obstacles/Barrier.prefab";
            DeleteAssetIfExists(path);
            GameObject root = new GameObject("Barrier");
            root.transform.localScale = Vector3.one;
            root.tag = "Stone";
            root.AddComponent<Game.Obstacles.Barrier>();
            root.layer = 0;

            BoxCollider collider = root.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.center = new Vector3(0f, 1.20f, 0f);
            collider.size = new Vector3(2f, 0.20f, 0.20f);

            GameObject model = new GameObject("Model");
            model.transform.SetParent(root.transform, false);
            MeshFilter filter = model.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = model.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);

            var config = AssetDatabase.LoadAssetAtPath<Game.Obstacles.BarrierConfig>(Root + "/Data/BarrierConfig.asset");
            if (config != null)
            {
                config.prefab = prefab.GetComponent<Game.Obstacles.Barrier>();
                EditorUtility.SetDirty(config);
            }

            return prefab;
        }

        private static void ConfigureScene(Scene scene, GameObject skateboardPrefab)
        {
            GameObject player = FindFirstRoot(scene, "Player");
            if (player == null)
            {
                throw new InvalidOperationException("Player root not found in PowerUpSkills scene.");
            }

            Transform existing = player.transform.Find("Skateboard");
            if (existing != null)
            {
                Undo.DestroyObjectImmediate(existing.gameObject);
            }
            GameObject skateboard = PrefabUtility.InstantiatePrefab(skateboardPrefab, scene) as GameObject;
            if (skateboard == null)
            {
                throw new InvalidOperationException("Could not instantiate PF_Skateboard.");
            }
            skateboard.name = "Skateboard";
            skateboard.transform.SetParent(player.transform, false);
            skateboard.transform.localPosition = new Vector3(0f, -1f, 0f); // road level under the capsule
            skateboard.transform.localRotation = Quaternion.identity;
            skateboard.transform.localScale = Vector3.one;

            GameObject barrierSpawner = FindFirstRoot(scene, "BarrierSpawner");
            if (barrierSpawner == null)
            {
                barrierSpawner = new GameObject("BarrierSpawner");
                SceneManager.MoveGameObjectToScene(barrierSpawner, scene);
            }
            barrierSpawner.transform.position = Vector3.zero;
            barrierSpawner.transform.rotation = Quaternion.identity;
            barrierSpawner.transform.localScale = Vector3.one;
        }

        private static GameObject FindFirstRoot(Scene scene, string objectName)
        {
            List<GameObject> roots = FindSceneRoots(scene, objectName);
            return roots.Count == 0 ? null : roots[0];
        }

        private static float GetBoardHeight()
        {
            Mesh boardMesh = AssetDatabase.LoadAssetAtPath<Mesh>(BoardMeshPath);
            return boardMesh == null ? 0f : boardMesh.bounds.max.y;
        }

        private static void DeleteAssetIfExists(string path)
        {
            if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
            }
        }
    }
}
#endif
