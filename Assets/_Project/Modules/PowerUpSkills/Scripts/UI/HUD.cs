using UnityEngine.Serialization;
using UnityEngine;
using UnityEngine.UI;
using Game.Data;
using Game.UI;

namespace Game
{
    // Top bar with own background: lives, points and game time.
    // Below bar, on right side, column of circles with bonus countdown.
    public class HUD : MonoBehaviour
    {
        private PlayerMovement player;
        private Text livesText;
        private Text pointsText;
        private Text timeText;

        [FormerlySerializedAs("konfiguracja")] [SerializeField] private BonusConfig config;

        private RectTransform bonusColumn;
        private BonusIndicator pistolIndicator;
        private BonusIndicator protectionIndicator;
        private BonusIndicator slowdownIndicator;

        private string previousLivesText;
        private string previousPointsText;
        private int previousDecimalSeconds;

        void Start()
        {
            player = FindAnyObjectByType<PlayerMovement>();

            if (config == null)
            {
                Debug.LogError("HUD: Missing bonus configuration.", this);
                return;
            }

            GameObject canvasGO = new GameObject("CanvasGame", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5;

            CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);

            GameObject barGO = new GameObject("TopBar", typeof(Image));
            RectTransform bar = (RectTransform)barGO.transform;
            bar.SetParent(canvasGO.transform, false);
            bar.anchorMin = new Vector2(0f, 1f);
            bar.anchorMax = new Vector2(1f, 1f);
            bar.pivot = new Vector2(0.5f, 1f);
            bar.anchoredPosition = Vector2.zero;
            bar.sizeDelta = new Vector2(0f, 85f);

            Image background = barGO.GetComponent<Image>();
            background.color = new Color(0.05f, 0.05f, 0.08f, 0.85f);

            livesText = CreateText(bar, "LivesText",
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(40f, 0f), 40, TextAnchor.MiddleLeft);
            pointsText = CreateText(bar, "PointsText",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 44, TextAnchor.MiddleCenter);
            timeText = CreateText(bar, "TimeText",
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-40f, 0f), 40, TextAnchor.MiddleRight);

            CreateBonusColumn(canvasGO.transform);
        }

        private void CreateBonusColumn(Transform canvasRoot)
        {
            GameObject safeAreaGO = new GameObject("SafeArea");
            safeAreaGO.transform.SetParent(canvasRoot, false);
            Game.UI.SafeArea safeArea = safeAreaGO.AddComponent<Game.UI.SafeArea>();

            GameObject columnGO = new GameObject("BonusColumn");
            columnGO.transform.SetParent(safeAreaGO.transform, false);
            columnGO.AddComponent<Canvas>();
            columnGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            columnGO.AddComponent<GraphicRaycaster>();

            bonusColumn = columnGO.GetComponent<RectTransform>();

            RectTransform columnRect = columnGO.GetComponent<RectTransform>();
            columnRect.anchorMin = new Vector2(1f, 0.5f);
            columnRect.anchorMax = new Vector2(1f, 0.5f);
            columnRect.pivot = new Vector2(1f, 0.5f);
            columnRect.sizeDelta = new Vector2(80f, 380f);
            columnRect.anchoredPosition = new Vector2(-20f, -35f);

            Font font = GetFont();

            pistolIndicator = BonusIndicator.Create(columnRect, "Pistol", config.Describe(BonusType.Pistol).iconUI, font);
            protectionIndicator = BonusIndicator.Create(columnRect, "Protection", config.Describe(BonusType.LifeProtection).iconUI, font);
            slowdownIndicator = BonusIndicator.Create(columnRect, "Slowdown", config.Describe(BonusType.Slowdown).iconUI, font);

            protectionIndicator.SetSignOffset(new Vector2(0f, -5f));

            ((RectTransform)pistolIndicator.transform).anchoredPosition = new Vector2(0f, 95f);
            ((RectTransform)protectionIndicator.transform).anchoredPosition = new Vector2(0f, 0f);
            ((RectTransform)slowdownIndicator.transform).anchoredPosition = new Vector2(0f, -95f);
        }

        void Update()
        {
            if (player == null)
            {
                return;
            }

            UpdateTopBar(player.Lives, player.Points, player.GameTime);

            BonusState bonuses = player.Bonuses;
            if (bonuses == null || bonusColumn == null)
            {
                return;
            }

            pistolIndicator.Set(
                bonuses.PistolActive,
                BonusLogic.AmmoFraction(bonuses.Ammo),
                bonuses.Ammo,
                config.ActiveColor,
                config.InactiveColor,
                config.Describe(BonusType.Pistol).signColor,
                config.InactiveSignColor
            );

            protectionIndicator.Set(
                bonuses.ProtectionActive,
                BonusLogic.RemainingTimeFraction(bonuses.RemainingProtectionTime, BonusLogic.LifeProtectionTime, bonuses.MaxProtectionTime),
                Mathf.CeilToInt(bonuses.RemainingProtectionTime),
                config.ActiveColor,
                config.InactiveColor,
                config.Describe(BonusType.LifeProtection).signColor,
                config.InactiveSignColor
            );

            slowdownIndicator.Set(
                bonuses.SlowdownActive,
                BonusLogic.RemainingTimeFraction(bonuses.RemainingSlowdownTime, BonusLogic.TrackSlowdownTime, bonuses.MaxSlowdownTime),
                Mathf.CeilToInt(bonuses.RemainingSlowdownTime),
                config.ActiveColor,
                config.InactiveColor,
                config.Describe(BonusType.Slowdown).signColor,
                config.InactiveSignColor
            );
        }

        private void UpdateTopBar(int lives, int points, float time)
        {
            string newLivesText = GameLogic.LivesText(lives, GameLogic.StartingLives);
            string newPointsText = GameLogic.PointsText(points);
            int newDecimalSeconds = (int)(time * 10f);

            if (newLivesText != previousLivesText)
            {
                livesText.text = newLivesText;
                previousLivesText = newLivesText;
            }

            if (newPointsText != previousPointsText)
            {
                pointsText.text = newPointsText;
                previousPointsText = newPointsText;
            }

            if (newDecimalSeconds != previousDecimalSeconds)
            {
                timeText.text = "Czas: " + GameLogic.FormatTime(time);
                previousDecimalSeconds = newDecimalSeconds;
            }
        }

        private Text CreateText(
            Transform parent,
            string name,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 position,
            int fontSize,
            TextAnchor alignment)
        {
            GameObject go = new GameObject(name, typeof(Text));
            RectTransform rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(500f, fontSize + 40f);

            Text text = go.GetComponent<Text>();
            text.font = GetFont();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Font GetFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            return font;
        }
    }
}