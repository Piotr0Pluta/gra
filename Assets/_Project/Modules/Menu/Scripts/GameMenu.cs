using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Game.Core;
using Game.Obstacles;
using Game.UI;

// Game Menu with countdown and game over panel.
// Click/touch detection directly on button rectangle
// (Input System), without EventSystem - UI Input System module without
// assigned action asset did not generate click events.
public class GameMenu : MonoBehaviour
{
    private PlayerMovement player;
    private StoneSpawner spawner;
    private BarrierSpawner barrierSpawner;
    private BonusSpawner bonusSpawner;
    private GameObject overlay;
    private RectTransform buttonRect;
    private RectTransform restartButtonRect;
    private RectTransform worldMapButtonRect;
    private Text titleText;
    private Text scoreText;
    private Text buttonLabel;
    private Text restartButtonLabel;
    private Text worldMapButtonLabel;
    private Text countdownText;
    private bool menuVisible;
    private bool countdownActive;
    private float countdownTime;
    private int countdownValue;

    // Home button UI
    private RectTransform homeRect;
    private GameObject confirmPanel;
    private RectTransform confirmYesRect;
    private RectTransform confirmNoRect;
    private bool confirmVisible;
    private float timeScaleBeforeConfirm;

    [SerializeField]
    private Sprite homeButtonSprite;

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        spawner = FindAnyObjectByType<StoneSpawner>();
        barrierSpawner = FindAnyObjectByType<BarrierSpawner>();
        bonusSpawner = FindAnyObjectByType<BonusSpawner>();

