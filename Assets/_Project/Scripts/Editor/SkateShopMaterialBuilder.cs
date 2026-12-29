#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    // Generuje male tekstury proceduralne (filtr Point, styl PS1) i materialy URP/Lit z GPU Instancing.
    public static class SkateShopMaterialBuilder
    {
        private const string LitShader = "Universal Render Pipeline/Lit";

        [MenuItem("Game/SkateShop/Generate Materials")]
        public static void BuildAll()
        {
            SkateShopPaths.EnsureFolder(SkateShopPaths.Materials);
            SkateShopPaths.EnsureFolder(SkateShopPaths.Textures);

            if (Shader.Find(LitShader) == null)
            {
                Debug.LogError("SkateShopMaterialBuilder: brak shadera " + LitShader);
                return;
            }

            // Tekstury
            Texture2D wood = SaveTexture("Tex_Shop_Wood", 64, 64, WoodPixel, TextureWrapMode.Repeat);
            Texture2D concrete = SaveTexture("Tex_Shop_Concrete", 32, 32, ConcretePixel, TextureWrapMode.Repeat);
            Texture2D graffiti = SaveTexture("Tex_Shop_Graffiti", 128, 64, GraffitiPixel, TextureWrapMode.Clamp);
            Texture2D plaid = SaveTexture("Tex_Outfit_Flannel", 16, 16, PlaidPixel, TextureWrapMode.Repeat);
            Texture2D jersey = SaveTexture("Tex_Outfit_ProJersey", 8, 8, JerseyPixel, TextureWrapMode.Repeat);

            // Otoczenie
            Lit("M_Shop_Wood", Color.white, wood, Vector2.one, Color.black);
            Lit("M_Shop_WoodDark", new Color(0.55f, 0.50f, 0.58f), wood, Vector2.one, Color.black);
            Lit("M_Shop_Concrete", Color.white, concrete, Vector2.one, Color.black);
            Lit("M_Shop_Graffiti", Color.white, graffiti, Vector2.one, Color.black);
            Lit("M_Shop_NeonPink", new Color(0.10f, 0.01f, 0.06f), null, Vector2.one,
                new Color(1.0f, 0.10f, 0.60f) * 1.6f);
            Lit("M_Shop_NeonGreen", new Color(0.02f, 0.10f, 0.04f), null, Vector2.one,
                new Color(0.20f, 1.0f, 0.30f) * 1.6f);

            // Postac
            Lit("M_Char_Skin", new Color(0.87f, 0.67f, 0.52f), null, Vector2.one, Color.black);
            Lit("M_Char_Hair", new Color(0.20f, 0.14f, 0.10f), null, Vector2.one, Color.black);

            // Deski: paleta 8x1 (0 spod decka, 1 grip, 2 trucki, 3 kola, 4 akcent)
            BoardMaterial("Garage", new Color(0.15f, 0.75f, 0.85f), new Color(0.70f, 0.70f, 0.75f),
                new Color(0.95f, 0.90f, 0.20f), new Color(0.95f, 0.20f, 0.65f));
            BoardMaterial("Flame", new Color(0.95f, 0.30f, 0.08f), new Color(0.70f, 0.70f, 0.75f),
                new Color(1.00f, 0.80f, 0.10f), new Color(1.00f, 0.85f, 0.10f));
            BoardMaterial("GoldPro", new Color(0.95f, 0.75f, 0.15f), new Color(0.85f, 0.85f, 0.90f),
                new Color(0.10f, 0.10f, 0.10f), new Color(0.90f, 0.10f, 0.50f));

            // Czapki
            Lit("M_Hat_Beanie", new Color(0.95f, 0.45f, 0.10f), null, Vector2.one, Color.black);
            Lit("M_Hat_Snapback", new Color(0.10f, 0.80f, 0.45f), null, Vector2.one, Color.black);
            Lit("M_Hat_Helmet", new Color(0.85f, 0.85f, 0.92f), null, Vector2.one, Color.black);

            // Ubrania
            Lit("M_Outfit_Basic_Shirt", new Color(0.16f, 0.50f, 0.90f), null, Vector2.one, Color.black);
            Lit("M_Outfit_Basic_Pants", new Color(0.95f, 0.55f, 0.12f), null, Vector2.one, Color.black);
            Lit("M_Outfit_Basic_Shoes", new Color(0.13f, 0.13f, 0.16f), null, Vector2.one, Color.black);

            Lit("M_Outfit_Flannel_Shirt", Color.white, plaid, new Vector2(3f, 3f), Color.black);
            Lit("M_Outfit_Flannel_Pants", new Color(0.45f, 0.42f, 0.28f), null, Vector2.one, Color.black);
            Lit("M_Outfit_Flannel_Shoes", new Color(0.85f, 0.85f, 0.80f), null, Vector2.one, Color.black);

            Lit("M_Outfit_Pro_Shirt", Color.white, jersey, new Vector2(1f, 3f), Color.black);
            Lit("M_Outfit_Pro_Pants", new Color(0.10f, 0.10f, 0.14f), null, Vector2.one, Color.black);
            Lit("M_Outfit_Pro_Shoes", new Color(0.30f, 0.95f, 0.40f), null, Vector2.one, Color.black);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("SkateShopMaterialBuilder: materialy i tekstury wygenerowane.");
        }

        // ----------------------------------------------------------------- materialy

        private static Material Lit(string name, Color color, Texture2D map, Vector2 tiling, Color emission)
        {
            string path = SkateShopPaths.Materials + "/" + name + ".mat";
            Shader shader = Shader.Find(LitShader);
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool isNew = m == null;
            if (isNew)
            {
                m = new Material(shader);
                m.name = name;
            }
            m.shader = shader;
            m.SetColor("_BaseColor", color);
            m.SetTexture("_BaseMap", map);
            m.SetTextureScale("_BaseMap", tiling);
            m.SetFloat("_Smoothness", 0f);
            m.SetFloat("_Metallic", 0f);
            m.SetFloat("_SpecularHighlights", 0f);
            m.SetFloat("_EnvironmentReflections", 0f);
            m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            m.enableInstancing = true;

            if (emission.maxColorComponent > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission);
                // URP wlacza _EMISSION tylko przy fladze RealtimeDirectEmission (BaseShaderGUI.SetMaterialKeywords).
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            }
            else
            {
                m.DisableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", Color.black);
            }

            if (isNew)
            {
                AssetDatabase.CreateAsset(m, path);
            }
            else
            {
                EditorUtility.SetDirty(m);
            }
            return m;
        }

        private static void BoardMaterial(string suffix, Color deck, Color trucks, Color wheels, Color accent)
        {
            Color grip = new Color(0.10f, 0.10f, 0.12f);
            Color[] palette = { deck, grip, trucks, wheels, accent, deck, deck, deck };
            Texture2D tex = SaveTexture("Tex_Board_" + suffix, 8, 1,
                delegate (int x, int y) { return palette[x]; }, TextureWrapMode.Clamp);
            Lit("M_Board_" + suffix, Color.white, tex, Vector2.one, Color.black);
        }

        // ----------------------------------------------------------------- tekstury

        private delegate Color PixelFunc(int x, int y);

        private static Texture2D SaveTexture(string name, int w, int h, PixelFunc pixel, TextureWrapMode wrap)
        {
            string path = SkateShopPaths.Textures + "/" + name + ".png";
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color32[] data = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    data[y * w + x] = pixel(x, y);
                }
            }
            tex.SetPixels32(data);
            tex.Apply();
            File.WriteAllBytes(Path.GetFullPath(path), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.wrapMode = wrap;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static float Hash(int n)
        {
            float s = Mathf.Sin(n * 12.9898f) * 43758.5453f;
            return s - Mathf.Floor(s);
        }

        // 4 deski w pionie (po 16 px), deski biegna wzdluz osi U.
        private static Color WoodPixel(int x, int y)
        {
            int plank = y / 16;
            float tone = 0.80f + 0.20f * Hash(plank * 7 + 1);
            float grain = 0.06f * Mathf.Sin(x * 0.35f + plank * 2.1f + (y % 16) * 0.9f);
            Color c = new Color(0.66f, 0.46f, 0.28f) * (tone + grain);
            if (y % 16 == 0)
            {
                c *= 0.45f;
            }
            if (x == (plank * 23 + 9) % 64)
            {
                c *= 0.5f;
            }
            c.a = 1f;
            return c;
        }

        private static Color ConcretePixel(int x, int y)
        {
            float v = 0.55f + 0.10f * Hash(x * 131 + y * 17);
            if ((x + y * 2) % 47 == 0)
            {
                v *= 0.6f;
            }
            return new Color(v, v, v * 1.03f, 1f);
        }

        private static Color GraffitiPixel(int x, int y)
        {
            float n = 0.05f * Hash(x * 91 + y * 13);
            Color c = new Color(0.20f + n, 0.20f + n, 0.24f + n, 1f);

            // rozowa chmura
            float d1 = Ellipse(x, y, 34f, 32f, 26f, 18f);
            if (d1 < 1f) { c = new Color(1.0f, 0.15f, 0.65f); }
            else if (d1 < 1.25f) { c = new Color(0.05f, 0.05f, 0.08f); }
            float h1 = Ellipse(x, y, 26f, 38f, 8f, 5f);
            if (h1 < 1f && d1 < 1f) { c = new Color(1.0f, 0.65f, 0.90f); }

            // zielona chmura
            float d2 = Ellipse(x, y, 84f, 26f, 22f, 15f);
            if (d2 < 1f) { c = new Color(0.20f, 1.0f, 0.35f); }
            else if (d2 < 1.25f) { c = new Color(0.05f, 0.05f, 0.08f); }

            // zolte ukosne pasy
            if (x > 100 && y < 30 && ((x + y) % 14) < 4)
            {
                c = new Color(1.0f, 0.90f, 0.15f);
            }

            // cyjanowy prostokat
            if (x >= 96 && x < 122 && y >= 38 && y < 58)
            {
                bool border = x < 98 || x >= 120 || y < 40 || y >= 56;
                c = border ? new Color(0.05f, 0.05f, 0.08f) : new Color(0.15f, 0.85f, 0.95f);
            }
            return c;
        }

        private static float Ellipse(int x, int y, float cx, float cy, float rx, float ry)
        {
            float dx = (x - cx) / rx;
            float dy = (y - cy) / ry;
            return dx * dx + dy * dy;
        }

        // Flanela w kratke 16x16.
        private static Color PlaidPixel(int x, int y)
        {
            Color c = new Color(0.75f, 0.12f, 0.12f, 1f);
            bool v = (x % 16) < 4;
            bool hz = (y % 16) < 4;
            if (v && hz) { c = new Color(0.20f, 0.03f, 0.03f, 1f); }
            else if (v || hz) { c = new Color(0.10f, 0.10f, 0.13f, 1f); }
            else if (((x + y) % 4) == 0) { c *= 0.9f; c.a = 1f; }
            return c;
        }

        // Koszulka druzynowa: fioletowa z neonowo zoltym pasem.
        private static Color JerseyPixel(int x, int y)
        {
            if (y >= 2 && y < 4)
            {
                return new Color(0.98f, 0.85f, 0.10f, 1f);
            }
            return new Color(0.50f, 0.15f, 0.85f, 1f);
        }
    }
}
#endif
