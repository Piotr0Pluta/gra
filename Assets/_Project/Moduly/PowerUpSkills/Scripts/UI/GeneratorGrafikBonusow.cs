using UnityEngine;

namespace Game.UI
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class GeneratorGrafikBonusow
    {
        private static Texture2D teksturaKola;
        private static Sprite spriteKola;

        private static Texture2D[] teksturyZnakow = new Texture2D[3];
        private static Sprite[] spriteZnakow = new Sprite[3];

        public static Sprite Kolo
        {
            get
            {
                if (spriteKola == null)
                {
                    GenerujKolo();
                }
                return spriteKola;
            }
        }

        public static Sprite Znak(TypBonusu typ)
        {
            int index = (int)typ;
            if (index < 0 || index >= 3 || spriteZnakow[index] == null)
            {
                GenerujZnak(typ);
            }
            return spriteZnakow[index];
        }

        private static void GenerujKolo()
        {
            teksturaKola = new Texture2D(128, 128, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color32[] piksele = new Color32[128 * 128];
            float srodek = 63.5f;
            float promien = 0.48f * 128f;

            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    float dx = x - srodek;
                    float dy = y - srodek;
                    float odleglosc = Mathf.Sqrt(dx * dx + dy * dy);

                    if (odleglosc <= promien)
                    {
                        piksele[y * 128 + x] = new Color32(255, 255, 255, 255);
                    }
                    else
                    {
                        piksele[y * 128 + x] = new Color32(0, 0, 0, 0);
                    }
                }
            }

            teksturaKola.SetPixels32(piksele);
            teksturaKola.Apply(false, true);

            spriteKola = Sprite.Create(teksturaKola, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        private static void GenerujZnak(TypBonusu typ)
        {
            int index = (int)typ;
            if (index < 0 || index >= 3)
            {
                return;
            }

            // Wczytaj sprite z Resources (PNG z renderu 3D)
            Sprite sprite = null;
            switch (typ)
            {
                case TypBonusu.Pistolet:
                    sprite = Resources.Load<Sprite>("UI/Ikona_Pistolet");
                    break;
                case TypBonusu.OchronaZycia:
                    sprite = Resources.Load<Sprite>("UI/Ikona_Ochrona");
                    break;
                case TypBonusu.Spowolnienie:
                    sprite = Resources.Load<Sprite>("UI/Ikona_Spowolnienie");
                    break;
            }

            if (sprite != null && sprite.texture != null)
            {
                teksturyZnakow[index] = sprite.texture;
                spriteZnakow[index] = sprite;
            }
        }
    }
}