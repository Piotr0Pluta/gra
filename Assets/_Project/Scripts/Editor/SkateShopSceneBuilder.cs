#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Game.Editor
{
    // Buduje prefab PF_SkaterBoy oraz scene SkateShop.unity z zapisanych assetow (meshe/materialy).
    // Kolejnosc: materialy -> meshe -> prefab -> scena. Uruchomienie: menu Game/SkateShop/Build All.
    public static class SkateShopSceneBuilder
    {
        private const string PrefabPath = SkateShopPaths.Prefabs + "/PF_SkaterBoy.prefab";

        [MenuItem("Game/SkateShop/Build All")]
        public static void BuildAll()
        {
            if (EditorApplication.isPlaying || EditorApplication.isCompiling)
            {
                Debug.LogError("SkateShopSceneBuilder: edytor w Play Mode lub kompiluje, przerwano.");
                return;
            }
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (s.isDirty && s.path != SkateShopPaths.Scene)
                {
                    Debug.LogError("SkateShopSceneBuilder: niezapisana scena " + s.name + ", przerwano.");
                    return;
                }
            }

            SkateShopMaterialBuilder.BuildAll();
            SkateShopMeshGenerator.GenerateAll();
            BuildPrefab();
            BuildScene();
        }

        [MenuItem("Game/SkateShop/Build Prefab")]
        public static void BuildPrefab()
        {
            SkateShopPaths.EnsureFolder(SkateShopPaths.Prefabs);
            Mesh capsule = LoadMesh("Mesh_Char_Capsule");
            Mesh sphere = LoadMesh("Mesh_Char_Sphere");
            Material skin = LoadMat("M_Char_Skin");
            Material hair = LoadMat("M_Char_Hair");
            Material shirt = LoadMat("M_Outfit_Basic_Shirt");
            Material pants = LoadMat("M_Outfit_Basic_Pants");
            Material shoes = LoadMat("M_Outfit_Basic_Shoes");

            GameObject prefabRoot = new GameObject("PF_SkaterBoy");

            // Deska pod stopami (os dluga = X, kola na y=0).
            Transform boardSlot = Joint("BoardSlot", prefabRoot.transform, Vector3.zero);
            AddRenderer(boardSlot.gameObject, LoadMesh("Mesh_Board_Standard"), LoadMat("M_Board_Garage"), true);

            // Szkielet jak w CharacterBuilder. Root tak, aby podeszwy staly na decku (y=0.085),
            // a srodek buta lezal nad srodkiem decka (przesuniecie -0.055 w Z).
            Transform root = Joint("Root", prefabRoot.transform, new Vector3(0f, 1.1475f, -0.055f));
            Capsule(root, "Outfit_Pants_Pelvis", capsule, pants, new Vector3(0f, -0.02f, 0f), 0.16f, 0.20f);

            Transform torso = Joint("Torso", root, new Vector3(0f, 0.08f, 0f));
            Capsule(torso, "Outfit_Shirt_Chest", capsule, shirt, new Vector3(0f, 0.24f, 0.01f), 0.17f, 0.46f);

            Transform head = Joint("Head", torso, new Vector3(0f, 0.52f, 0f));
            Sphere(head, "Skull", sphere, skin, new Vector3(0f, 0.10f, 0.01f), 0.115f);
            Sphere(head, "Hair", sphere, hair, new Vector3(0f, 0.175f, -0.015f), 0.105f);
            Capsule(head, "Neck", capsule, skin, new Vector3(0f, -0.02f, 0f), 0.05f, 0.08f);

            // Slot czapki: srodek czaszki; czapki sa modelowane w tym ukladzie.
            Transform hatSlot = Joint("HatSlot", head, new Vector3(0f, 0.10f, 0.01f));
            AddRenderer(hatSlot.gameObject, LoadMesh("Mesh_Hat_Beanie"), LoadMat("M_Hat_Beanie"), true);

            CreateLeg(root, "L", 0.11f, 6f, capsule, pants, skin, shoes);
            CreateLeg(root, "R", -0.11f, -6f, capsule, pants, skin, shoes);
            CreateArm(torso, "L", 0.23f, 12f, capsule, sphere, shirt, skin);
            CreateArm(torso, "R", -0.23f, -12f, capsule, sphere, shirt, skin);

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PrefabPath);
            Object.DestroyImmediate(prefabRoot);
            AssetDatabase.SaveAssets();
            Debug.Log("SkateShopSceneBuilder: prefab zapisany: " + PrefabPath);
        }

        [MenuItem("Game/SkateShop/Build Scene")]
        public static void BuildScene()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null)
            {
                Debug.LogError("SkateShopSceneBuilder: brak prefabu " + PrefabPath);
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Transform environment = Group("Environment");
            Transform character = Group("Character");
            Transform cameraRig = Group("CameraRig");
            Transform lighting = Group("Lighting");
            Group("UI");
            Group("Systems");

            // Otoczenie. Podloga siega do osi sciany (z=4), sciana stoi z tylu sceny.
            Material wood = LoadMat("M_Shop_Wood");
            Material woodDark = LoadMat("M_Shop_WoodDark");
            Material concrete = LoadMat("M_Shop_Concrete");
            Material metal = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/City/M_City_Metal.mat");
            if (metal == null)
            {
                metal = concrete;
            }

            Prop(environment, "Floor", "Mesh_Shop_Floor", wood, new Vector3(0f, 0f, -2f), Vector3.zero);
            Prop(environment, "BackWall", "Mesh_Shop_Wall", woodDark, new Vector3(0f, 0f, 4f), Vector3.zero);
            Prop(environment, "QuarterPipe", "Mesh_QuarterPipe", concrete, new Vector3(-3.2f, 0f, 1.7f), Vector3.zero);
            Prop(environment, "DeckRack", "Mesh_DeckRack", woodDark, new Vector3(3.2f, 0f, 3.65f), Vector3.zero);
            Prop(environment, "Counter", "Mesh_Counter", wood, new Vector3(5.2f, 0f, 1.8f), Vector3.zero);
            Prop(environment, "Podium", "Mesh_Podium", metal, Vector3.zero, Vector3.zero);
            Prop(environment, "GraffitiPanel", "Mesh_Shop_GraffitiPanel", LoadMat("M_Shop_Graffiti"),
                new Vector3(-2.8f, 2.7f, 3.83f), Vector3.zero);
            Prop(environment, "NeonSign_Pink", "Mesh_Shop_NeonSign", LoadMat("M_Shop_NeonPink"),
                new Vector3(0.3f, 3.3f, 3.82f), new Vector3(0f, 0f, 4f));
            Prop(environment, "NeonSign_Green", "Mesh_Shop_NeonSign", LoadMat("M_Shop_NeonGreen"),
                new Vector3(2.4f, 2.6f, 3.82f), new Vector3(0f, 0f, -6f));

            // Postac na podescie (gorna powierzchnia podestu y=0.2), twarza 3/4 do kamery.
            GameObject skater = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            skater.name = "PF_SkaterBoy";
            skater.transform.SetParent(character, false);
            skater.transform.localPosition = new Vector3(0f, 0.2f, 0f);
            skater.transform.localRotation = Quaternion.Euler(0f, 160f, 0f);

            // Kamera: FOV 40, postac w srodku lewych 2/3 ekranu (16:9): przesuniecie X o ~1 m,
            // kierunek patrzenia rownolegly do osi Z.
            GameObject camGo = new GameObject("MainCamera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(cameraRig, false);
            camGo.transform.localPosition = new Vector3(0.99f, 1.35f, -4.6f);
            camGo.transform.localRotation = Quaternion.Euler(2f, 0f, 0f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 40f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 60f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.05f, 0.14f);
            camGo.AddComponent<AudioListener>();
            AddByTypeName(camGo, "UnityEngine.Rendering.Universal.UniversalAdditionalCameraData");

            // Jedno swiatlo kierunkowe, cienie tylko od postaci (otoczenie nie rzuca cieni).
            GameObject lightGo = new GameObject("Directional Light");
            lightGo.transform.SetParent(lighting, false);
            lightGo.transform.localRotation = Quaternion.Euler(40f, -25f, 0f);
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1.0f, 0.95f, 0.85f);
            light.intensity = 1.1f;
            light.shadows = LightShadows.Hard;
            AddByTypeName(lightGo, "UnityEngine.Rendering.Universal.UniversalAdditionalLightData");

            // Ambient Gradient (Trilight), bez skyboxa.
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.45f, 0.40f, 0.65f);
            RenderSettings.ambientEquatorColor = new Color(0.35f, 0.30f, 0.45f);
            RenderSettings.ambientGroundColor = new Color(0.15f, 0.12f, 0.20f);
            RenderSettings.fog = false;

            SkateShopPaths.EnsureFolder("Assets/_Project/Scenes");
            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene, SkateShopPaths.Scene);
            Debug.Log("SkateShopSceneBuilder: scena " + SkateShopPaths.Scene + " zapisana=" + saved);
        }

        // ----------------------------------------------------------------- helpery

        private static Mesh LoadMesh(string name)
        {
            Mesh m = AssetDatabase.LoadAssetAtPath<Mesh>(SkateShopPaths.Meshes + "/" + name + ".asset");
            if (m == null)
            {
                Debug.LogError("SkateShopSceneBuilder: brak mesha " + name);
            }
            return m;
        }

        private static Material LoadMat(string name)
        {
            Material m = AssetDatabase.LoadAssetAtPath<Material>(SkateShopPaths.Materials + "/" + name + ".mat");
            if (m == null)
            {
                Debug.LogError("SkateShopSceneBuilder: brak materialu " + name);
            }
            return m;
        }

        private static Transform Group(string name)
        {
            return new GameObject(name).transform;
        }

        private static void Prop(Transform parent, string name, string meshName, Material material,
            Vector3 position, Vector3 euler)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(euler);
            AddRenderer(go, LoadMesh(meshName), material, false);
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        }

        private static MeshRenderer AddRenderer(GameObject go, Mesh mesh, Material material, bool castShadows)
        {
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            r.receiveShadows = true;
            r.lightProbeUsage = LightProbeUsage.Off;
            r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return r;
        }

        private static void AddByTypeName(GameObject go, string typeName)
        {
            System.Type t = System.Type.GetType(typeName + ", Unity.RenderPipelines.Universal.Runtime");
            if (t != null && go.GetComponent(t) == null)
            {
                go.AddComponent(t);
            }
        }

        private static Transform Joint(string name, Transform parent, Vector3 localPosition)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            return go.transform;
        }

        private static void Capsule(Transform joint, string name, Mesh mesh, Material material,
            Vector3 center, float radius, float length)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(joint, false);
            go.transform.localPosition = center;
            go.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);
            AddRenderer(go, mesh, material, true);
        }

        private static void CapsuleAlongZ(Transform joint, string name, Mesh mesh, Material material,
            Vector3 center, float radius, float length)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(joint, false);
            go.transform.localPosition = center;
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);
            AddRenderer(go, mesh, material, true);
        }

        private static void Sphere(Transform joint, string name, Mesh mesh, Material material,
            Vector3 center, float radius)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(joint, false);
            go.transform.localPosition = center;
            go.transform.localScale = Vector3.one * (radius * 2f);
            AddRenderer(go, mesh, material, true);
        }

        // splayDeg: odchylenie uda na boki; stopa dostaje przeciwna rotacje, zeby podeszwa byla plaska.
        private static void CreateLeg(Transform root, string side, float offsetX, float splayDeg,
            Mesh capsule, Material pants, Material skin, Material shoes)
        {
            Transform hip = Joint("Thigh" + side, root, new Vector3(offsetX, -0.10f, 0f));
            hip.localRotation = Quaternion.Euler(0f, 0f, splayDeg);
            Capsule(hip, "Outfit_Pants_ThighBody" + side, capsule, pants, new Vector3(0f, -0.22f, 0f), 0.075f, 0.44f);
            Capsule(hip, "ThighSkin" + side, capsule, skin, new Vector3(0f, -0.40f, 0f), 0.068f, 0.14f);

            Transform knee = Joint("Shin" + side, hip, new Vector3(0f, -0.44f, 0f));
            Capsule(knee, "ShinBody" + side, capsule, skin, new Vector3(0f, -0.21f, 0f), 0.062f, 0.42f);

            Transform foot = Joint("Foot" + side, knee, new Vector3(0f, -0.42f, 0f));
            foot.localRotation = Quaternion.Euler(0f, 0f, -splayDeg);
            CapsuleAlongZ(foot, "Outfit_Shoes_BootBody" + side, capsule, shoes, new Vector3(0f, -0.045f, 0.055f), 0.062f, 0.27f);
        }

        private static void CreateArm(Transform torso, string side, float offsetX, float spreadDeg,
            Mesh capsule, Mesh sphere, Material shirt, Material skin)
        {
            Transform shoulder = Joint("UpperArm" + side, torso, new Vector3(offsetX, 0.46f, 0f));
            shoulder.localRotation = Quaternion.Euler(0f, 0f, spreadDeg);
            Capsule(shoulder, "Outfit_Shirt_UpperArmBody" + side, capsule, shirt, new Vector3(0f, -0.16f, 0f), 0.058f, 0.32f);

            Transform elbow = Joint("Forearm" + side, shoulder, new Vector3(0f, -0.32f, 0f));
            elbow.localRotation = Quaternion.Euler(-25f, 0f, 0f);
            Capsule(elbow, "ForearmBody" + side, capsule, skin, new Vector3(0f, -0.15f, 0f), 0.050f, 0.30f);
            Sphere(elbow, "Hand" + side, sphere, skin, new Vector3(0f, -0.32f, 0f), 0.055f);
        }
    }
}
#endif
