using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Start menu: "Start game" button, and "Restart" after game over
// along with score summary.
// Click/touch detection directly on button rectangle
// (Input System), without EventSystem - UI Input System module without
// assigned action asset did not generate click events.
public class GameMenu : MonoBehaviour
{
    private PlayerMovement player;
    private StoneSpawner spawner;
    private BonusSpawner bonusSpawner;
    private GameObject overlay;
    private RectTransform buttonRect;
    private Text titleText;
    private Text scoreText;
    private Text buttonLabel;
    private bool menuVisible;

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        spawner = FindAnyObjectByType<StoneSpawner>();
        bonusSpawner = FindAnyObjectByType<BonusSpawner>();

        CreateMenu();
        ShowStartMenu();
    }

    void Update()
    {
        if (player == null)
        {
            return;
        }

        if (menuVisible && ButtonClicked())
        {
            StartGame();
            return;
        }

        if (!menuVisible && player.GameOver)
        {
            ShowGameOverMenu();
        }
    }

    // Returns screen position of click (mouse or touch) in this frame
    private Vector2? ClickPosition()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            return Touchscreen.current.primaryTouch.position.ReadValue();
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return Mouse.current.position.ReadValue();
        }

        return null;
    }

    private bool ButtonClicked()
    {
        Vector2? position = ClickPosition();
        if (position == null)
        {
            return false;
        }

        return RectTransformUtility.RectangleContainsScreenPoint(buttonRect, position.Value, null);
    }

    private static bool PointInButton(RectTransform rect, Vector2 screenPosition)
    {
        if (rect == null)
        {
            return false;
        }

        return RectTransformUtility.RectangleContainsScreenPoint(rect, screenPosition, null);
    }

    private void CreateMenu()
    {
        GameObject canvasGO = new GameObject("CanvasMenu", typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);

        overlay = new GameObject("MainMenu", typeof(Image));
        RectTransform background = (RectTransform)overlay.transform;
        background.SetParent(canvasGO.transform, false);
        background.anchorMin = Vector2.zero;
        background.anchorMax = Vector2.one;
        background.offsetMin = Vector2.zero;
        background.offsetMax = Vector2.zero;
        overlay.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.08f, 0.85f);

        titleText = CreateText(overlay.transform, "TitleText",
            new Vector2(0.5f, 0.8f), new Vector2(0.5f, 0.5f), Vector2.zero, 72, TextAnchor.MiddleCenter);

        scoreText = CreateText(overlay.transform, "ScoreText",
            new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.5f), Vector2.zero, 44, TextAnchor.MiddleCenter);

        GameObject buttonGO = new GameObject("StartButton", typeof(Image));
        buttonRect = (RectTransform)buttonGO.transform;
        buttonRect.SetParent(overlay.transform, false);
        buttonRect.anchorMin = new Vector2(0.5f, 0.4f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.4f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = Vector2.zero;
        buttonRect.sizeDelta = new Vector2(620f, 140f);
        buttonGO.GetComponent<Image>().color = new Color(0.16f, 0.55f, 0.24f, 1f);

        buttonLabel = CreateText(buttonRect, "ButtonLabel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 46, TextAnchor.MiddleCenter);
    }

    private void ShowStartMenu()
    {
        titleText.text = "Ucieczka przed kamieniami";
        scoreText.gameObject.SetActive(false);
        buttonLabel.text = "Rozpocznij gre";
        ShowOverlay();
    }

    private void ShowGameOverMenu()
    {
        titleText.text = "Koniec gry";
        scoreText.gameObject.SetActive(true);
        scoreText.text = "Czas: " + GameLogic.FormatTime(player.GameTime)
            + "   |   " + GameLogic.PointsText(player.Points);
        buttonLabel.text = "Rozpocznij ponownie";
        ShowOverlay();
    }

    private void ShowOverlay()
    {
        Time.timeScale = 0f;
        menuVisible = true;
        overlay.SetActive(true);
    }

    private void StartGame()
    {
        if (player != null)
        {
            player.ResetState();
        }

        if (spawner != null)
        {
            spawner.Reset();
            spawner.ReleaseAll();
        }

        foreach (GameObject projectile in GameObject.FindGameObjectsWithTag("Projectile"))
        {
            Destruction.DestroyObject(projectile);
        }

        if (bonusSpawner != null)
        {
            bonusSpawner.ReturnAll();
            bonusSpawner.Reset();
        }

        overlay.SetActive(false);
        menuVisible = false;
        Time.timeScale = 1f;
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
        rect.sizeDelta = new Vector2(900f, fontSize + 50f);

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
