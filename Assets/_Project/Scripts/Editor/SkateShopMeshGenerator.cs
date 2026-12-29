#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    // Sciezki modulu SkateShop wspolne dla generatorow edytorowych.
    internal static class SkateShopPaths
    {
        public const string Root = "Assets/_Project/Modules/SkateShop";
        public const string Meshes = Root + "/Art/Meshes";
        public const string Materials = Root + "/Art/Materials";
        public const string Textures = Root + "/Art/Textures";
        public const string Prefabs = Root + "/Prefabs";
        public const string Scene = "Assets/_Project/Scenes/SkateShop.unity";

        public static void EnsureFolder(string path)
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
    }

    // Prosty builder low-poly: kazdy trojkat ma wlasne wierzcholki (flat shading, styl PS1).
    // Orientacja trojkata jest wymuszana wektorem "outward", wiec kolejnosc wierzcholkow nie ma znaczenia.
    internal sealed class LowPolyBuilder
    {
        public static readonly Vector4 FullUv = new Vector4(0f, 0f, 1f, 1f);

        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Vector3> normals = new List<Vector3>();
        private readonly List<Vector2> uvs = new List<Vector2>();
        private readonly List<int> triangles = new List<int>();

        // Teksel palety (tekstura Nx1, filtr Point) jako zdegenerowany prostokat UV.
        public static Vector4 Texel(int index, int count)
        {
            float u = (index + 0.5f) / count;
            return new Vector4(u, 0.5f, u, 0.5f);
        }

        public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 outward, Vector2 uvA, Vector2 uvB, Vector2 uvC)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-12f)
            {
                return;
            }
            if (Vector3.Dot(n, outward) < 0f)
            {
                Vector3 tv = b; b = c; c = tv;
                Vector2 tu = uvB; uvB = uvC; uvC = tu;
                n = -n;
            }
            n.Normalize();
            int s = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            normals.Add(n); normals.Add(n); normals.Add(n);
            uvs.Add(uvA); uvs.Add(uvB); uvs.Add(uvC);
            triangles.Add(s); triangles.Add(s + 1); triangles.Add(s + 2);
        }

        public void QuadUv(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward,
            Vector2 uvA, Vector2 uvB, Vector2 uvC, Vector2 uvD)
        {
            Tri(a, b, c, outward, uvA, uvB, uvC);
            Tri(a, c, d, outward, uvA, uvC, uvD);
        }

        // a->(u0,v0), b->(u1,v0), c->(u1,v1), d->(u0,v1); uv = (u0,v0,u1,v1)
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward, Vector4 uv)
        {
            QuadUv(a, b, c, d, outward,
                new Vector2(uv.x, uv.y), new Vector2(uv.z, uv.y), new Vector2(uv.z, uv.w), new Vector2(uv.x, uv.w));
        }

        public void Box(Vector3 center, Vector3 size, Quaternion rot, Vector4 uv)
        {
            Box(center, size, rot, uv, uv, uv);
        }

        // uvSide: boki, uvTop: lokalne +Y, uvBottom: lokalne -Y.
        public void Box(Vector3 center, Vector3 size, Quaternion rot, Vector4 uvSide, Vector4 uvTop, Vector4 uvBottom)
        {
            Vector3 h = size * 0.5f;
            Vector3[] p = new Vector3[8];
            for (int i = 0; i < 8; i++)
            {
                p[i] = center + rot * new Vector3(
                    (i & 1) == 0 ? -h.x : h.x,
                    (i & 2) == 0 ? -h.y : h.y,
                    (i & 4) == 0 ? -h.z : h.z);
            }
            Quad(p[1], p[3], p[7], p[5], rot * Vector3.right, uvSide);
            Quad(p[0], p[2], p[6], p[4], rot * Vector3.left, uvSide);
            Quad(p[2], p[3], p[7], p[6], rot * Vector3.up, uvTop);
            Quad(p[0], p[1], p[5], p[4], rot * Vector3.down, uvBottom);
            Quad(p[5], p[4], p[6], p[7], rot * Vector3.forward, uvSide);
            Quad(p[0], p[1], p[3], p[2], rot * Vector3.back, uvSide);
        }

        // Walec / sciety stozek o osi lokalnej Y.
        public void Cylinder(Vector3 center, float rBottom, float rTop, float height, int segments,
            Quaternion rot, Vector4 uvSide, Vector4 uvCap)
        {
            float hh = height * 0.5f;
            Vector3 cb = center + rot * new Vector3(0f, -hh, 0f);
            Vector3 ct = center + rot * new Vector3(0f, hh, 0f);
            for (int i = 0; i < segments; i++)
            {
                float a0 = 2f * Mathf.PI * i / segments;
                float a1 = 2f * Mathf.PI * (i + 1) / segments;
                float am = 0.5f * (a0 + a1);
                Vector3 b0 = center + rot * new Vector3(Mathf.Cos(a0) * rBottom, -hh, Mathf.Sin(a0) * rBottom);
                Vector3 b1 = center + rot * new Vector3(Mathf.Cos(a1) * rBottom, -hh, Mathf.Sin(a1) * rBottom);
                Vector3 t0 = center + rot * new Vector3(Mathf.Cos(a0) * rTop, hh, Mathf.Sin(a0) * rTop);
                Vector3 t1 = center + rot * new Vector3(Mathf.Cos(a1) * rTop, hh, Mathf.Sin(a1) * rTop);
                Vector3 outward = rot * new Vector3(Mathf.Cos(am), 0f, Mathf.Sin(am));
                Quad(b0, b1, t1, t0, outward, uvSide);
                Tri(cb, b0, b1, rot * Vector3.down, CapUv(uvCap, 0.5f, 0.5f), CapUv(uvCap, a0, 1f), CapUv(uvCap, a1, 1f));
                Tri(ct, t0, t1, rot * Vector3.up, CapUv(uvCap, 0.5f, 0.5f), CapUv(uvCap, a0, 1f), CapUv(uvCap, a1, 1f));
            }
        }

        private static Vector2 CapUv(Vector4 uv, float angleOrU, float radiusOrV)
        {
            if (radiusOrV == 0.5f && angleOrU == 0.5f)
            {
                return new Vector2((uv.x + uv.z) * 0.5f, (uv.y + uv.w) * 0.5f);
            }
            float u = 0.5f + 0.5f * Mathf.Cos(angleOrU);
            float v = 0.5f + 0.5f * Mathf.Sin(angleOrU);
            return new Vector2(Mathf.Lerp(uv.x, uv.z, u), Mathf.Lerp(uv.y, uv.w, v));
        }

        // Bryla obrotowa wokol lokalnej osi Y. profile: (promien, wysokosc) od dolu do gory.
        public void Lathe(IList<Vector2> profile, int segments, Vector3 center, Quaternion rot, Vector4 uv)
        {
            int n = profile.Count;
            for (int k = 0; k < n - 1; k++)
            {
                Vector2 p0 = profile[k];
                Vector2 p1 = profile[k + 1];
                Vector2 nrm = new Vector2(p1.y - p0.y, -(p1.x - p0.x));
                float v0 = Mathf.Lerp(uv.y, uv.w, (float)k / (n - 1));
                float v1 = Mathf.Lerp(uv.y, uv.w, (float)(k + 1) / (n - 1));
                for (int i = 0; i < segments; i++)
                {
                    float a0 = 2f * Mathf.PI * i / segments;
                    float a1 = 2f * Mathf.PI * (i + 1) / segments;
                    float am = 0.5f * (a0 + a1);
                    Vector3 b0 = center + rot * new Vector3(Mathf.Cos(a0) * p0.x, p0.y, Mathf.Sin(a0) * p0.x);
                    Vector3 b1 = center + rot * new Vector3(Mathf.Cos(a1) * p0.x, p0.y, Mathf.Sin(a1) * p0.x);
                    Vector3 t1 = center + rot * new Vector3(Mathf.Cos(a1) * p1.x, p1.y, Mathf.Sin(a1) * p1.x);
                    Vector3 t0 = center + rot * new Vector3(Mathf.Cos(a0) * p1.x, p1.y, Mathf.Sin(a0) * p1.x);
                    Vector3 outward = rot * new Vector3(Mathf.Cos(am) * nrm.x, nrm.y, Mathf.Sin(am) * nrm.x);
                    float u0 = Mathf.Lerp(uv.x, uv.z, (float)i / segments);
                    float u1 = Mathf.Lerp(uv.x, uv.z, (float)(i + 1) / segments);
                    QuadUv(b0, b1, t1, t0, outward,
                        new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u1, v1), new Vector2(u0, v1));
                }
            }
        }

        public void Sphere(Vector3 center, float radius, int segments, int rings, Vector4 uv)
        {
            List<Vector2> profile = new List<Vector2>();
            for (int j = 0; j <= rings; j++)
            {
                float a = Mathf.Deg2Rad * Mathf.Lerp(-90f, 90f, (float)j / rings);
                profile.Add(new Vector2(radius * Mathf.Cos(a), radius * Mathf.Sin(a)));
            }
            Lathe(profile, segments, center, Quaternion.identity, uv);
        }

        // Plaski wycinek kola w plaszczyznie XZ (daszek). Kat 0 = +X, 90 = +Z, 270 = -Z.
        public void Sector(Vector3 center, float radius, float startDeg, float endDeg, int steps,
            float thickness, Vector4 uv)
        {
            float ht = thickness * 0.5f;
            Vector3 cTop = center + Vector3.up * ht;
            Vector3 cBot = center - Vector3.up * ht;
            Vector2 uvp = new Vector2(uv.x, uv.y);
            for (int i = 0; i < steps; i++)
            {
                float a0 = Mathf.Deg2Rad * Mathf.Lerp(startDeg, endDeg, (float)i / steps);
                float a1 = Mathf.Deg2Rad * Mathf.Lerp(startDeg, endDeg, (float)(i + 1) / steps);
                float am = 0.5f * (a0 + a1);
                Vector3 d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * radius;
                Vector3 d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * radius;
                Tri(cTop, cTop + d0, cTop + d1, Vector3.up, uvp, uvp, uvp);
                Tri(cBot, cBot + d0, cBot + d1, Vector3.down, uvp, uvp, uvp);
                Quad(cBot + d0, cBot + d1, cTop + d1, cTop + d0,
                    new Vector3(Mathf.Cos(am), 0f, Mathf.Sin(am)), uv);
            }
        }

        public int TriangleCount
        {
            get { return triangles.Count / 3; }
        }

        public Mesh ToMesh(string name)
        {
            Mesh mesh = new Mesh();
            mesh.name = name;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    // Generator proceduralnych meshy low-poly (styl PS1) dla sceny SkateShop.
    public static class SkateShopMeshGenerator
    {
        [MenuItem("Game/SkateShop/Generate Meshes")]
        public static void GenerateAll()
        {
            SkateShopPaths.EnsureFolder(SkateShopPaths.Meshes);

            // Otoczenie
            Save(BuildFloor(), "Mesh_Shop_Floor");
            Save(BuildWall(), "Mesh_Shop_Wall");
            Save(BuildQuarterPipe(), "Mesh_QuarterPipe");
            Save(BuildDeckRack(), "Mesh_DeckRack");
            Save(BuildCounter(), "Mesh_Counter");
            Save(BuildPodium(), "Mesh_Podium");
            Save(BuildGraffitiPanel(), "Mesh_Shop_GraffitiPanel");
            Save(BuildNeonSign(), "Mesh_Shop_NeonSign");

            // Czesci ciala postaci (jednostkowe, skalowane jak prymitywy Unity)
            Save(BuildCharCapsule(), "Mesh_Char_Capsule");
            Save(BuildCharSphere(), "Mesh_Char_Sphere");

            // Ekwipunek
            Save(BuildBeanie(), "Mesh_Hat_Beanie");
            Save(BuildSnapback(), "Mesh_Hat_Snapback");
            Save(BuildHelmet(), "Mesh_Hat_Helmet");
            Save(BuildBoard(0.40f, 0.12f, 25f, 0.032f, false), "Mesh_Board_Standard");
            Save(BuildBoard(0.43f, 0.15f, 30f, 0.036f, true), "Mesh_Board_Pro");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("SkateShopMeshGenerator: meshe wygenerowane w " + SkateShopPaths.Meshes);
        }

        private static Mesh Save(Mesh mesh, string name)
        {
            string path = SkateShopPaths.Meshes + "/" + name + ".asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(mesh);
                return existing;
            }
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        // ----------------------------------------------------------------- otoczenie

        // Podloga 16x12 m, gorna plaszczyzna y=0, srodek w (0,0,0), deski wzdluz X.
        private static Mesh BuildFloor()
        {
            LowPolyBuilder b = new LowPolyBuilder();
            const float halfX = 8f;
            const float halfZ = 6f;
            const float cell = 2f;
            for (float x = -halfX; x < halfX - 0.01f; x += cell)
            {
                for (float z = -halfZ; z < halfZ - 0.01f; z += cell)
                {
                    b.Quad(new Vector3(x, 0f, z), new Vector3(x + cell, 0f, z),
                        new Vector3(x + cell, 0f, z + cell), new Vector3(x, 0f, z + cell),
                        Vector3.up, new Vector4(x / 2f, z / 2f, (x + cell) / 2f, (z + cell) / 2f));
                }
            }
            return b.ToMesh("Mesh_Shop_Floor");
        }

        // Sciana z desek 16 m x 4.5 m, pivot: srodek X, dol Y=0, os grubosci Z=0. Front w kierunku -Z.
        private static Mesh BuildWall()
        {
            LowPolyBuilder b = new LowPolyBuilder();
            for (int i = 0; i < 9; i++)
            {
                float y = 0.25f + 0.5f * i;
                float z = -(i % 2) * 0.03f;
                float v0 = (i % 4) * 0.25f;
                Vector4 uv = new Vector4(0f, v0, 8f, v0 + 0.25f);
                b.Box(new Vector3(0f, y, z), new Vector3(16f, 0.48f, 0.2f), Quaternion.identity, uv);
            }
            return b.ToMesh("Mesh_Shop_Wall");
        }

        // Quarter pipe: szerokosc 3, promien 1.4, platforma 0.8. Niski koniec w z=0, platforma przy z=R..R+0.8.
        private static Mesh BuildQuarterPipe()
        {
            const float R = 1.4f;
            const float platform = 0.8f;
            const float halfW = 1.5f;
            const int arc = 6;
            List<Vector2> pts = new List<Vector2>(); // (z, h)
            for (int k = 0; k <= arc; k++)
            {
                float t = Mathf.Deg2Rad * (90f * k / arc);
                pts.Add(new Vector2(R * Mathf.Sin(t), R - R * Mathf.Cos(t)));
            }
            pts.Add(new Vector2(R + platform, R));

            LowPolyBuilder b = new LowPolyBuilder();
            for (int k = 0; k < pts.Count - 1; k++)
            {
                Vector2 p0 = pts[k];
                Vector2 p1 = pts[k + 1];
                float dz = p1.x - p0.x;
                float dh = p1.y - p0.y;
                float segLen = Mathf.Sqrt(dz * dz + dh * dh);
                // powierzchnia jezdna
                b.Quad(new Vector3(-halfW, p0.y, p0.x), new Vector3(halfW, p0.y, p0.x),
                    new Vector3(halfW, p1.y, p1.x), new Vector3(-halfW, p1.y, p1.x),
                    new Vector3(0f, dz, -dh), new Vector4(0f, 0f, halfW, segLen));
                // boki (trapezy)
                Vector4 sideUv = new Vector4(0f, 0f, 0.5f, 0.5f);
                b.Quad(new Vector3(halfW, 0f, p0.x), new Vector3(halfW, 0f, p1.x),
                    new Vector3(halfW, p1.y, p1.x), new Vector3(halfW, p0.y, p0.x), Vector3.right, sideUv);
                b.Quad(new Vector3(-halfW, 0f, p0.x), new Vector3(-halfW, 0f, p1.x),
                    new Vector3(-halfW, p1.y, p1.x), new Vector3(-halfW, p0.y, p0.x), Vector3.left, sideUv);
            }
            float zEnd = pts[pts.Count - 1].x;
            float hEnd = pts[pts.Count - 1].y;
            b.Quad(new Vector3(-halfW, 0f, 0f), new Vector3(halfW, 0f, 0f),
                new Vector3(halfW, 0f, zEnd), new Vector3(-halfW, 0f, zEnd), Vector3.down, LowPolyBuilder.FullUv);
            b.Quad(new Vector3(-halfW, 0f, zEnd), new Vector3(halfW, 0f, zEnd),
                new Vector3(halfW, hEnd, zEnd), new Vector3(-halfW, hEnd, zEnd), Vector3.forward, LowPolyBuilder.FullUv);
            return b.ToMesh("Mesh_QuarterPipe");
        }

        // Regal na deski 1.6 x 1.8 x 0.4, pivot: srodek X, dol Y=0, srodek Z. Front w kierunku -Z.
        private static Mesh BuildDeckRack()
        {
            LowPolyBuilder b = new LowPolyBuilder();
            Vector4 uv = new Vector4(0f, 0f, 1f, 0.25f);
            b.Box(new Vector3(-0.79f, 0.9f, 0f), new Vector3(0.06f, 1.8f, 0.4f), Quaternion.identity, uv);
            b.Box(new Vector3(0.79f, 0.9f, 0f), new Vector3(0.06f, 1.8f, 0.4f), Quaternion.identity, uv);
            b.Box(new Vector3(0f, 0.9f, 0.19f), new Vector3(1.52f, 1.8f, 0.02f), Quaternion.identity, uv);
            float[] shelfY = { 0.3f, 0.9f, 1.5f };
            for (int s = 0; s < shelfY.Length; s++)
            {
                b.Box(new Vector3(0f, shelfY[s], 0f), new Vector3(1.52f, 0.04f, 0.4f), Quaternion.identity, uv);
                for (int d = 0; d < 6; d++)
                {
                    float x = -0.62f + d * 0.248f;
                    b.Box(new Vector3(x, shelfY[s] + 0.02f + 0.38f, -0.02f), new Vector3(0.21f, 0.76f, 0.02f),
                        Quaternion.identity, new Vector4(0f, 0f, 0.5f, 1f));
                }
            }
            return b.ToMesh("Mesh_DeckRack");
        }

        // Lada sklepowa 2.6 x 1.1 x 0.8 z kasa, pivot: srodek X/Z, dol Y=0. Front w kierunku -Z.
        private static Mesh BuildCounter()
        {
            LowPolyBuilder b = new LowPolyBuilder();
            Vector4 uv = new Vector4(0f, 0f, 2f, 0.5f);
            b.Box(new Vector3(0f, 0.475f, 0f), new Vector3(2.4f, 0.95f, 0.6f), Quaternion.identity, uv);
            b.Box(new Vector3(0f, 0.99f, 0f), new Vector3(2.6f, 0.08f, 0.8f), Quaternion.identity, uv);
            b.Box(new Vector3(0.7f, 1.17f, 0.05f), new Vector3(0.45f, 0.28f, 0.35f), Quaternion.identity, uv);
            b.Box(new Vector3(0.7f, 1.36f, 0.12f), new Vector3(0.40f, 0.10f, 0.20f),
                Quaternion.Euler(-25f, 0f, 0f), uv);
            return b.ToMesh("Mesh_Counter");
        }

        // Okragly podest: promien 1.15 -> 1.0, wysokosc 0.2, pivot: srodek podstawy.
        private static Mesh BuildPodium()
        {
            LowPolyBuilder b = new LowPolyBuilder();
            b.Cylinder(new Vector3(0f, 0.1f, 0f), 1.15f, 1.0f, 0.2f, 16, Quaternion.identity,
                new Vector4(0f, 0f, 4f, 0.2f), new Vector4(0f, 0f, 1f, 1f));
            return b.ToMesh("Mesh_Podium");
        }

        // Panel pod graffiti 3.2 x 1.6 (tekstura na scianie -Z), pivot: srodek.
        private static Mesh BuildGraffitiPanel()
        {
            LowPolyBuilder b = new LowPolyBuilder();
            b.Box(Vector3.zero, new Vector3(3.2f, 1.6f, 0.03f), Quaternion.identity, LowPolyBuilder.FullUv);
            return b.ToMesh("Mesh_Shop_GraffitiPanel");
        }

        // Neonowy szyld 1.8 x 0.7: rama + ukosna kreska, pivot: srodek.
        private static Mesh BuildNeonSign()
        {
            LowPolyBuilder b = new LowPolyBuilder();
            const float w = 1.8f;
            const float h = 0.7f;
            const float bar = 0.07f;
            const float depth = 0.05f;
            Vector4 uv = LowPolyBuilder.FullUv;
            b.Box(new Vector3(0f, h * 0.5f - bar * 0.5f, 0f), new Vector3(w, bar, depth), Quaternion.identity, uv);
            b.Box(new Vector3(0f, -h * 0.5f + bar * 0.5f, 0f), new Vector3(w, bar, depth), Quaternion.identity, uv);
            b.Box(new Vector3(w * 0.5f - bar * 0.5f, 0f, 0f), new Vector3(bar, h - 2f * bar, depth), Quaternion.identity, uv);
            b.Box(new Vector3(-w * 0.5f + bar * 0.5f, 0f, 0f), new Vector3(bar, h - 2f * bar, depth), Quaternion.identity, uv);
            b.Box(Vector3.zero, new Vector3(w * 0.62f, bar, depth), Quaternion.Euler(0f, 0f, 18f), uv);
            return b.ToMesh("Mesh_Shop_NeonSign");
        }

        // ----------------------------------------------------------------- postac

        // Odpowiednik prymitywu Capsule (promien 0.5, wysokosc 2), 8 segmentow.
        private static Mesh BuildCharCapsule()
        {
            List<Vector2> profile = new List<Vector2>();
            for (int j = 0; j <= 3; j++)
            {
                float a = Mathf.Deg2Rad * (-90f + 30f * j);
                profile.Add(new Vector2(0.5f * Mathf.Cos(a), -0.5f + 0.5f * Mathf.Sin(a)));
            }
            for (int j = 0; j <= 3; j++)
            {
                float a = Mathf.Deg2Rad * (30f * j);
                profile.Add(new Vector2(0.5f * Mathf.Cos(a), 0.5f + 0.5f * Mathf.Sin(a)));
            }
            LowPolyBuilder b = new LowPolyBuilder();
            b.Lathe(profile, 8, Vector3.zero, Quaternion.identity, LowPolyBuilder.FullUv);
            return b.ToMesh("Mesh_Char_Capsule");
        }

        // Odpowiednik prymitywu Sphere (srednica 1), 8 segmentow x 6 pierscieni.
        private static Mesh BuildCharSphere()
        {
            LowPolyBuilder b = new LowPolyBuilder();
            b.Sphere(Vector3.zero, 0.5f, 8, 6, LowPolyBuilder.FullUv);
            return b.ToMesh("Mesh_Char_Sphere");
        }

        // ----------------------------------------------------------------- ekwipunek
        // Czapki modelowane w ukladzie HatSlot: poczatek = srodek czaszki, +Z = przod.

        private static Mesh BuildBeanie()
        {
            List<Vector2> profile = new List<Vector2>();
            profile.Add(new Vector2(0.150f, -0.03f));
            profile.Add(new Vector2(0.158f, -0.02f));
            profile.Add(new Vector2(0.158f, 0.04f));
            float[] angles = { 15f, 35f, 55f, 75f, 90f };
            for (int i = 0; i < angles.Length; i++)
            {
                float a = Mathf.Deg2Rad * angles[i];
                profile.Add(new Vector2(0.15f * Mathf.Cos(a), 0.05f + 0.15f * Mathf.Sin(a)));
            }
            LowPolyBuilder b = new LowPolyBuilder();
            b.Lathe(profile, 8, Vector3.zero, Quaternion.identity, LowPolyBuilder.FullUv);
            b.Sphere(new Vector3(0f, 0.215f, 0f), 0.032f, 6, 4, LowPolyBuilder.FullUv);
            return b.ToMesh("Mesh_Hat_Beanie");
        }

        private static Mesh BuildSnapback()
        {
            List<Vector2> profile = new List<Vector2>();
            float[] angles = { -10f, 10f, 30f, 50f, 70f, 90f };
            for (int i = 0; i < angles.Length; i++)
            {
                float a = Mathf.Deg2Rad * angles[i];
                profile.Add(new Vector2(0.15f * Mathf.Cos(a), 0.04f + 0.15f * Mathf.Sin(a)));
            }
            LowPolyBuilder b = new LowPolyBuilder();
            b.Lathe(profile, 8, Vector3.zero, Quaternion.identity, LowPolyBuilder.FullUv);
            // daszek do tylu (-Z)
            b.Sector(new Vector3(0f, 0.02f, 0f), 0.25f, 200f, 340f, 5, 0.012f, LowPolyBuilder.FullUv);
            return b.ToMesh("Mesh_Hat_Snapback");
        }

        private static Mesh BuildHelmet()
        {
            List<Vector2> profile = new List<Vector2>();
            float[] angles = { -40f, -15f, 10f, 35f, 60f, 80f, 90f };
            for (int i = 0; i < angles.Length; i++)
            {
                float a = Mathf.Deg2Rad * angles[i];
                profile.Add(new Vector2(0.158f * Mathf.Cos(a), 0.03f + 0.158f * Mathf.Sin(a)));
            }
            LowPolyBuilder b = new LowPolyBuilder();
            b.Lathe(profile, 8, Vector3.zero, Quaternion.identity, LowPolyBuilder.FullUv);
            // przedni daszek (+Z) i nauszniki
            b.Sector(new Vector3(0f, 0.06f, 0f), 0.24f, 35f, 145f, 4, 0.012f, LowPolyBuilder.FullUv);
            b.Box(new Vector3(0.155f, -0.03f, 0f), new Vector3(0.03f, 0.10f, 0.10f), Quaternion.identity, LowPolyBuilder.FullUv);
            b.Box(new Vector3(-0.155f, -0.03f, 0f), new Vector3(0.03f, 0.10f, 0.10f), Quaternion.identity, LowPolyBuilder.FullUv);
            return b.ToMesh("Mesh_Hat_Helmet");
        }

        // Deska w ukladzie BoardSlot: dlugosc wzdluz X, kola dotykaja y=0, gorna powierzchnia decka y=0.085.
        // Jeden mesh i jeden material: kolor z palety 8x1 (0 spod decka, 1 grip, 2 trucki, 3 kola, 4 akcent).
        private static Mesh BuildBoard(float halfLength, float tailLength, float tailDeg, float wheelRadius, bool stripe)
        {
            const int paletteCount = 8;
            Vector4 uvDeck = LowPolyBuilder.Texel(0, paletteCount);
            Vector4 uvGrip = LowPolyBuilder.Texel(1, paletteCount);
            Vector4 uvTruck = LowPolyBuilder.Texel(2, paletteCount);
            Vector4 uvWheel = LowPolyBuilder.Texel(3, paletteCount);
            Vector4 uvAccent = LowPolyBuilder.Texel(4, paletteCount);

            const float deckThick = 0.02f;
            const float deckCenterY = 0.075f;
            const float deckWidth = 0.21f;
            float flat = halfLength - tailLength;
            float rad = Mathf.Deg2Rad * tailDeg;

            LowPolyBuilder b = new LowPolyBuilder();
            // deck: srodek i dwa kicktaile
            b.Box(new Vector3(0f, deckCenterY, 0f), new Vector3(flat * 2f, deckThick, deckWidth),
                Quaternion.identity, uvDeck, uvGrip, uvDeck);
            float cx = flat + tailLength * 0.5f * Mathf.Cos(rad);
            float cy = deckCenterY + tailLength * 0.5f * Mathf.Sin(rad);
            b.Box(new Vector3(cx, cy, 0f), new Vector3(tailLength, deckThick, deckWidth),
                Quaternion.Euler(0f, 0f, tailDeg), uvDeck, uvGrip, uvDeck);
            b.Box(new Vector3(-cx, cy, 0f), new Vector3(tailLength, deckThick, deckWidth),
                Quaternion.Euler(0f, 0f, -tailDeg), uvDeck, uvGrip, uvDeck);

            if (stripe)
            {
                b.Box(new Vector3(0f, deckCenterY - deckThick * 0.5f - 0.001f, 0f),
                    new Vector3(flat * 2f, 0.002f, deckWidth * 0.3f), Quaternion.identity, uvAccent);
            }

            // trucki i kola
            float truckX = flat * 0.75f;
            float axleY = wheelRadius;
            float truckTop = deckCenterY - deckThick * 0.5f;
            for (int s = -1; s <= 1; s += 2)
            {
                float x = truckX * s;
                // podstawa + hanger
                b.Box(new Vector3(x, truckTop - 0.008f, 0f), new Vector3(0.06f, 0.016f, 0.10f), Quaternion.identity, uvTruck);
                b.Box(new Vector3(x, (truckTop + axleY) * 0.5f - 0.004f, 0f),
                    new Vector3(0.04f, truckTop - axleY - 0.008f, 0.06f), Quaternion.identity, uvTruck);
                // os
                b.Cylinder(new Vector3(x, axleY, 0f), 0.007f, 0.007f, 0.17f, 6,
                    Quaternion.Euler(90f, 0f, 0f), uvTruck, uvTruck);
                // kola
                for (int w = -1; w <= 1; w += 2)
                {
                    b.Cylinder(new Vector3(x, axleY, 0.085f * w), wheelRadius, wheelRadius, 0.028f, 8,
                        Quaternion.Euler(90f, 0f, 0f), uvWheel, uvWheel);
                }
            }
            return b.ToMesh(stripe ? "Mesh_Board_Pro" : "Mesh_Board_Standard");
        }
    }
}
#endif
