using UnityEngine;

namespace Game.UI
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class BonusGraphicsGenerator
    {
        private static Texture2D circleTexture;
        private static Sprite circleSprite;

        private static Texture2D[] signTextures = new Texture2D[3];
        private static Sprite[] signSprites = new Sprite[3];

        public static Sprite Circle
        {
            get
            {
                if (circleSprite == null)
                {
                    GenerateCircle();
                }
                return circleSprite;
            }
        }

        public static Sprite Sign(BonusType type)
        {
            int index = (int)type;
            if (index < 0 || index >= 3 || signSprites[index] == null)
            {
                GenerateSign(type);
            }
            return signSprites[index];
        }

        private static void GenerateCircle()
        {
            circleTexture = new Texture2D(128, 128, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color32[] pixels = new Color32[128 * 128];
            float center = 63.5f;
            float radius = 0.48f * 128f;

            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < 128; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    if (distance <= radius)
                    {
                        pixels[y * 128 + x] = new Color32(255, 255, 255, 255);
                    }
                    else
                    {
                        pixels[y * 128 + x] = new Color32(0, 0, 0, 0);
                    }
                }
            }

            circleTexture.SetPixels32(pixels);
            circleTexture.Apply(false, true);

            circleSprite = Sprite.Create(circleTexture, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        private static void GenerateSign(BonusType type)
        {
            int index = (int)type;
            if (index < 0 || index >= 3)
            {
                return;
            }

            // Load sprite from Resources (PNG from 3D render)
            Sprite sprite = null;
            switch (type)
            {
                case BonusType.Pistol:
                    sprite = Resources.Load<Sprite>("UI/Icon_Pistol");
                    break;
                case BonusType.LifeProtection:
                    sprite = Resources.Load<Sprite>("UI/Icon_Protection");
                    break;
                case BonusType.Slowdown:
                    sprite = Resources.Load<Sprite>("UI/Icon_Slowdown");
                    break;
            }

            if (sprite != null && sprite.texture != null)
            {
                signTextures[index] = sprite.texture;
                signSprites[index] = sprite;
            }
        }
    }
}
