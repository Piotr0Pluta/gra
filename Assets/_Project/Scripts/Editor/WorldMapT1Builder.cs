using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;

namespace GRA.EditorTools
{
    public static class WorldMapT1Builder
    {
        private const string ScenePath = "Assets/_Project/Scenes/WorldMap.unity";
        private const string RunSource = "Assets/_Project/Modules/PowerUpSkills/Scenes/EndlessRunner.unity";
        private const string RunTarget = "Assets/_Project/Scenes/PowerUpSkills.unity";
        private const string MeshRoot = "Assets/_Project/Modules/WorldMap/Art/Meshes";
        private const string MaterialRoot = "Assets/_Project/Art/Materials/City";
        private const string CityPrefabRoot = "Assets/_Project/Modules/WorldMap/Prefabs/City";
        private const string MarkerPrefabRoot = "Assets/_Project/Modules/WorldMap/Prefabs/Markers";

        [MenuItem("GRA/Build WorldMap T1")]
        public static void BuildWorldMapT1()
        {
            EnsureFolders();
            MoveRunScene();
            int markerLayer = EnsureMissionMarkerLayer();
            ConfigureBuildSettings();

            Dictionary<string, Material> materials = CreateMaterials();
            Dictionary<string, Mesh> meshes = CreateMeshes();
            Dictionary<string, GameObject> cityPrefabs = CreateCityPrefabs(meshes, materials);
            GameObject markerPrefab = CreateMarkerPrefab(meshes, materials, markerLayer);

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            ClearScene(scene);
            BuildScene(scene, cityPrefabs, markerPrefab, materials, markerLayer);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("WorldMap T1 build completed: scene, materials, meshes, prefabs, markers and build settings configured.");
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets/_Project/Modules/WorldMap");
            EnsureFolder("Assets/_Project/Modules/WorldMap/Art");
            EnsureFolder("Assets/_Project/Modules/WorldMap/Art/Meshes");
            EnsureFolder("Assets/_Project/Modules/WorldMap/Prefabs");
            EnsureFolder(CityPrefabRoot);
            EnsureFolder(MarkerPrefabRoot);
            EnsureFolder("Assets/_Project/Art");
            EnsureFolder("Assets/_Project/Art/Materials");
            EnsureFolder(MaterialRoot);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            string parent = path.Substring(0, slash);
            string name = path.Substring(slash + 1);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static void MoveRunScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(RunSource) != null)
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(RunTarget) != null)
                    throw new InvalidOperationException("PowerUpSkills target scene already exists; refusing to overwrite it.");
                string error = AssetDatabase.MoveAsset(RunSource, RunTarget);
                if (!string.IsNullOrEmpty(error)) throw new InvalidOperationException(error);
            }
            else if (AssetDatabase.LoadAssetAtPath<SceneAsset>(RunTarget) == null)
            {
                throw new InvalidOperationException("EndlessRunner source scene was not found.");
            }

            string oldFolder = "Assets/_Project/Modules/PowerUpSkills/Scenes";
            if (AssetDatabase.IsValidFolder(oldFolder) && AssetDatabase.FindAssets("", new[] { oldFolder }).Length == 0)
                AssetDatabase.DeleteAsset(oldFolder);
        }

        private static int EnsureMissionMarkerLayer()
        {
            string[] layers = UnityEditorInternal.InternalEditorUtility.layers;
            for (int i = 0; i < layers.Length; i++)
                if (layers[i] == "MissionMarker") return LayerMask.NameToLayer("MissionMarker");

            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layerProperty = tagManager.FindProperty("layers");
            for (int i = 8; i < layerProperty.arraySize; i++)
            {
                SerializedProperty element = layerProperty.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(element.stringValue))
                {
                    element.stringValue = "MissionMarker";
                    tagManager.ApplyModifiedProperties();
                    return i;
                }
            }
            throw new InvalidOperationException("No empty user layer is available for MissionMarker.");
        }

        private static void ConfigureBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/_Project/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene(ScenePath, true),
                new EditorBuildSettingsScene(RunTarget, true)
            };
        }

        private static Dictionary<string, Material> CreateMaterials()
        {
            var result = new Dictionary<string, Material>();
            AddMaterial(result, "M_City_Asphalt", new Color(0.07f, 0.08f, 0.09f), false, false);
            AddMaterial(result, "M_City_Sidewalk", new Color(0.55f, 0.57f, 0.56f), false, false);
            AddMaterial(result, "M_City_Concrete", new Color(0.39f, 0.42f, 0.43f), false, false);
            AddMaterial(result, "M_City_Brick", new Color(0.38f, 0.16f, 0.10f), false, false);
            AddMaterial(result, "M_City_Metal", new Color(0.22f, 0.27f, 0.29f), false, false);
            AddMaterial(result, "M_City_Glass", new Color(0.035f, 0.09f, 0.13f), false, false);
            AddMaterial(result, "M_City_Grass", new Color(0.14f, 0.34f, 0.17f), false, false);
            AddMaterial(result, "M_City_NeonMuted", new Color(0.45f, 0.08f, 0.22f), true, false);
            AddMaterial(result, "M_City_NeonMuted_Cyan", new Color(0.04f, 0.32f, 0.38f), true, false);
            AddMaterial(result, "M_City_NeonMuted_Amber", new Color(0.52f, 0.26f, 0.05f), true, false);
            AddMaterial(result, "M_City_Water", new Color(0.04f, 0.24f, 0.33f), false, false);
            AddMaterial(result, "M_Marker_Glow", new Color(1f, 0.48f, 0.04f), true, true);
            return result;
        }

        private static void AddMaterial(Dictionary<string, Material> result, string name, Color color, bool emission, bool unlit)
        {
            string path = MaterialRoot + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find(unlit ? "Unlit/Color" : "Standard");
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            material.enableInstancing = true;
            SetColor(material, "_BaseColor", color);
            SetColor(material, "_Color", color);
            if (emission)
            {
                material.EnableKeyword("_EMISSION");
                SetColor(material, "_EmissionColor", color * (unlit ? 1.2f : 0.45f));
            }
            result[name] = material;
        }

        private static void SetColor(Material material, string property, Color color)
        {
            if (material.HasProperty(property)) material.SetColor(property, color);
        }

        private static Dictionary<string, Mesh> CreateMeshes()
        {
            var result = new Dictionary<string, Mesh>();
            result["Mesh_Skyscraper_A"] = SaveMesh("Mesh_Skyscraper_A", Combine(PartBox(Vector3.zero, new Vector3(7f, 18f, 7f)), PartBox(new Vector3(0f, 11f, 0f), new Vector3(5f, 4f, 5f))));
            result["Mesh_Skyscraper_B"] = SaveMesh("Mesh_Skyscraper_B", Combine(PartBox(Vector3.zero, new Vector3(8f, 13f, 8f)), PartBox(new Vector3(0f, 9f, 0f), new Vector3(5f, 7f, 5f))));
            result["Mesh_Skyscraper_C"] = SaveMesh("Mesh_Skyscraper_C", Combine(PartBox(Vector3.zero, new Vector3(6f, 10f, 6f)), PartBox(new Vector3(0f, 8f, 0f), new Vector3(3.5f, 6f, 3.5f))));
            result["Mesh_Warehouse"] = SaveMesh("Mesh_Warehouse", CreateWarehouse());
            result["Mesh_Crane"] = SaveMesh("Mesh_Crane", Combine(PartBox(new Vector3(0f, 3f, 0f), new Vector3(1.1f, 6f, 1.1f)), PartBox(new Vector3(0f, 6.4f, 2.8f), new Vector3(1.1f, 0.7f, 6.5f)), PartBox(new Vector3(0f, 5.2f, -2.1f), new Vector3(0.5f, 2.5f, 0.5f))));
            result["Mesh_Container"] = SaveMesh("Mesh_Container", PartBox(Vector3.zero, new Vector3(6f, 2.6f, 2.5f)));
            result["Mesh_House_Suburb"] = SaveMesh("Mesh_House_Suburb", CreateHouse());
            result["Mesh_Tree_LowPoly"] = SaveMesh("Mesh_Tree_LowPoly", Combine(PartBox(new Vector3(0f, 1.6f, 0f), new Vector3(0.45f, 3.2f, 0.45f)), PartCone(new Vector3(0f, 4.4f, 0f), 2.2f, 3.6f, 8)));
            result["Mesh_Road_Straight"] = SaveMesh("Mesh_Road_Straight", PartBox(Vector3.zero, new Vector3(8f, 0.12f, 30f)));
            result["Mesh_Road_Intersection"] = SaveMesh("Mesh_Road_Intersection", Combine(PartBox(Vector3.zero, new Vector3(30f, 0.12f, 8f)), PartBox(Vector3.zero, new Vector3(8f, 0.13f, 30f))));
            result["Mesh_Sidewalk"] = SaveMesh("Mesh_Sidewalk", PartBox(Vector3.zero, new Vector3(4f, 0.16f, 30f)));
            result["Mesh_Bridge_Deck"] = SaveMesh("Mesh_Bridge_Deck", PartBox(Vector3.zero, new Vector3(12f, 0.5f, 46f)));
            result["Mesh_Bridge_Pylon"] = SaveMesh("Mesh_Bridge_Pylon", Combine(PartBox(new Vector3(0f, 6f, 0f), new Vector3(2f, 12f, 2f)), PartBox(new Vector3(0f, 11f, 0f), new Vector3(14f, 1.2f, 1.2f))));
            result["Mesh_Island_Ground"] = SaveMesh("Mesh_Island_Ground", PartBox(Vector3.zero, new Vector3(90f, 0.8f, 90f)));
            result["Mesh_Water_Plane"] = SaveMesh("Mesh_Water_Plane", PartBox(Vector3.zero, new Vector3(180f, 0.25f, 180f)));
            result["Mesh_Marker_Ring"] = SaveMesh("Mesh_Marker_Ring", CreateTorus(1.7f, 0.22f, 12));
            result["Mesh_Marker_Arrow"] = SaveMesh("Mesh_Marker_Arrow", CreateArrow());
            return result;
        }

        private static Mesh SaveMesh(string name, Mesh mesh)
        {
            string path = MeshRoot + "/" + name + ".asset";
            Mesh old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (old != null) AssetDatabase.DeleteAsset(path);
            mesh.name = name;
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static Mesh SaveMesh(string name, MeshPart part)
        {
            return SaveMesh(name, Combine(part));
        }

        private struct MeshPart
        {
            public Vector3[] vertices;
            public int[] triangles;
            public MeshPart(Vector3[] v, int[] t) { vertices = v; triangles = t; }
        }

        private static MeshPart PartBox(Vector3 center, Vector3 size)
        {
            Vector3 h = size * 0.5f;
            Vector3[] v = {
                center + new Vector3(-h.x,-h.y,-h.z), center + new Vector3(h.x,-h.y,-h.z), center + new Vector3(h.x,-h.y,h.z), center + new Vector3(-h.x,-h.y,h.z),
                center + new Vector3(-h.x,h.y,-h.z), center + new Vector3(h.x,h.y,-h.z), center + new Vector3(h.x,h.y,h.z), center + new Vector3(-h.x,h.y,h.z)
            };
            int[] t = { 0,2,1, 0,3,2, 4,5,6, 4,6,7, 0,1,5, 0,5,4, 1,2,6, 1,6,5, 2,3,7, 2,7,6, 3,0,4, 3,4,7 };
            return new MeshPart(v, t);
        }

        private static MeshPart PartCone(Vector3 center, float radius, float height, int sides)
        {
            var v = new Vector3[sides + 1];
            var t = new int[sides * 3];
            v[0] = center + Vector3.up * height * 0.5f;
            for (int i = 0; i < sides; i++) v[i + 1] = center + new Vector3(Mathf.Cos(i * Mathf.PI * 2f / sides) * radius, -height * 0.5f, Mathf.Sin(i * Mathf.PI * 2f / sides) * radius);
            for (int i = 0; i < sides; i++) { t[i * 3] = 0; t[i * 3 + 1] = i + 1; t[i * 3 + 2] = (i + 1) % sides + 1; }
            return new MeshPart(v, t);
        }

        private static Mesh Combine(params MeshPart[] parts)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int p = 0; p < parts.Length; p++)
            {
                int offset = vertices.Count;
                vertices.AddRange(parts[p].vertices);
                for (int i = 0; i < parts[p].triangles.Length; i++) triangles.Add(parts[p].triangles[i] + offset);
            }
            Mesh mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh CreateWarehouse()
        {
            var parts = new List<MeshPart> { PartBox(new Vector3(0f, 3f, 0f), new Vector3(15f, 6f, 12f)) };
            Vector3[] v = { new Vector3(-7.5f,6f,-6f), new Vector3(7.5f,6f,-6f), new Vector3(0f,10f,-6f), new Vector3(-7.5f,6f,6f), new Vector3(7.5f,6f,6f), new Vector3(0f,10f,6f) };
            int[] t = { 0,1,2, 3,5,4, 0,2,5, 0,5,3, 1,4,5, 1,5,2 };
            parts.Add(new MeshPart(v, t));
            return Combine(parts.ToArray());
        }

        private static Mesh CreateHouse()
        {
            var basePart = PartBox(new Vector3(0f, 2f, 0f), new Vector3(7f, 4f, 6f));
            Vector3[] v = { new Vector3(-3.5f,4f,-3f), new Vector3(3.5f,4f,-3f), new Vector3(0f,7.5f,-3f), new Vector3(-3.5f,4f,3f), new Vector3(3.5f,4f,3f), new Vector3(0f,7.5f,3f) };
            int[] t = { 0,1,2, 3,5,4, 0,2,5, 0,5,3, 1,4,5, 1,5,2 };
            return Combine(basePart, new MeshPart(v, t));
        }

        private static Mesh CreateTorus(float major, float minor, int segments)
        {
            var v = new Vector3[segments * 4];
            var t = new int[segments * 4 * 6];
            for (int i = 0; i < segments; i++)
            {
                float a0 = i * Mathf.PI * 2f / segments;
                float a1 = (i + 1) * Mathf.PI * 2f / segments;
                for (int j = 0; j < 4; j++)
                {
                    float b = j * Mathf.PI * 2f / 4f;
                    float a = j < 2 ? a0 : a1;
                    int index = i * 4 + j;
                    v[index] = new Vector3(Mathf.Cos(a) * (major + Mathf.Cos(b) * minor), Mathf.Sin(b) * minor, Mathf.Sin(a) * (major + Mathf.Cos(b) * minor));
                }
                int o = i * 24;
                int n = i * 4;
                t[o++] = n; t[o++] = n + 1; t[o++] = n + 2; t[o++] = n + 2; t[o++] = n + 1; t[o++] = n + 3;
                int next = ((i + 1) % segments) * 4;
                t[o++] = n; t[o++] = next; t[o++] = n + 1; t[o++] = n + 1; t[o++] = next; t[o++] = next + 1;
                t[o++] = n + 1; t[o++] = next + 1; t[o++] = n + 3; t[o++] = n + 3; t[o++] = next + 1; t[o++] = next + 3;
                t[o++] = n + 3; t[o++] = next + 3; t[o++] = n + 2; t[o++] = n + 2; t[o++] = next + 3; t[o++] = next + 2;
            }
            Mesh mesh = new Mesh(); mesh.vertices = v; mesh.triangles = t; mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
        }

        private static Mesh CreateArrow()
        {
            Vector3[] v = { new Vector3(0f,0f,1.3f), new Vector3(-0.75f,0f,-0.55f), new Vector3(0f,0f,-0.15f), new Vector3(0.75f,0f,-0.55f), new Vector3(0f,0.35f,0.15f) };
            int[] t = { 0,1,2, 0,2,3, 1,4,2, 2,4,3, 0,4,1, 0,3,4 };
            Mesh mesh = new Mesh(); mesh.vertices = v; mesh.triangles = t; mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
        }

        private static Dictionary<string, GameObject> CreateCityPrefabs(Dictionary<string, Mesh> meshes, Dictionary<string, Material> materials)
        {
            var result = new Dictionary<string, GameObject>();
            AddCityPrefab(result, "PF_Skyscraper_A", meshes["Mesh_Skyscraper_A"], materials["M_City_Concrete"]);
            AddCityPrefab(result, "PF_Skyscraper_B", meshes["Mesh_Skyscraper_B"], materials["M_City_Glass"]);
            AddCityPrefab(result, "PF_Skyscraper_C", meshes["Mesh_Skyscraper_C"], materials["M_City_Brick"]);
            AddCityPrefab(result, "PF_Warehouse", meshes["Mesh_Warehouse"], materials["M_City_Concrete"]);
            AddCityPrefab(result, "PF_Crane", meshes["Mesh_Crane"], materials["M_City_Metal"]);
            AddCityPrefab(result, "PF_Container", meshes["Mesh_Container"], materials["M_City_Brick"]);
            AddCityPrefab(result, "PF_House_Suburb", meshes["Mesh_House_Suburb"], materials["M_City_Brick"]);
            AddCityPrefab(result, "PF_Tree_LowPoly", meshes["Mesh_Tree_LowPoly"], materials["M_City_Grass"]);
            AddCityPrefab(result, "PF_Road_Straight", meshes["Mesh_Road_Straight"], materials["M_City_Asphalt"]);
            AddCityPrefab(result, "PF_Road_Intersection", meshes["Mesh_Road_Intersection"], materials["M_City_Asphalt"]);
            AddCityPrefab(result, "PF_Sidewalk", meshes["Mesh_Sidewalk"], materials["M_City_Sidewalk"]);
            AddCityPrefab(result, "PF_Bridge_Deck", meshes["Mesh_Bridge_Deck"], materials["M_City_Asphalt"]);
            AddCityPrefab(result, "PF_Bridge_Pylon", meshes["Mesh_Bridge_Pylon"], materials["M_City_Metal"]);
            AddCityPrefab(result, "PF_Island_Ground", meshes["Mesh_Island_Ground"], materials["M_City_Grass"]);
            AddCityPrefab(result, "PF_Water_Plane", meshes["Mesh_Water_Plane"], materials["M_City_Water"]);
            return result;
        }

        private static void AddCityPrefab(Dictionary<string, GameObject> result, string name, Mesh mesh, Material material)
        {
            string path = CityPrefabRoot + "/" + name + ".prefab";
            GameObject old = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (old != null) AssetDatabase.DeleteAsset(path);
            GameObject root = new GameObject(name);
            MeshFilter filter = root.AddComponent<MeshFilter>(); filter.sharedMesh = mesh;
            MeshRenderer renderer = root.AddComponent<MeshRenderer>(); renderer.sharedMaterial = material; renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; renderer.receiveShadows = true;
            root.isStatic = true;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            result[name] = prefab;
        }

        private static GameObject CreateMarkerPrefab(Dictionary<string, Mesh> meshes, Dictionary<string, Material> materials, int markerLayer)
        {
            string path = MarkerPrefabRoot + "/MissionMarker.prefab";
            GameObject old = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (old != null) AssetDatabase.DeleteAsset(path);
            GameObject root = new GameObject("MissionMarker"); root.layer = markerLayer;
            SphereCollider collider = root.AddComponent<SphereCollider>(); collider.radius = 3f; collider.isTrigger = true;
            GameObject ring = new GameObject("Ring"); ring.transform.SetParent(root.transform, false); ring.transform.localPosition = new Vector3(0f, 0.12f, 0f);
            MeshFilter ringFilter = ring.AddComponent<MeshFilter>(); ringFilter.sharedMesh = meshes["Mesh_Marker_Ring"];
            MeshRenderer ringRenderer = ring.AddComponent<MeshRenderer>(); ringRenderer.sharedMaterial = materials["M_Marker_Glow"]; ringRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; ringRenderer.receiveShadows = false;
            GameObject arrow = new GameObject("Arrow"); arrow.transform.SetParent(root.transform, false); arrow.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            MeshFilter arrowFilter = arrow.AddComponent<MeshFilter>(); arrowFilter.sharedMesh = meshes["Mesh_Marker_Arrow"];
            MeshRenderer arrowRenderer = arrow.AddComponent<MeshRenderer>(); arrowRenderer.sharedMaterial = materials["M_Marker_Glow"]; arrowRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; arrowRenderer.receiveShadows = false;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static void ClearScene(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = roots.Length - 1; i >= 0; i--) UnityEngine.Object.DestroyImmediate(roots[i]);
        }

        private static void BuildScene(Scene scene, Dictionary<string, GameObject> prefabs, GameObject markerPrefab, Dictionary<string, Material> materials, int markerLayer)
        {
            GameObject environment = new GameObject("--- ENVIRONMENT ---");
            GameObject water = Instantiate(prefabs["PF_Water_Plane"], environment.transform, "Water", new Vector3(0f, -0.5f, 0f), new Vector3(1f, 1f, 1f));
            GameObject mainIsland = Instantiate(prefabs["PF_Island_Ground"], environment.transform, "Island_Main", new Vector3(0f, 0f, 0f), new Vector3(1f, 1f, 0.82f));
            GameObject portIsland = Instantiate(prefabs["PF_Island_Ground"], environment.transform, "Island_Port", new Vector3(0f, 0f, 66f), new Vector3(0.68f, 1f, 0.48f));
            GameObject downtown = new GameObject("District_Downtown"); downtown.transform.SetParent(environment.transform);
            GameObject industrial = new GameObject("District_Industrial_Port"); industrial.transform.SetParent(environment.transform);
            GameObject park = new GameObject("District_Park_Suburbs"); park.transform.SetParent(environment.transform);
            GameObject bridge = new GameObject("Bridge_Main"); bridge.transform.SetParent(environment.transform);
            GameObject roads = new GameObject("Roads"); roads.transform.SetParent(environment.transform);

            string[] towers = { "PF_Skyscraper_A", "PF_Skyscraper_B", "PF_Skyscraper_C" };
            int towerIndex = 0;
            for (int x = -1; x <= 1; x++) for (int z = -1; z <= 1; z++)
            {
                Vector3 block = new Vector3(x * 20f, 0f, z * 20f);
                for (int j = 0; j < 2; j++)
                    Instantiate(prefabs[towers[(towerIndex++) % towers.Length]], downtown.transform, towers[towerIndex % towers.Length], block + new Vector3(j == 0 ? -4f : 4f, 0f, j == 0 ? -3f : 3f), Vector3.one);
            }
            for (int i = -1; i <= 1; i++)
            {
                Instantiate(prefabs["PF_Warehouse"], industrial.transform, "Warehouse_" + i, new Vector3(i * 18f, 0f, 62f), Vector3.one);
                Instantiate(prefabs["PF_Crane"], industrial.transform, "Crane_" + i, new Vector3(i * 20f, 0f, 72f), Vector3.one);
                for (int c = 0; c < 2; c++) Instantiate(prefabs["PF_Container"], industrial.transform, "Container_" + i + "_" + c, new Vector3(i * 18f + c * 7f - 3.5f, 1.4f, 52f), Vector3.one);
            }
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI * 2f / 6f;
                Vector3 p = new Vector3(Mathf.Cos(a) * 29f, 0f, -28f + Mathf.Sin(a) * 15f);
                Instantiate(prefabs["PF_Tree_LowPoly"], park.transform, "Tree_" + i, p, Vector3.one);
            }
            for (int i = 0; i < 4; i++) Instantiate(prefabs["PF_House_Suburb"], park.transform, "House_" + i, new Vector3(-27f + i * 18f, 0f, -28f), Vector3.one);

            Instantiate(prefabs["PF_Bridge_Deck"], bridge.transform, "Bridge_Deck", new Vector3(0f, 2f, 38f), new Vector3(1f, 1f, 1f));
            Instantiate(prefabs["PF_Bridge_Pylon"], bridge.transform, "Bridge_Pylon_A", new Vector3(-7f, 0f, 32f), Vector3.one);
            Instantiate(prefabs["PF_Bridge_Pylon"], bridge.transform, "Bridge_Pylon_B", new Vector3(7f, 0f, 52f), Vector3.one);
            for (int i = -1; i <= 1; i++)
            {
                Instantiate(prefabs["PF_Road_Straight"], roads.transform, "Road_NS_" + i, new Vector3(i * 20f, 0.55f, 0f), Vector3.one);
                GameObject road = Instantiate(prefabs["PF_Road_Straight"], roads.transform, "Road_EW_" + i, new Vector3(0f, 0.55f, i * 20f), Quaternion.Euler(0f, 90f, 0f), Vector3.one);
                Instantiate(prefabs["PF_Sidewalk"], roads.transform, "Sidewalk_A_" + i, new Vector3(i * 20f - 6f, 0.7f, 0f), Vector3.one);
                Instantiate(prefabs["PF_Sidewalk"], roads.transform, "Sidewalk_B_" + i, new Vector3(0f, 0.7f, i * 20f - 6f), Quaternion.Euler(0f, 90f, 0f), Vector3.one);
            }
            Instantiate(prefabs["PF_Road_Intersection"], roads.transform, "Road_Central_Intersection", new Vector3(0f, 0.58f, 0f), Vector3.one);
            SetStaticRecursive(environment);

            GameObject markers = new GameObject("--- MARKERS ---");
            CreateMarkerInstance(markerPrefab, markers.transform, "Marker_Port", new Vector3(0f, 2f, 62f), markerLayer);
            CreateMarkerInstance(markerPrefab, markers.transform, "Marker_Downtown", new Vector3(0f, 2f, 0f), markerLayer);
            CreateMarkerInstance(markerPrefab, markers.transform, "Marker_Park", new Vector3(0f, 2f, -28f), markerLayer);
            CreateMarkerInstance(markerPrefab, markers.transform, "Marker_Bridge", new Vector3(0f, 3f, 38f), markerLayer);

            GameObject bounds = new GameObject("CityBounds"); bounds.layer = 2; BoxCollider boundsCollider = bounds.AddComponent<BoxCollider>(); boundsCollider.isTrigger = true; boundsCollider.size = new Vector3(150f, 30f, 150f); bounds.transform.position = new Vector3(0f, 5f, 20f);
            GameObject cameraObject = new GameObject("Main Camera"); Camera camera = cameraObject.AddComponent<Camera>(); camera.orthographic = true; camera.orthographicSize = 35f; camera.nearClipPlane = 0.1f; camera.farClipPlane = 280f; cameraObject.transform.position = new Vector3(-42f, 52f, -42f); cameraObject.transform.rotation = Quaternion.Euler(45f, 45f, 0f); cameraObject.tag = "MainCamera";
            GameObject lightObject = new GameObject("Directional Light"); Light light = lightObject.AddComponent<Light>(); light.type = LightType.Directional; light.color = new Color(1f, 0.82f, 0.62f); light.intensity = 1.1f; light.shadows = LightShadows.Hard; light.shadowStrength = 0.75f; light.shadowBias = 0.05f; lightObject.transform.rotation = Quaternion.Euler(38f, -28f, 0f); lightObject.isStatic = true;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(0.24f, 0.29f, 0.38f); RenderSettings.ambientEquatorColor = new Color(0.38f, 0.39f, 0.36f); RenderSettings.ambientGroundColor = new Color(0.08f, 0.09f, 0.10f); RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 120f; RenderSettings.fogEndDistance = 260f;

            GameObject eventSystem = new GameObject("EventSystem"); eventSystem.AddComponent<EventSystem>(); eventSystem.AddComponent<InputSystemUIInputModule>();
            BuildCanvas();
        }

        private static GameObject Instantiate(GameObject prefab, Transform parent, string name, Vector3 position, Vector3 scale)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab); go.name = name; go.transform.SetParent(parent, false); go.transform.position = position; go.transform.localScale = scale; return go;
        }

        private static GameObject Instantiate(GameObject prefab, Transform parent, string name, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            GameObject go = Instantiate(prefab, parent, name, position, scale); go.transform.rotation = rotation; return go;
        }

        private static void SetStaticRecursive(GameObject root)
        {
            root.isStatic = true;
            foreach (Transform child in root.transform) SetStaticRecursive(child.gameObject);
        }

        private static void CreateMarkerInstance(GameObject prefab, Transform parent, string name, Vector3 position, int layer)
        {
            GameObject go = Instantiate(prefab, parent, name, position, Vector3.one); go.layer = layer; go.isStatic = false;
            foreach (Transform child in go.transform) child.gameObject.isStatic = false;
        }

        private static void BuildCanvas()
        {
            GameObject canvasObject = new GameObject("UI_WorldMap"); Canvas canvas = canvasObject.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1080f, 1920f); scaler.matchWidthOrHeight = 0.5f; canvasObject.AddComponent<GraphicRaycaster>();
            GameObject safe = new GameObject("SafeAreaRoot"); safe.transform.SetParent(canvasObject.transform, false); RectTransform safeRect = safe.AddComponent<RectTransform>(); safeRect.anchorMin = Vector2.zero; safeRect.anchorMax = Vector2.one; safeRect.offsetMin = Vector2.zero; safeRect.offsetMax = Vector2.zero;
            GameObject back = CreateButton("Btn_BackToMenu", "MENU", safe.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(140f, -75f), new Vector2(240f, 80f), new Color(0.06f, 0.08f, 0.1f, 0.9f));
            GameObject panel = new GameObject("MissionPanel"); panel.transform.SetParent(safe.transform, false); RectTransform panelRect = panel.AddComponent<RectTransform>(); panelRect.anchorMin = new Vector2(0.5f, 0f); panelRect.anchorMax = new Vector2(0.5f, 0f); panelRect.pivot = new Vector2(0.5f, 0f); panelRect.anchoredPosition = new Vector2(0f, 70f); panelRect.sizeDelta = new Vector2(760f, 310f); Image panelImage = panel.AddComponent<Image>(); panelImage.color = new Color(0.035f, 0.05f, 0.07f, 0.95f);
            CreateText("Txt_StageName", "ETAP", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(650f, 50f), 32, Color.white, TextAnchor.MiddleCenter);
            CreateText("Txt_District", "Dzielnica", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -100f), new Vector2(650f, 38f), 22, new Color(0.7f, 0.78f, 0.82f), TextAnchor.MiddleCenter);
            CreateText("Txt_Difficulty", "Trudność", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(650f, 38f), 22, new Color(1f, 0.7f, 0.3f), TextAnchor.MiddleCenter);
            CreateButton("Btn_StartRun", "START BIEGU", panel.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-120f, 35f), new Vector2(230f, 58f), new Color(0.75f, 0.28f, 0.08f, 1f));
            CreateButton("Btn_Close", "X", panel.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-35f, -35f), new Vector2(48f, 48f), new Color(0.18f, 0.2f, 0.22f, 1f));
            panel.SetActive(false);
        }

        private static GameObject CreateText(string name, string value, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize, Color color, TextAnchor alignment)
        {
            GameObject go = new GameObject(name); go.transform.SetParent(parent, false); RectTransform rect = go.AddComponent<RectTransform>(); rect.anchorMin = anchorMin; rect.anchorMax = anchorMax; rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = size; Text text = go.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.text = value; text.fontSize = fontSize; text.color = color; text.alignment = alignment; text.raycastTarget = false; return go;
        }

        private static GameObject CreateButton(string name, string label, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name); go.transform.SetParent(parent, false); RectTransform rect = go.AddComponent<RectTransform>(); rect.anchorMin = anchorMin; rect.anchorMax = anchorMax; rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = size; Image image = go.AddComponent<Image>(); image.color = color; Button button = go.AddComponent<Button>(); button.targetGraphic = image; CreateText("Text", label, go.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 24, Color.white, TextAnchor.MiddleCenter); return go;
        }
    }
}
