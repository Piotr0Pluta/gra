#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    // Generuje proceduralne cialo skatera: Mesh_SkaterBody (loft eliptycznych przekrojow,
    // krzywe promieni Catmull-Rom, wagi do 2 kosci, UV na komorki palety) oraz PF_SkaterBody
    // z hierarchia kosci z CharacterModel.BoneNames. Nie uzywa GameObject.CreatePrimitive.
    public static class SkaterBodyMeshGenerator
    {
        private const string MeshPath = "Assets/_Project/Modules/PowerUpSkills/Art/Meshes/Mesh_SkaterBody.asset";
        private const string PrefabPath = "Assets/_Project/Modules/PowerUpSkills/Prefabs/Player/PF_SkaterBody.prefab";
        private const int TriLimit = 7500;
        private const int VertLimit = 4500;

        // Indeksy komorek palety Tex_CharPalette (siatka 4x4, indeks = wiersz * 4 + kolumna).
        private const int CellSkin = 0;
        private const int CellHair = 2;
        private const int CellIris = 3;
        private const int CellSclera = 4;
        private const int CellHoodie = 5;
        private const int CellCuff = 6;
        private const int CellJeans = 7;
        private const int CellBoot = 9;

        [MenuItem("Tools/PowerUpSkills/Generate Skater Body")]
        public static void Generate()
        {
            string[] names = CharacterModel.BoneNames;
            Vector3[] rest = new Vector3[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                rest[i] = RestPosition(names[i]);
            }

            SkaterMeshBuilder b = new SkaterMeshBuilder(names);
            BuildParts(b);

            int tris = b.Tris.Count / 3;
            int verts = b.Verts.Count;
            if (tris > TriLimit)
            {
                Debug.LogError("[SkaterBodyMeshGenerator] Przekroczony limit tris: " + tris + " > " + TriLimit);
            }
            if (verts > VertLimit)
            {
                Debug.LogError("[SkaterBodyMeshGenerator] Przekroczony limit vertow: " + verts + " > " + VertLimit);
            }

            Mesh mesh = SaveMesh(b, rest);
            SavePrefab(names, rest, mesh);
            Debug.Log("[SkaterBodyMeshGenerator] Mesh_SkaterBody: tris=" + tris + ", verts=" + verts +
                      ", kosci=" + names.Length + ". Prefab: " + PrefabPath);
        }

        private static void BuildParts(SkaterMeshBuilder b)
        {
            int head = b.Bone("Head");
            int neck = b.Bone("Neck");
            int hips = b.Bone("Hips");
            int spine = b.Bone("Spine");
            int chest = b.Bone("Chest");

            // Glowa: sfera 24x16 z deformacja twarzy (zuchwa, nos, luk brwiowy, oczodoly, usta).
            b.Ellipsoid(new Vector3(0f, 1.635f, 0f), new Vector3(0.0775f, 0.115f, 0.10f),
                24, 16, 0f, Mathf.PI, 0f, SkaterMeshBuilder.TwoPi, head, b.Cell(CellSkin),
                SkaterMeshBuilder.ModeFace, 0f);

            // Wlosy: gorna polkula +16 mm z kepkami (tufty), linia wlosow nad oczami.
            b.Ellipsoid(new Vector3(0f, 1.635f, 0f), new Vector3(0.0775f, 0.115f, 0.10f),
                24, 8, 0f, Mathf.PI * 0.44f, 0f, SkaterMeshBuilder.TwoPi, head, b.Cell(CellHair),
                SkaterMeshBuilder.ModeHair, 0.016f);

            // Oczy: bialko i teczowka spłaszczone, osadzone w gleb powierzchni twarzy.
            for (int side = 0; side < 2; side++)
            {
                float sx = side == 0 ? -1f : 1f;
                b.Ellipsoid(new Vector3(sx * 0.032f, 1.655f, 0.084f), new Vector3(0.0135f, 0.0095f, 0.0035f),
                    8, 6, 0f, Mathf.PI, 0f, SkaterMeshBuilder.TwoPi, head, b.Cell(CellSclera),
                    SkaterMeshBuilder.ModePlain, 0f);
                b.Ellipsoid(new Vector3(sx * 0.032f, 1.655f, 0.0865f), new Vector3(0.0065f, 0.0065f, 0.0025f),
                    8, 6, 0f, Mathf.PI, 0f, SkaterMeshBuilder.TwoPi, head, b.Cell(CellIris),
                    SkaterMeshBuilder.ModePlain, 0f);

                // Uszy: splaszczone powloki.
                b.Ellipsoid(new Vector3(sx * 0.0775f, 1.63f, -0.005f), new Vector3(0.010f, 0.025f, 0.016f),
                    6, 4, 0f, Mathf.PI, 0f, SkaterMeshBuilder.TwoPi, head, b.Cell(CellSkin),
                    SkaterMeshBuilder.ModePlain, 0f);
            }

            // Kaptur zlozony na karku: polowa elipsoidy z tylu glowy.
            b.Ellipsoid(new Vector3(0f, 1.52f, -0.02f), new Vector3(0.105f, 0.10f, 0.09f),
                12, 8, Mathf.PI * 0.2f, Mathf.PI * 0.85f, Mathf.PI, SkaterMeshBuilder.TwoPi, neck,
                b.Cell(CellHoodie), SkaterMeshBuilder.ModePlain, 0f);

            // Szyja.
            b.Tube(
                new Vector3[] { new Vector3(0f, 1.46f, 0f), new Vector3(0f, 1.60f, 0f) },
                new int[] { neck, head }, 0.03f,
                new Vector3[] { new Vector3(0f, 0.055f, 0.058f), new Vector3(1f, 0.050f, 0.052f) },
                12, 0.03f, b.Cell(CellSkin));

            // Bluza: tors od biodra do szyi, promienie z tabeli §1.3 (+12 mm).
            b.Tube(
                new Vector3[]
                {
                    new Vector3(0f, 0.95f, 0f),
                    new Vector3(0f, 1.06f, 0f),
                    new Vector3(0f, 1.25f, 0f),
                    new Vector3(0f, 1.46f, 0f)
                },
                new int[] { hips, spine, chest, neck }, 0.10f,
                new Vector3[]
                {
                    new Vector3(0.000f, 0.185f, 0.132f),
                    new Vector3(0.216f, 0.157f, 0.107f),
                    new Vector3(0.588f, 0.172f, 0.122f),
                    new Vector3(0.882f, 0.200f, 0.117f),
                    new Vector3(1.000f, 0.085f, 0.085f)
                },
                16, 0.03f, b.Cell(CellHoodie));

            for (int side = 0; side < 2; side++)
            {
                float sx = side == 0 ? -1f : 1f;
                string sfx = side == 0 ? "L" : "R";
                int upperArm = b.Bone("UpperArm" + sfx);
                int forearm = b.Bone("Forearm" + sfx);
                int hand = b.Bone("Hand" + sfx);
                int thigh = b.Bone("Thigh" + sfx);
                int shin = b.Bone("Shin" + sfx);
                int foot = b.Bone("Foot" + sfx);
                int toe = b.Bone("Toe" + sfx);

                // Rekaw bluzy (raglan uproszczony do tuby): bark -> lokiec -> nadgarstek.
                b.Tube(
                    new Vector3[]
                    {
                        new Vector3(sx * 0.19f, 1.43f, 0f),
                        new Vector3(sx * 0.19f, 1.14f, 0f),
                        new Vector3(sx * 0.19f, 0.88f, 0f)
                    },
                    new int[] { upperArm, forearm, hand }, 0.05f,
                    new Vector3[]
                    {
                        new Vector3(0.000f, 0.057f, 0.057f),
                        new Vector3(0.264f, 0.053f, 0.053f),
                        new Vector3(0.527f, 0.051f, 0.051f),
                        new Vector3(0.764f, 0.046f, 0.046f),
                        new Vector3(1.000f, 0.040f, 0.040f)
                    },
                    12, 0.03f, b.Cell(CellHoodie));

                // Dlon: tuba od nadgarstka do konca palcow, plus kciuk.
                b.Tube(
                    new Vector3[] { new Vector3(sx * 0.19f, 0.88f, 0f), new Vector3(sx * 0.19f, 0.70f, 0f) },
                    new int[] { hand, hand }, 0f,
                    new Vector3[]
                    {
                        new Vector3(0.0f, 0.030f, 0.020f),
                        new Vector3(0.3f, 0.042f, 0.016f),
                        new Vector3(0.8f, 0.040f, 0.015f),
                        new Vector3(1.0f, 0.025f, 0.012f)
                    },
                    8, 0.03f, b.Cell(CellSkin));
                b.Tube(
                    new Vector3[] { new Vector3(sx * 0.22f, 0.84f, 0f), new Vector3(sx * 0.235f, 0.79f, 0.03f) },
                    new int[] { hand, hand }, 0f,
                    new Vector3[] { new Vector3(0f, 0.013f, 0.013f), new Vector3(1f, 0.010f, 0.010f) },
                    6, 0.03f, b.Cell(CellSkin));

                // Sciagacz na nadgarstku.
                b.Tube(
                    new Vector3[] { new Vector3(sx * 0.19f, 0.925f, 0f), new Vector3(sx * 0.19f, 0.875f, 0f) },
                    new int[] { hand, hand }, 0f,
                    new Vector3[] { new Vector3(0f, 0.040f, 0.040f), new Vector3(1f, 0.040f, 0.040f) },
                    12, 0.03f, b.Cell(CellCuff));

                // Spodnie: udo -> kolano -> kostka, +15% promienia nogi.
                b.Tube(
                    new Vector3[]
                    {
                        new Vector3(sx * 0.095f, 0.915f, 0f),
                        new Vector3(sx * 0.095f, 0.495f, 0f),
                        new Vector3(sx * 0.095f, 0.085f, 0f)
                    },
                    new int[] { thigh, shin, foot }, 0.06f,
                    new Vector3[]
                    {
                        new Vector3(0.000f, 0.100f, 0.105f),
                        new Vector3(0.250f, 0.095f, 0.100f),
                        new Vector3(0.506f, 0.063f, 0.063f),
                        new Vector3(0.654f, 0.067f, 0.066f),
                        new Vector3(0.850f, 0.052f, 0.050f),
                        new Vector3(1.000f, 0.043f, 0.042f)
                    },
                    12, 0.04f, b.Cell(CellJeans));

                // But: cholewka od kostki do noska (podeszwa osobnym meshem nie jest wydzielona).
                b.Tube(
                    new Vector3[] { new Vector3(sx * 0.095f, 0.06f, -0.06f), new Vector3(sx * 0.095f, 0.05f, 0.12f) },
                    new int[] { foot, toe }, 0.04f,
                    new Vector3[]
                    {
                        new Vector3(0.0f, 0.042f, 0.055f),
                        new Vector3(0.3f, 0.0525f, 0.0575f),
                        new Vector3(0.8f, 0.050f, 0.050f),
                        new Vector3(1.0f, 0.030f, 0.035f)
                    },
                    12, 0.03f, b.Cell(CellBoot));
            }
        }

        private static Mesh SaveMesh(SkaterMeshBuilder b, Vector3[] rest)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            if (mesh == null)
            {
                mesh = new Mesh();
                mesh.name = "Mesh_SkaterBody";
                AssetDatabase.CreateAsset(mesh, MeshPath);
            }

            mesh.Clear();
            mesh.indexFormat = b.Verts.Count > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.SetVertices(b.Verts);
            mesh.SetUVs(0, b.Uvs);
            
            // Zamiast jednego submesha tworzymy 4 submeshe zgodnie z zadaniem A3
            mesh.subMeshCount = 4;
            
            // Podziel trójkąty na 4 submeshe
            List<int>[] subMeshTriangles = new List<int>[4];
            for (int i = 0; i < 4; i++)
            {
                subMeshTriangles[i] = new List<int>();
            }
            
            // Przypisz każdy trójkąt do odpowiedniego submesha
            for (int i = 0; i < b.Tris.Count; i += 3)
            {
                int subMeshIndex = (int)b.SubMeshIndices[i / 3];
                if (subMeshIndex >= 0 && subMeshIndex < 4)
                {
                    subMeshTriangles[subMeshIndex].Add(b.Tris[i]);
                    subMeshTriangles[subMeshIndex].Add(b.Tris[i + 1]);
                    subMeshTriangles[subMeshIndex].Add(b.Tris[i + 2]);
                }
            }
            
            // Ustaw trójkąty dla każdego submesha
            for (int i = 0; i < 4; i++)
            {
                mesh.SetTriangles(subMeshTriangles[i], i);
            }
            
            mesh.boneWeights = b.Weights.ToArray();

            Matrix4x4[] bind = new Matrix4x4[rest.Length];
            for (int i = 0; i < rest.Length; i++)
            {
                bind[i] = Matrix4x4.Translate(-rest[i]);
            }
            mesh.bindposes = bind;
            
            // A3: Wygładzanie normalnych z kątem 60° zamiast RecalculateNormals
            SmoothNormalsWithAngle(mesh, 60f);
            
            // Recalculate tangents tylko jeśli mesh ma tangenty
            if (mesh.tangents != null && mesh.tangents.Length > 0)
            {
                try
                {
                    mesh.RecalculateTangents();
                }
                catch
                {
                    // Jeśli nie może obliczyć tangentów, zignoruj
                }
            }
            
            mesh.RecalculateBounds();
            
            // Logowanie informacji o submesha
            Debug.Log($"[SkaterBodyMeshGenerator] Mesh_SkaterBody: vertexCount={mesh.vertexCount}, subMeshCount={mesh.subMeshCount}, bounds={mesh.bounds}");
            for (int i = 0; i < 4; i++)
            {
                Debug.Log($"[SkaterBodyMeshGenerator] Submesh {i}: triangleCount={mesh.GetTriangles(i).Length / 3}");
            }

            EditorUtility.SetDirty(mesh);
            AssetDatabase.SaveAssets();
            return mesh;
        }

        private static void SmoothNormalsWithAngle(Mesh mesh, float angleThresholdDeg)
        {
            // Pobierz dane mesha
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            
            // Oblicz normalne ścian
            Vector3[] faceNormals = new Vector3[triangles.Length / 3];
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int a = triangles[i];
                int b = triangles[i + 1];
                int c = triangles[i + 2];
                
                Vector3 v1 = vertices[b] - vertices[a];
                Vector3 v2 = vertices[c] - vertices[a];
                Vector3 faceNormal = Vector3.Cross(v1, v2).normalized;
                faceNormals[i / 3] = faceNormal;
            }
            
            // Zbuduj mapę wierzchołek -> lista trójkątów (O(T) zamiast O(V·T))
            List<int>[] vertexToTriangles = new List<int>[vertices.Length];
            for (int i = 0; i < vertexToTriangles.Length; i++)
            {
                vertexToTriangles[i] = new List<int>();
            }
            
            for (int triIndex = 0; triIndex < triangles.Length; triIndex += 3)
            {
                int a = triangles[triIndex];
                int b = triangles[triIndex + 1];
                int c = triangles[triIndex + 2];
                int faceIndex = triIndex / 3;
                
                vertexToTriangles[a].Add(faceIndex);
                vertexToTriangles[b].Add(faceIndex);
                vertexToTriangles[c].Add(faceIndex);
            }
            
            // Grupuj wierzchołki po pozycji (kwantyzacja 0.1 mm)
            float quant = 0.0001f; // 0.1 mm
            Dictionary<long, List<int>> positionGroups = new Dictionary<long, List<int>>();
            
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 v = vertices[i];
                long quantizedKey = GetQuantizedKey(v, quant);
                
                if (!positionGroups.TryGetValue(quantizedKey, out List<int> group))
                {
                    group = new List<int>();
                    positionGroups[quantizedKey] = group;
                }
                group.Add(i);
            }
            
            // Dla każdej grupy pozycji, uśrednij normalne WSZYSTKICH ścian w tej pozycji
            // i przypisz tę samą uśrednioną normalną do wszystkich wierzchołków w grupie
            Vector3[] newNormals = new Vector3[vertices.Length];
            
            foreach (var group in positionGroups.Values)
            {
                // Zbierz wszystkie normalne ścian dla wszystkich wierzchołków w tej grupie
                Vector3 avgNormal = Vector3.zero;
                int totalFaces = 0;
                
                foreach (int vertexIndex in group)
                {
                    foreach (int faceIndex in vertexToTriangles[vertexIndex])
                    {
                        avgNormal += faceNormals[faceIndex];
                        totalFaces++;
                    }
                }
                
                if (totalFaces > 0)
                {
                    avgNormal = avgNormal.normalized;
                    // Przypisz uśrednioną normalną do wszystkich wierzchołków w grupie
                    foreach (int vertexIndex in group)
                    {
                        newNormals[vertexIndex] = avgNormal;
                    }
                }
                else
                {
                    foreach (int vertexIndex in group)
                    {
                        newNormals[vertexIndex] = vertices[vertexIndex].normalized;
                    }
                }
            }
            
            // Metryka: policz pozycje (unikalne klucze kwantyzacji) z różnicą normalnych 1-60° i 150-180°
            int positionsSharp1to60 = 0;
            int positionsOpposite150to180 = 0;
            
            // Utwórz słownik pozycja -> lista normalnych
            Dictionary<long, List<Vector3>> positionNormals = new Dictionary<long, List<Vector3>>();
            
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 v = vertices[i];
                long quantizedKey = GetQuantizedKey(v, quant);
                
                if (!positionNormals.TryGetValue(quantizedKey, out List<Vector3> normList))
                {
                    normList = new List<Vector3>();
                    positionNormals[quantizedKey] = normList;
                }
                normList.Add(newNormals[i]);
            }
            
            // Dla każdej pozycji sprawdź maksymalny kąt między normalnymi
            foreach (var kvp in positionNormals)
            {
                List<Vector3> normList = kvp.Value;
                if (normList.Count <= 1) continue;
                
                float maxAngle = 0f;
                for (int i = 0; i < normList.Count; i++)
                {
                    for (int j = i + 1; j < normList.Count; j++)
                    {
                        float dot = Vector3.Dot(normList[i], normList[j]);
                        float angle = Mathf.Acos(Mathf.Clamp(dot, -1f, 1f)) * Mathf.Rad2Deg;
                        if (angle > maxAngle) maxAngle = angle;
                    }
                }
                
                if (maxAngle > 1f && maxAngle <= 60f)
                {
                    positionsSharp1to60++;
                }
                else if (maxAngle >= 150f && maxAngle <= 180f)
                {
                    positionsOpposite150to180++;
                }
            }
            
            // Zastosuj nowe normalne
            mesh.normals = newNormals;
            
            // Zaloguj wyniki bez dopisku "przed naprawą"
            Debug.Log($"[SkaterBodyMeshGenerator] Pozycje z różnicą normalnych 1-60°: {positionsSharp1to60}");
            Debug.Log($"[SkaterBodyMeshGenerator] Pozycje z różnicą normalnych 150-180°: {positionsOpposite150to180}");
        }
        
        private static long GetQuantizedKey(Vector3 position, float quant)
        {
            // Użyj 64-bitowego klucza z trzech 21-bitowych współrzędnych
            // (zostawia 1 bit na znak)
            int x = Mathf.RoundToInt(position.x / quant);
            int y = Mathf.RoundToInt(position.y / quant);
            int z = Mathf.RoundToInt(position.z / quant);
            
            // Przekształć na 64-bitowy klucz
            long key = 0L;
            key |= ((long)(x & 0x1FFFFF)) << 42;  // 21 bitów dla X
            key |= ((long)(y & 0x1FFFFF)) << 21;  // 21 bitów dla Y  
            key |= ((long)(z & 0x1FFFFF));        // 21 bitów dla Z
            
            return key;
        }
        


        private static void SavePrefab(string[] names, Vector3[] rest, Mesh mesh)
        {
            GameObject root = new GameObject("PF_SkaterBody");
            Transform[] bones = new Transform[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                GameObject go = new GameObject(names[i]);
                bones[i] = go.transform;
            }

            for (int i = 0; i < names.Length; i++)
            {
                string parentName = ParentOf(names[i]);
                Transform parent = root.transform;
                Vector3 parentRest = Vector3.zero;
                if (parentName != null)
                {
                    int pi = IndexOf(names, parentName);
                    parent = bones[pi];
                    parentRest = rest[pi];
                }
                bones[i].SetParent(parent, false);
                bones[i].localPosition = rest[i] - parentRest;
                bones[i].localRotation = Quaternion.identity;
            }

            SkinnedMeshRenderer smr = root.AddComponent<SkinnedMeshRenderer>();
            smr.sharedMesh = mesh;
            smr.bones = bones;
            smr.rootBone = bones[IndexOf(names, "LeanPivot")];
            // Ustaw localBounds zgodnie z zadaniem A5: center (0; 0,95; 0), size (1,0; 1,9; 1,0)
            smr.localBounds = new Bounds(new Vector3(0f, 0.95f, 0f), new Vector3(1.0f, 1.9f, 1.0f));

            // Dodaj plecak pod kością Chest zgodnie z zadaniem A5
            const string backpackPrefabPath = "Assets/_Project/Modules/PowerUpSkills/Prefabs/Player/PF_Backpack.prefab";
            GameObject backpackPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(backpackPrefabPath);
            if (backpackPrefab != null)
            {
                int chestIndex = IndexOf(names, "Chest");
                if (chestIndex >= 0)
                {
                    GameObject backpackInstance = PrefabUtility.InstantiatePrefab(backpackPrefab, bones[chestIndex]) as GameObject;
                    if (backpackInstance != null)
                    {
                        backpackInstance.transform.localPosition = new Vector3(0f, -0.20f, -0.148f);
                        backpackInstance.transform.localRotation = Quaternion.identity;
                        backpackInstance.transform.localScale = Vector3.one;
                        backpackInstance.name = "PF_Backpack";
                    }
                }
            }
            else
            {
                Debug.LogWarning("[SkaterBodyMeshGenerator] Nie znaleziono prefabu plecaka: " + backpackPrefabPath + ". Zapis bez plecaka.");
            }

            bool ok;
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out ok);
            UnityEngine.Object.DestroyImmediate(root);
            if (!ok)
            {
                Debug.LogError("[SkaterBodyMeshGenerator] Nie udalo sie zapisac prefabu: " + PrefabPath);
            }
        }

        private static int IndexOf(string[] names, string name)
        {
            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] == name)
                {
                    return i;
                }
            }
            Debug.LogError("[SkaterBodyMeshGenerator] Brak kosci: " + name);
            return 0;
        }

        // Pozycje spoczynkowe (T-pose, rotacje zero), metry od podeszwy. Zrodlo: §1.3 planu.
        private static Vector3 RestPosition(string name)
        {
            switch (name)
            {
                case "LeanPivot": return new Vector3(0f, 0f, 0f);
                case "Root": return new Vector3(0f, 0.915f, 0f);
                case "Hips": return new Vector3(0f, 0.95f, 0f);
                case "Spine": return new Vector3(0f, 1.06f, 0f);
                case "Chest": return new Vector3(0f, 1.25f, 0f);
                case "Neck": return new Vector3(0f, 1.46f, 0f);
                case "Head": return new Vector3(0f, 1.56f, 0f);
                case "ClavicleL": return new Vector3(-0.10f, 1.37f, 0f);
                case "ClavicleR": return new Vector3(0.10f, 1.37f, 0f);
                case "UpperArmL": return new Vector3(-0.19f, 1.43f, 0f);
                case "UpperArmR": return new Vector3(0.19f, 1.43f, 0f);
                case "ForearmL": return new Vector3(-0.19f, 1.14f, 0f);
                case "ForearmR": return new Vector3(0.19f, 1.14f, 0f);
                case "HandL": return new Vector3(-0.19f, 0.88f, 0f);
                case "HandR": return new Vector3(0.19f, 0.88f, 0f);
                case "ThighL": return new Vector3(-0.095f, 0.915f, 0f);
                case "ThighR": return new Vector3(0.095f, 0.915f, 0f);
                case "ShinL": return new Vector3(-0.095f, 0.495f, 0f);
                case "ShinR": return new Vector3(0.095f, 0.495f, 0f);
                case "FootL": return new Vector3(-0.095f, 0.085f, 0f);
                case "FootR": return new Vector3(0.095f, 0.085f, 0f);
                case "ToeL": return new Vector3(-0.095f, 0.02f, 0.12f);
                case "ToeR": return new Vector3(0.095f, 0.02f, 0.12f);
            }
            Debug.LogError("[SkaterBodyMeshGenerator] Nieznana kosc: " + name);
            return Vector3.zero;
        }

        private static string ParentOf(string name)
        {
            switch (name)
            {
                case "LeanPivot": return null;
                case "Root": return "LeanPivot";
                case "Hips": return "Root";
                case "Spine": return "Hips";
                case "Chest": return "Spine";
                case "Neck": return "Chest";
                case "Head": return "Neck";
                case "ClavicleL": return "Chest";
                case "ClavicleR": return "Chest";
                case "UpperArmL": return "ClavicleL";
                case "UpperArmR": return "ClavicleR";
                case "ForearmL": return "UpperArmL";
                case "ForearmR": return "UpperArmR";
                case "HandL": return "ForearmL";
                case "HandR": return "ForearmR";
                case "ThighL": return "Root";
                case "ThighR": return "Root";
                case "ShinL": return "ThighL";
                case "ShinR": return "ThighR";
                case "FootL": return "ShinL";
                case "FootR": return "ShinR";
                case "ToeL": return "FootL";
                case "ToeR": return "FootR";
            }
            return "LeanPivot";
        }
    }

    // Budowniczy siatki: wspolne wierzcholki w obrebie tuby/elipsoidy daja gladkie normalne.
    // Kazda tuba ma wlasne wierzcholki, wiec szwy miedzy segmentami sa ukryte pod ubraniem.
    internal sealed class SkaterMeshBuilder
    {
        public const float TwoPi = Mathf.PI * 2f;
        public const int ModePlain = 0;
        public const int ModeFace = 1;
        public const int ModeHair = 2;
        
        // Enum dla submeshy zgodnie z zadaniem A3
        public enum SubMeshType
        {
            Skin = 0,    // głowa/ręce
            Shirt = 1,   // tułów/ramiona  
            Pants = 2,   // biodra/uda
            Shoes = 3    // stopy/palce
        }

        public readonly List<Vector3> Verts = new List<Vector3>();
        public readonly List<Vector2> Uvs = new List<Vector2>();
        public readonly List<BoneWeight> Weights = new List<BoneWeight>();
        public readonly List<int> Tris = new List<int>();
        public readonly List<SubMeshType> SubMeshIndices = new List<SubMeshType>(); // submesh dla każdego trójkąta

        private readonly string[] boneNames;
        private SubMeshType currentSubMesh = SubMeshType.Skin;

        public SkaterMeshBuilder(string[] boneNames)
        {
            this.boneNames = boneNames;
        }

        public int Bone(string name)
        {
            for (int i = 0; i < boneNames.Length; i++)
            {
                if (boneNames[i] == name)
                {
                    return i;
                }
            }
            Debug.LogError("[SkaterBodyMeshGenerator] Brak kosci w BoneNames: " + name);
            return 0;
        }

        // Srodek komorki palety (kolumna, wiersz od gory) jako UV: caly obiekt ma jeden kolor z palety.
        public Vector2 Cell(int index)
        {
            return new Vector2((index % 4 + 0.5f) / 4f, 1f - (index / 4 + 0.5f) / 4f);
        }
        
        // Ustaw submesh na podstawie indeksu komórki tekstury
        public void SetSubMeshFromCell(int cellIndex)
        {
            switch (cellIndex)
            {
                case CellSkin: // 0 - skóra
                    currentSubMesh = SubMeshType.Skin;
                    break;
                case CellHoodie: // 5 - bluza/kaptur
                case CellCuff:   // 6 - ściągacz (część ubrania)
                    currentSubMesh = SubMeshType.Shirt;
                    break;
                case CellJeans: // 7 - spodnie
                    currentSubMesh = SubMeshType.Pants;
                    break;
                case CellBoot: // 9 - buty
                    currentSubMesh = SubMeshType.Shoes;
                    break;
                default:
                    // Domyślnie skóra dla innych komórek (włosy, oczy itp.)
                    currentSubMesh = SubMeshType.Skin;
                    break;
            }
        }
        
        // Wersja dla Vector2 uv
        public void SetSubMeshFromUV(Vector2 uv)
        {
            // Konwertuj UV z powrotem na indeks komórki
            float x = uv.x * 4f - 0.5f;
            float y = (1f - uv.y) * 4f - 0.5f;
            int cellIndex = Mathf.FloorToInt(y) * 4 + Mathf.FloorToInt(x);
            SetSubMeshFromCell(cellIndex);
        }

        // Dodaje trojkat i obraca kolejnosc wierzcholkow tak, by normalna wskazywala na zewnatrz.
        private void AddTri(int a, int b, int c, Vector3 outward)
        {
            Vector3 n = Vector3.Cross(Verts[b] - Verts[a], Verts[c] - Verts[a]);
            if (n.sqrMagnitude < 1e-14f)
            {
                return;
            }
            if (Vector3.Dot(n, outward) < 0f)
            {
                int t = b;
                b = c;
                c = t;
            }
            Tris.Add(a);
            Tris.Add(b);
            Tris.Add(c);
            SubMeshIndices.Add(currentSubMesh);
        }

        // Stałe dla indeksów komórek (kopiowane z SkaterBodyMeshGenerator)
        private const int CellSkin = 0;
        private const int CellHoodie = 5;
        private const int CellCuff = 6;
        private const int CellJeans = 7;
        private const int CellBoot = 9;

        private int AddVertex(Vector3 p, BoneWeight w, Vector2 uv)
        {
            Verts.Add(p);
            Weights.Add(w);
            Uvs.Add(uv);
            return Verts.Count - 1;
        }

        private static BoneWeight Blend(int boneA, float weightA, int boneB, float weightB)
        {
            BoneWeight w = new BoneWeight();
            w.boneIndex0 = boneA;
            w.weight0 = weightA;
            w.boneIndex1 = boneB;
            w.weight1 = weightB;
            return w;
        }

        private static float Smooth01(float x)
        {
            x = Mathf.Clamp01(x);
            return x * x * (3f - 2f * x);
        }

        private static float Gauss(float x, float sigma)
        {
            return Mathf.Exp(-x * x / (2f * sigma * sigma));
        }

        // Interpolacja Catmull-Rom wartosci (rU, rV) z kluczy (t, rU, rV), t rosnace od 0 do 1.
        private static Vector2 SampleKeys(Vector3[] keys, float t)
        {
            int m = keys.Length;
            if (t <= keys[0].x)
            {
                return new Vector2(keys[0].y, keys[0].z);
            }
            if (t >= keys[m - 1].x)
            {
                return new Vector2(keys[m - 1].y, keys[m - 1].z);
            }
            int i = 0;
            while (i < m - 2 && t > keys[i + 1].x)
            {
                i++;
            }
            Vector3 k0 = keys[i];
            Vector3 k1 = keys[i + 1];
            Vector3 km = keys[Mathf.Max(i - 1, 0)];
            Vector3 kp = keys[Mathf.Min(i + 2, m - 1)];
            float u = (t - k0.x) / (k1.x - k0.x);
            float ru = CatmullRom(km.y, k0.y, k1.y, kp.y, u);
            float rv = CatmullRom(km.z, k0.z, k1.z, kp.z, u);
            return new Vector2(Mathf.Max(ru, 0.002f), Mathf.Max(rv, 0.002f));
        }

        private static float CatmullRom(float p0, float p1, float p2, float p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        // Tuba wzdluz lamanej pts. bones[k] to kosc przegubu k; segment k przechodzi w kosc k+1
        // na ostatnich 'blend' metrach (smoothstep). Keys: t wzdluz calej dlugosci, rU i rV promienia.
        public void Tube(Vector3[] pts, int[] bones, float blend, Vector3[] keys, int segs, float spacing, Vector2 uv)
        {
            // Ustaw odpowiedni submesh na podstawie UV
            SetSubMeshFromUV(uv);
            
            int n = pts.Length - 1;
            float[] segLen = new float[n];
            float[] cum = new float[n + 1];
            for (int k = 0; k < n; k++)
            {
                segLen[k] = Vector3.Distance(pts[k], pts[k + 1]);
                cum[k + 1] = cum[k] + segLen[k];
            }
            float total = cum[n];
            int stations = Mathf.Max(2, Mathf.CeilToInt(total / spacing) + 1);

            int[] ring = new int[stations];
            Vector3[] centers = new Vector3[stations];
            Vector3[] dirs = new Vector3[stations];
            BoneWeight[] stationW = new BoneWeight[stations];

            for (int s = 0; s < stations; s++)
            {
                float frac = (float)s / (stations - 1);
                float arc = total * frac;
                int k = 0;
                while (k < n - 1 && arc > cum[k + 1])
                {
                    k++;
                }
                float ls = arc - cum[k];
                Vector3 dir = (pts[k + 1] - pts[k]) / segLen[k];
                float bl = Mathf.Min(blend, segLen[k] * 0.5f);
                float wNext = bl > 0f ? Smooth01((ls - (segLen[k] - bl)) / bl) : (ls >= segLen[k] ? 1f : 0f);

                centers[s] = pts[k] + dir * ls;
                dirs[s] = dir;
                stationW[s] = Blend(bones[k], 1f - wNext, bones[k + 1], wNext);

                Vector2 r = SampleKeys(keys, frac);
                Vector3 refV = Mathf.Abs(dir.y) > 0.9f ? Vector3.forward : Vector3.up;
                Vector3 u = Vector3.Normalize(Vector3.Cross(refV, dir));
                Vector3 v = Vector3.Cross(dir, u);

                ring[s] = Verts.Count;
                for (int j = 0; j < segs; j++)
                {
                    float a = TwoPi * j / segs;
                    Vector3 p = centers[s] + u * (Mathf.Cos(a) * r.x) + v * (Mathf.Sin(a) * r.y);
                    AddVertex(p, stationW[s], uv);
                }
            }

            for (int s = 0; s < stations - 1; s++)
            {
                for (int j = 0; j < segs; j++)
                {
                    int a = ring[s] + j;
                    int b = ring[s] + (j + 1) % segs;
                    int c = ring[s + 1] + (j + 1) % segs;
                    int d = ring[s + 1] + j;
                    Vector3 outward = (Verts[a] - centers[s]).normalized;
                    AddTri(a, b, c, outward);
                    AddTri(a, c, d, outward);
                }
            }

            // Zamkniecie obu koncow wachlarzem trojkatow.
            AddCap(ring[0], segs, centers[0], -dirs[0], stationW[0], uv);
            AddCap(ring[stations - 1], segs, centers[stations - 1], dirs[stations - 1], stationW[stations - 1], uv);
        }

        private void AddCap(int ringStart, int segs, Vector3 center, Vector3 capNormal, BoneWeight w, Vector2 uv)
        {
            int c = AddVertex(center, w, uv);
            for (int j = 0; j < segs; j++)
            {
                // Oblicz outward dla tego trójkąta czapki: od środka do wierzchołka na obwodzie
                Vector3 outward = Verts[ringStart + j] - center;
                AddTri(c, ringStart + (j + 1) % segs, ringStart + j, outward);
            }
        }

        // Elipsoida (sfera zdeformowana) z kolumnami phi i wierszami theta. Gdy zakres phi nie jest pelny,
        // powstaje otwarta powloka (kaptur, wlosy).
        public void Ellipsoid(Vector3 center, Vector3 radii, int segs, int rings, float thetaMin, float thetaMax,
            float phiMin, float phiMax, int bone, Vector2 uv, int mode, float inflate)
        {
            // Ustaw odpowiedni submesh na podstawie UV
            SetSubMeshFromUV(uv);
            
            bool wrap = phiMax - phiMin >= TwoPi - 1e-3f;
            int cols = wrap ? segs : segs + 1;
            float dPhi = (phiMax - phiMin) / segs;
            float dTheta = (thetaMax - thetaMin) / rings;
            BoneWeight w = Blend(bone, 1f, bone, 0f);

            int[] idx = new int[(rings + 1) * cols];
            for (int i = 0; i <= rings; i++)
            {
                float theta = thetaMin + dTheta * i;
                float sinT = Mathf.Sin(theta);
                float cosT = Mathf.Cos(theta);
                for (int j = 0; j < cols; j++)
                {
                    float phi = phiMin + dPhi * j;
                    Vector3 nrm = new Vector3(sinT * Mathf.Cos(phi), cosT, sinT * Mathf.Sin(phi));
                    Vector3 p = new Vector3(nrm.x * (radii.x + inflate), nrm.y * (radii.y + inflate), nrm.z * (radii.z + inflate));
                    if (mode == ModeFace)
                    {
                        ShapeFace(ref p, nrm);
                    }
                    else if (mode == ModeHair)
                    {
                        float tuft = 0.006f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(phi * 7f + nrm.y * 2f)), 2f) * Smooth01((nrm.y + 0.2f) / 0.6f);
                        p += nrm * tuft;
                    }
                    idx[i * cols + j] = AddVertex(p + center, w, uv);
                }
            }

            for (int i = 0; i < rings; i++)
            {
                for (int j = 0; j < segs; j++)
                {
                    int j2 = wrap ? (j + 1) % segs : j + 1;
                    int a = idx[i * cols + j];
                    int b = idx[i * cols + j2];
                    int c = idx[(i + 1) * cols + j2];
                    int d = idx[(i + 1) * cols + j];
                    Vector3 outward = (Verts[a] - center).normalized;
                    AddTri(a, b, c, outward);
                    AddTri(a, c, d, outward);
                }
            }
        }

        // Proporcje twarzy w metrach: zuchwa, nos (+18 mm), luk brwiowy, oczodoly (-3 mm), usta (-2 mm).
        private static void ShapeFace(ref Vector3 p, Vector3 n)
        {
            float front = Mathf.Max(0f, n.z);
            float low = Smooth01((n.y + 0.15f) / -0.70f);
            p.x *= 1f - 0.20f * low;
            p.z *= 1f - 0.08f * low;
            p.z += 0.004f * Gauss(n.y - 0.25f, 0.12f) * front;
            p.z += 0.018f * Gauss(n.y + 0.05f, 0.12f) * Gauss(n.x, 0.12f) * front;
            p.z -= 0.003f * Gauss(Mathf.Abs(n.x) - 0.41f, 0.2f) * Gauss(n.y - 0.17f, 0.2f) * front;
            p.z -= 0.002f * Gauss(n.y + 0.45f, 0.07f) * Gauss(n.x, 0.15f) * front;
        }
    }
}
#endif
