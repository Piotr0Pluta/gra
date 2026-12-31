using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using Game.Obstacles;
using Game.Player;
using Game.Progression;
using Game.Data;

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

    // Half length of the board (0.8 m long). Barriers use it instead of halfPlayerLength,
    // so the Z overlap window matches the board, not the 1.0 m body box.
    private const float BarrierBoardHalfLength = 0.40f;

    // Game state read by HUD, GameMenu and bonus system
    public int Lives { get; private set; }
    public float GameTime { get; private set; }
    public int Points { get; private set; }
    public bool GameOver { get; private set; }

    // Cached references
    private BonusState _bonusesCache;
    private GameMenu _gameMenuCache;
    private float _speedMultiplier;
    private float _steerMultiplier;
    private StoneSpawner _stoneSpawner;

    // Jump window measurement (editor only)
    private Barrier _jumpTargetBarrier;
    private float _jumpWindowTau;
    private bool _jumpWindowMeasuring;

    // New components
    private SkateGestureInput _gestureInput;
    private SkateboardMotor _motor;

    void Start()
    {
        _bonusesCache = GetComponent<BonusState>();
        if (_bonusesCache == null)
        {
            _bonusesCache = gameObject.AddComponent<BonusState>();
        }

        _gameMenuCache = FindAnyObjectByType<GameMenu>();

        // Cache speed multiplier at start (PlayerStats * Loadout will be applied later)
        _speedMultiplier = PlayerProfile.Stats.SpeedMultiplier;
        _steerMultiplier = 1f; // Will be updated by ApplyLoadoutModifiers

        // Cache new components
        _gestureInput = GetComponent<SkateGestureInput>();
        _motor = GetComponent<SkateboardMotor>();
        
        // Apply loadout modifiers to motor if available
        if (_motor != null)
        {
            LoadoutModifiers modifiers = LoadoutResolver.ComputeModifiers(PlayerProfile.Data, PlayerProfile.Catalog);
            // Combine with existing PlayerStats
            _speedMultiplier *= modifiers.Speed;
            _steerMultiplier = modifiers.Steer;
            _motor.ApplyLoadoutModifiers(in modifiers);
        }

        _stoneSpawner = FindAnyObjectByType<StoneSpawner>();

        ResetState();
    }

    /// <summary>
    /// Applies loadout modifiers from equipment, combined with PlayerStats.
    /// Called once at game start from RunBootstrap or PlayerCharacter.
    /// </summary>
    public void ApplyLoadoutModifiers(in LoadoutModifiers modifiers)
    {
        // Multiplicative with PlayerStats
        _speedMultiplier = PlayerProfile.Stats.SpeedMultiplier * modifiers.Speed;
        _steerMultiplier = modifiers.Steer;

        if (_motor != null)
        {
            _motor.ApplyLoadoutModifiers(in modifiers);
        }
    }

    // Called at game start and "Restart" button
    public void ResetState()
    {
        Lives = startingLives;
        GameTime = 0f;
        Points = 0;
        GameOver = false;
        CoinsCollected = 0;

        if (_bonusesCache != null)
        {
            _bonusesCache.ResetState();
        }

        // Reset motor state
        if (_motor != null)
        {
            _motor.ResetState();
        }

        // Reset gesture input
        if (_gestureInput != null)
        {
            _gestureInput.ResetGesture();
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

    // Points for collecting a coin
    public void AddCoinPoints(Game.Data.CoinConfig coinConfig)
    {
        Points = GameLogic.PointsForCoin(Points, coinConfig);
        CoinsCollected++;
    }

    public int CoinsCollected { get; private set; }

    public BonusState Bonuses => _bonusesCache;
    public SkateboardMotor Motor => _motor;

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    private void LogJumpWindowResult(float tau, float speed, bool cleared)
    {
        string result = cleared ? "Cleared" : "Hit";
        Debug.Log($"JumpWindow tau={tau:F3} v={speed:F1} result={result}");
    }

    private void MeasureJumpWindow()
    {
        if (_stoneSpawner == null)
        {
            _jumpWindowMeasuring = false;
            return;
        }

        // Find nearest barrier in front of player
        _jumpTargetBarrier = null;
        float minZ = float.MaxValue;
        float playerZ = transform.position.z;

        for (int i = 0; i < BarrierRegistry.Active.Count; i++)
        {
            Barrier barrier = BarrierRegistry.Active[i];
            if (barrier == null)
            {
                continue;
            }

            float barrierZ = barrier.transform.position.z;
            if (barrierZ > playerZ)
            {
                float deltaZ = barrierZ - playerZ;
                if (deltaZ < minZ)
                {
                    minZ = deltaZ;
                    _jumpTargetBarrier = barrier;
                }
            }
        }

        if (_jumpTargetBarrier != null)
        {
            float speed = _stoneSpawner.CurrentTrackSpeed();
            if (speed > 0.1f)
            {
                _jumpWindowTau = minZ / speed;
                _jumpWindowMeasuring = true;
                return;
            }
        }

        _jumpWindowMeasuring = false;
    }

    private void OnJumpResult(bool cleared)
    {
        if (!_jumpWindowMeasuring || _jumpTargetBarrier == null)
        {
            return;
        }

        _jumpWindowMeasuring = false;

        float speed = _stoneSpawner != null ? _stoneSpawner.CurrentTrackSpeed() : 0f;
        LogJumpWindowResult(_jumpWindowTau, speed, cleared);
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
        if (_gameMenuCache != null && _gameMenuCache.IsScreenPointOnMenuUI(mousePos))
        {
            return;
        }

        // Player runs in place - only left/right steering
        float slideOffset = 0f;

        // Use SkateGestureInput for horizontal delta
        if (_gestureInput != null)
        {
            slideOffset = _gestureInput.HorizontalDelta * swipeSensitivity * _steerMultiplier;

            // Consume jump/crouch requests
            if (_motor != null)
            {
                if (_gestureInput.ConsumeJump())
                {
                    // Measure jump window (editor only)
                    MeasureJumpWindow();
                    _motor.RequestJump();
                }
                if (_gestureInput.ConsumeCrouch())
                {
                    _motor.RequestCrouch();
                }
            }
        }
        else
        {
            // Fallback to direct input reading (legacy)
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                slideOffset = Touchscreen.current.primaryTouch.delta.ReadValue().x * swipeSensitivity;
            }
            else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            {
                slideOffset = Mouse.current.delta.ReadValue().x * swipeSensitivity;
            }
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
                bool protection = _bonusesCache != null && _bonusesCache.ProtectionActive;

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

        // Collision with barriers
        if (_motor != null)
        {
            float feetY = _motor.FeetY;
            float headY = _motor.HeadY;

            for (int i = BarrierRegistry.Active.Count - 1; i >= 0; i--)
            {
                Barrier barrier = BarrierRegistry.Active[i];
                if (barrier == null)
                {
                    continue;
                }

                if (BarrierLogic.IsHit(
                        barrier.ColliderCenter,
                        barrier.ColliderSize,
                        transform.position.x,
                        transform.position.z,
                        halfPlayerWidth,
                        BarrierBoardHalfLength,
                        feetY,
                        headY))
                {
                    bool protection = _bonusesCache != null && _bonusesCache.ProtectionActive;

                    if (!protection)
                    {
                        Lives = GameLogic.LoseLife(Lives);

                        if (GameLogic.IsGameOver(Lives))
                        {
                            GameOver = true;
                        }
                    }

                    // Jump window: barrier was hit
                    OnJumpResult(false);

                    barrier.Release();
                    break;
                }
            }
        }

        // Jump window: barrier passed (editor only)
        if (_jumpWindowMeasuring && _jumpTargetBarrier != null)
        {
            // Check if barrier is no longer active or is behind player
            bool barrierPassed = false;
            for (int i = 0; i < BarrierRegistry.Active.Count; i++)
            {
                if (BarrierRegistry.Active[i] == _jumpTargetBarrier)
                {
                    barrierPassed = false;
                    break;
                }
                barrierPassed = true;
            }

            if (barrierPassed)
            {
                OnJumpResult(true);
            }
        }
    }
}