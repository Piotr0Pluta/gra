using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using Game.Obstacles;
using Game.Progression;

public class PlayerMovement : MonoBehaviour
{
    [FormerlySerializedAs("czuloscPrzesuwania")]
    public float swipeSensitivity = 0.015f;
    [FormerlySerializedAs("limitDrogi")]
    public float roadLimit = 2.5f;
    [FormerlySerializedAs("polowaSzerokosciGracza")]
    public float halfPlayerWidth = 0.5f;
    [FormerlySerializedAs("polowaDlugosciGracza")]
    public float halfPlayerLength = 0.5f;
    [FormerlySerializedAs("startoweZycia")]
    public int startingLives = GameLogic.StartingLives;

    // Game state read by HUD, GameMenu and bonus system
    public int Lives { get; private set; }
    public float GameTime { get; private set; }
    public int Points { get; private set; }
    public bool GameOver { get; private set; }

    // Player bonuses (ammo, life protection, track slowdown)
    public BonusState Bonuses { get; private set; }

    // Reference to GameMenu for UI protection
    private GameMenu gameMenuCache;

    // Cached multiplier from PlayerProfile
    private float _speedMultiplier;

    void Start()
    {
        Bonuses = GetComponent<BonusState>();
        if (Bonuses == null)
        {
            Bonuses = gameObject.AddComponent<BonusState>();
        }

        gameMenuCache = FindAnyObjectByType<GameMenu>();

        // Cache speed multiplier at start
        _speedMultiplier = PlayerProfile.Stats.SpeedMultiplier;

        ResetState();
    }

    // Called at game start and "Restart" button
    public void ResetState()
    {
        Lives = startingLives;
        GameTime = 0f;
        Points = 0;
        GameOver = false;

        if (Bonuses != null)
        {
            Bonuses.ResetState();
        }
    }

    // Point for each stone that passes player without collision
    public void AddPoint(Stone stone, StoneConfig config)
    {
        Points = GameLogic.PointsForDodgedStone(Points, stone.VariantIndex, config);
    }

    // Bonus points for stone destroyed by pistol bullet
    public void AddPointsForDestroyedStone(Stone stone)
    {
        Points += BonusLogic.PointsForDestroyedStone(stone);
    }

    void Update()
    {
        // Skip input if UI is overlaying (home button active)
        // Use Input System: Mouse.current.position.ReadValue() is non-allocating per frame
        Vector2 mousePos;
        if (Mouse.current != null)
        {
            mousePos = Mouse.current.position.ReadValue();
        }
        else
        {
            mousePos = new Vector2(-9999f, -9999f); // out of screen, no UI hit
        }
        if (gameMenuCache != null && gameMenuCache.IsScreenPointOnMenuUI(mousePos))
        {
            return;
        }

        // Player runs in place - only left/right steering
        float slideOffset = 0f;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            slideOffset = Touchscreen.current.primaryTouch.delta.ReadValue().x * swipeSensitivity;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            slideOffset = Mouse.current.delta.ReadValue().x * swipeSensitivity;
        }

        Vector3 newPos = transform.position;
        float roadLimitWithMult = roadLimit * _speedMultiplier;
        newPos.x = Mathf.Clamp(newPos.x + slideOffset, -roadLimitWithMult, roadLimitWithMult);
        transform.position = newPos;

        // After losing all lives, survival time stops
        if (GameOver)
        {
            return;
        }

        GameTime += Time.deltaTime;

        // Collision with stone: with active life protection, stone
        // disappears without losing life; otherwise it costs one life.
        for (int i = StoneRegistry.Active.Count - 1; i >= 0; i--)
        {
            Stone stone = StoneRegistry.Active[i];
            if (stone == null)
            {
                continue;
            }

            if (GameLogic.IsStoneCollidingWithPlayer(
                    stone.ColliderCenter,
                    stone.ColliderSize,
                    transform.position.x,
                    transform.position.z,
                    halfPlayerWidth,
                    halfPlayerLength))
            {
                bool protection = Bonuses != null && Bonuses.ProtectionActive;

                if (!protection)
                {
                    Lives = GameLogic.LoseLife(Lives);

                    if (GameLogic.IsGameOver(Lives))
                    {
                        GameOver = true;
                    }
                }

                stone.Release();
                break;
            }
        }
    }
}