        CreateMenu();
        ShowCountdown();
    }

    void Update()
    {
        if (player == null)
        {
            return;
        }

        // Read input once per frame
        Vector2? clickPos = ClickPosition();

        // 1. Handle confirmation panel (if open)
        if (confirmVisible && clickPos != null)
        {
            if (PointInButton(confirmYesRect, clickPos.Value))
            {
                GoHome();
                return;
            }
            if (PointInButton(confirmNoRect, clickPos.Value))
            {
                CloseConfirm();
                return;
            }
            // Click outside buttons does nothing
            return;
        }

        // 2. Handle home button
        if (clickPos != null && PointInButton(homeRect, clickPos.Value))
        {
            if (menuVisible)
            {
                // On game over screen: go home immediately
                GoHome();
            }
            else
            {
                // During gameplay: open confirmation
                OpenConfirm();
            }
            return;
        }

        // 3. Original countdown logic
        if (countdownActive)
        {
            countdownTime -= Time.unscaledDeltaTime;
            if (countdownTime <= 0f)
            {
                countdownValue--;
                if (countdownValue > 0)
                {
                    countdownTime = 1f;
                    countdownText.text = countdownValue.ToString();
                }
                else
                {
                    countdownActive = false;
                    Time.timeScale = 1f;
                    countdownText.gameObject.SetActive(false);
                }
            }
            return;
        }

        // 4. Original game over menu logic
        if (menuVisible && ButtonClicked(clickPos))
        {
            StartGame();
            return;
        }

        if (menuVisible && clickPos != null && PointInButton(restartButtonRect, clickPos.Value))
        {
            StartGame();
            return;
        }

        if (menuVisible && clickPos != null && PointInButton(worldMapButtonRect, clickPos.Value))
        {
            GoToMap();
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

    private bool ButtonClicked(Vector2? position)
    {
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

        overlay = new GameObject("GameOverPanel", typeof(Image));
        RectTransform background = (RectTransform)overlay.transform;
        background.SetParent(canvasGO.transform, false);
        background.anchorMin = Vector2.zero;
        background.anchorMax = Vector2.one;
        background.offsetMin = Vector2.zero;
        background.offsetMax = Vector2.zero;
        overlay.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.08f, 0.85f);
        overlay.SetActive(false);

        titleText = CreateText(overlay.transform, "TitleText",
            new Vector2(0.5f, 0.8f), new Vector2(0.5f, 0.5f), Vector2.zero, 72, TextAnchor.MiddleCenter);

        scoreText = CreateText(overlay.transform, "ScoreText",
            new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.5f), Vector2.zero, 44, TextAnchor.MiddleCenter);

        countdownText = CreateText(canvasGO.transform, "CountdownText",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 120, TextAnchor.MiddleCenter);
        countdownText.fontSize = 140;
        countdownText.horizontalOverflow = HorizontalWrapMode.Wrap;
        countdownText.verticalOverflow = VerticalWrapMode.Overflow;
        countdownText.enabled = false;

        // Home button (SafeArea-rooted)
        GameObject safeAreaRootGO = new GameObject("SafeAreaRoot", typeof(RectTransform), typeof(Game.UI.SafeArea));
        RectTransform safeAreaRoot = (RectTransform)safeAreaRootGO.transform;
        safeAreaRoot.SetParent(canvasGO.transform, false);
        safeAreaRoot.anchorMin = Vector2.zero;
        safeAreaRoot.anchorMax = Vector2.one;
        safeAreaRoot.offsetMin = Vector2.zero;
        safeAreaRoot.offsetMax = Vector2.zero;
        safeAreaRoot.sizeDelta = Vector2.zero;

        GameObject homeButtonGO = new GameObject("HomeButton", typeof(Image), typeof(UnityEngine.UI.Button));
        homeRect = (RectTransform)homeButtonGO.transform;
        homeRect.SetParent(safeAreaRootGO.transform, false);
        homeRect.anchorMin = new Vector2(1f, 0f);
        homeRect.anchorMax = new Vector2(1f, 0f);
        homeRect.pivot = new Vector2(1f, 0f);
        homeRect.anchoredPosition = new Vector2(-32f, 32f);
        homeRect.sizeDelta = new Vector2(100f, 100f);
        homeButtonGO.GetComponent<Image>().color = new Color(0.1f, 0.11f, 0.14f, 0.72f);

        // Use homeButtonSprite if assigned, otherwise log warning and use solid background
        Image homeImage = homeButtonGO.GetComponent<Image>();
        if (homeButtonSprite != null)
        {
            homeImage.sprite = homeButtonSprite;
            homeImage.type = Image.Type.Sliced;
            homeImage.pixelsPerUnitMultiplier = 0.5f;
        }
        else
        {
            Debug.LogWarning("GameMenu: homeButtonSprite not assigned. Using solid background.");
        }

        // Create Icon container
        GameObject iconGO = new GameObject("Icon", typeof(RectTransform));
        RectTransform iconRect = (RectTransform)iconGO.transform;
        iconRect.SetParent(homeButtonGO.transform, false);
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.anchoredPosition = Vector2.zero;
        iconRect.sizeDelta = new Vector2(60f, 56f);

        // RoofClip with RectMask2D (pivot bottom, position adjusted)
        GameObject roofClipGO = new GameObject("RoofClip", typeof(RectTransform), typeof(RectMask2D));
        RectTransform roofClipRect = (RectTransform)roofClipGO.transform;
        roofClipRect.SetParent(iconGO.transform, false);
        roofClipRect.anchorMin = new Vector2(0.5f, 0.5f);
        roofClipRect.anchorMax = new Vector2(0.5f, 0.5f);
        roofClipRect.pivot = new Vector2(0.5f, 0f);
        roofClipRect.anchoredPosition = new Vector2(0f, -2f);
        roofClipRect.sizeDelta = new Vector2(60f, 30f);

        // Roof (Image, rotated 45° to form triangle via mask)
        GameObject roofGO = new GameObject("Roof", typeof(Image));
        RectTransform roofRect = (RectTransform)roofGO.transform;
        roofRect.SetParent(roofClipRect, false);
        roofRect.anchorMin = new Vector2(0.5f, 0f);
        roofRect.anchorMax = new Vector2(0.5f, 0f);
        roofRect.pivot = new Vector2(0.5f, 0.5f);
        roofRect.anchoredPosition = Vector2.zero;
        roofRect.sizeDelta = new Vector2(40f, 40f);
        roofRect.localRotation = Quaternion.Euler(0f, 0f, 45f);
        roofGO.GetComponent<Image>().color = new Color(0.93f, 0.94f, 0.96f, 1f);
        roofGO.GetComponent<Image>().raycastTarget = false;

        // Wall (Image)
        GameObject wallGO = new GameObject("Wall", typeof(Image));
        RectTransform wallRect = (RectTransform)wallGO.transform;
        wallRect.SetParent(iconGO.transform, false);
        wallRect.anchorMin = new Vector2(0.5f, 0.5f);
        wallRect.anchorMax = new Vector2(0.5f, 0.5f);
        wallRect.pivot = new Vector2(0.5f, 0.5f);
        wallRect.anchoredPosition = new Vector2(0f, -14f);
        wallRect.sizeDelta = new Vector2(40f, 26f);
        wallGO.GetComponent<Image>().color = new Color(0.93f, 0.94f, 0.96f, 1f);
        wallGO.GetComponent<Image>().raycastTarget = false;

        // Door (Image)
        GameObject doorGO = new GameObject("Door", typeof(Image));
        RectTransform doorRect = (RectTransform)doorGO.transform;
        doorRect.SetParent(iconGO.transform, false);
        doorRect.anchorMin = new Vector2(0.5f, 0.5f);
        doorRect.anchorMax = new Vector2(0.5f, 0.5f);
        doorRect.pivot = new Vector2(0.5f, 0.5f);
        doorRect.anchoredPosition = new Vector2(0f, -19f);
        doorRect.sizeDelta = new Vector2(12f, 16f);
        doorGO.GetComponent<Image>().color = new Color(0.1f, 0.11f, 0.14f, 1f);
        doorGO.GetComponent<Image>().raycastTarget = false;

        // Confirm panel (full screen, half-transparent)
        confirmPanel = new GameObject("ConfirmPanel", typeof(Image));
        RectTransform confirmPanelRect = (RectTransform)confirmPanel.transform;
        confirmPanelRect.SetParent(canvasGO.transform, false);
        confirmPanelRect.anchorMin = Vector2.zero;
        confirmPanelRect.anchorMax = Vector2.one;
        confirmPanelRect.offsetMin = Vector2.zero;
        confirmPanelRect.offsetMax = Vector2.zero;
        confirmPanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.7f);
        confirmPanel.SetActive(false);

        // Confirm text
        GameObject confirmTextGO = new GameObject("ConfirmText", typeof(Text));
        RectTransform confirmTextRect = (RectTransform)confirmTextGO.transform;
        confirmTextRect.SetParent(confirmPanel.transform, false);
        confirmTextRect.anchorMin = new Vector2(0.5f, 0.7f);
        confirmTextRect.anchorMax = new Vector2(0.5f, 0.7f);
        confirmTextRect.pivot = new Vector2(0.5f, 0.5f);
        confirmTextRect.anchoredPosition = Vector2.zero;
        confirmTextRect.sizeDelta = new Vector2(600f, 150f);
        Text confirmText = confirmTextGO.GetComponent<Text>();
        confirmText.font = GetFont();
        confirmText.fontSize = 48;
        confirmText.alignment = TextAnchor.MiddleCenter;
        confirmText.color = Color.white;
        confirmText.text = "Wyjść do menu?\nPostęp biegu zostanie utracony";
        confirmText.horizontalOverflow = HorizontalWrapMode.Wrap;
        confirmText.verticalOverflow = VerticalWrapMode.Overflow;

        // Yes button
        GameObject yesButtonGO = new GameObject("ConfirmYes", typeof(Image));
        confirmYesRect = (RectTransform)yesButtonGO.transform;
        confirmYesRect.SetParent(confirmPanel.transform, false);
        confirmYesRect.anchorMin = new Vector2(0.5f, 0.42f);
        confirmYesRect.anchorMax = new Vector2(0.5f, 0.42f);
        confirmYesRect.pivot = new Vector2(0.5f, 0.5f);
        confirmYesRect.anchoredPosition = new Vector2(-170f, 0f);
        confirmYesRect.sizeDelta = new Vector2(300f, 130f);
        yesButtonGO.GetComponent<Image>().color = new Color(0.16f, 0.55f, 0.24f, 1f);

        Text yesLabel = CreateText(confirmYesRect, "YesLabel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 46, TextAnchor.MiddleCenter);
        yesLabel.text = "Tak";

        // No button
        GameObject noButtonGO = new GameObject("ConfirmNo", typeof(Image));
        confirmNoRect = (RectTransform)noButtonGO.transform;
        confirmNoRect.SetParent(confirmPanel.transform, false);
        confirmNoRect.anchorMin = new Vector2(0.5f, 0.42f);
        confirmNoRect.anchorMax = new Vector2(0.5f, 0.42f);
        confirmNoRect.pivot = new Vector2(0.5f, 0.5f);
        confirmNoRect.anchoredPosition = new Vector2(170f, 0f);
        confirmNoRect.sizeDelta = new Vector2(300f, 130f);
        noButtonGO.GetComponent<Image>().color = new Color(0.55f, 0.2f, 0.2f, 1f);

        Text noLabel = CreateText(confirmNoRect, "NoLabel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 46, TextAnchor.MiddleCenter);
        noLabel.text = "Nie";

        // Restart button
        GameObject restartButtonGO = new GameObject("RestartButton", typeof(Image));
        this.restartButtonRect = (RectTransform)restartButtonGO.transform;
        restartButtonRect.SetParent(overlay.transform, false);
        restartButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
        restartButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
        restartButtonRect.pivot = new Vector2(0.5f, 0.5f);
        restartButtonRect.anchoredPosition = new Vector2(0f, 50f);
        restartButtonRect.sizeDelta = new Vector2(620f, 140f);
        restartButtonGO.GetComponent<Image>().color = new Color(0.16f, 0.55f, 0.24f, 1f);

        this.restartButtonLabel = CreateText(restartButtonRect, "RestartButtonLabel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 46, TextAnchor.MiddleCenter);
        restartButtonLabel.text = "Zagraj ponownie";

        // WorldMap button
        GameObject worldMapButtonGO = new GameObject("WorldMapButton", typeof(Image));
        this.worldMapButtonRect = (RectTransform)worldMapButtonGO.transform;
        worldMapButtonRect.SetParent(overlay.transform, false);
        worldMapButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
        worldMapButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
        worldMapButtonRect.pivot = new Vector2(0.5f, 0.5f);
        worldMapButtonRect.anchoredPosition = new Vector2(0f, -50f);
        worldMapButtonRect.sizeDelta = new Vector2(620f, 140f);
        worldMapButtonGO.GetComponent<Image>().color = new Color(0.2f, 0.35f, 0.55f, 1f);

        this.worldMapButtonLabel = CreateText(worldMapButtonRect, "WorldMapButtonLabel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 46, TextAnchor.MiddleCenter);
        worldMapButtonLabel.text = "Mapa miasta";

        // Existing restart button (fallback)
        GameObject buttonGO = new GameObject("RestartButtonOld", typeof(Image));
        this.buttonRect = (RectTransform)buttonGO.transform;
        buttonRect.SetParent(overlay.transform, false);
        buttonRect.anchorMin = new Vector2(0.5f, 0.4f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.4f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = Vector2.zero;
        buttonRect.sizeDelta = new Vector2(620f, 140f);
        buttonGO.GetComponent<Image>().color = new Color(0.16f, 0.55f, 0.24f, 1f);

        this.buttonLabel = CreateText(buttonRect, "ButtonLabel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 46, TextAnchor.MiddleCenter);
    }

    private void ShowCountdown()
    {
        countdownValue = 3;
        countdownTime = 1f;
        countdownActive = true;
        countdownText.enabled = true;
        countdownText.text = countdownValue.ToString();
        Time.timeScale = 0f;
    }

    private void ShowGameOverMenu()
    {
        titleText.text = "Koniec gry";
        scoreText.gameObject.SetActive(true);
        scoreText.text = "Czas: " + GameLogic.FormatTime(player.GameTime)
            + "   |   " + GameLogic.PointsText(player.Points);
        if (restartButtonLabel != null) restartButtonLabel.text = "Zagraj ponownie";
        if (worldMapButtonLabel != null) worldMapButtonLabel.text = "Mapa miasta";
        ShowOverlay();
    }

    private void ShowOverlay()
    {
        menuVisible = true;
        overlay.SetActive(true);
    }

    // Home button methods
    private void OpenConfirm()
    {
        timeScaleBeforeConfirm = Time.timeScale;
        Time.timeScale = 0f;
        confirmVisible = true;
        confirmPanel.SetActive(true);
    }

    private void CloseConfirm()
    {
        confirmPanel.SetActive(false);
        confirmVisible = false;
        Time.timeScale = timeScaleBeforeConfirm;
    }

    private void GoHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneNames.MainMenu);
    }

    private void GoToMap()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneNames.WorldMap);
    }

    public void StartGame()
    {
        overlay.SetActive(false);
        menuVisible = false;
        Time.timeScale = 1f;

        // Reset spawners and player state
        if (spawner != null)
        {
            spawner.Reset();
        }
        if (barrierSpawner != null)
        {
            barrierSpawner.Reset();
        }
        if (player != null)
        {
            player.ResetState();
        }

        SceneManager.LoadScene(SceneNames.PowerUpSkills);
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

    // Check if screen point touches home button or full confirm panel
    public bool IsScreenPointOnMenuUI(Vector2 screenPos)
    {
        if (confirmVisible)
        {
            // Panel is visible - block entire screen
            return true;
        }
        if (homeRect != null)
        {
            return PointInButton(homeRect, screenPos);
        }
        return false;
    }
}
