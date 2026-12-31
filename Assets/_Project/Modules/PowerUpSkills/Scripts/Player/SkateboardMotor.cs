using UnityEngine;
using Game.Data;
using Game.Progression;

namespace Game.Player
{
    public enum SkateboardState
    {
        Riding,
        Jumping,
        Crouching,
        Falling
    }

    /// <summary>
    /// Manages skateboard states: Riding, Jumping, Crouching, Falling.
    /// Changes only player Y position (root.position.y), caches base Y in Awake.
    /// Follows zero GC Alloc in Update.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class SkateboardMotor : MonoBehaviour
    {
        [SerializeField]
        private SkateboardConfig config;

        private Transform _transform;
        private float _baseY;
        private float _jumpStartTime;
        private float _crouchStartTime;
        private float _jumpYRange;
        private float _footOffset;
        private float _fastFallSpeed;
        private float _crouchDuration;

        private SkateboardState _state;

        // Loadout modifiers (cached, applied multiplicatively with PlayerStats)
        private float _loadoutSpeedMult = 1f;
        private float _loadoutJumpMult = 1f;
        private float _loadoutCrouchMult = 1f;
        private float _loadoutSteerMult = 1f;

        public SkateboardState State => _state;
        public float FeetY { get; private set; }
        public float HeadY { get; private set; }

        /// <summary>
        /// Duration of jump animation in seconds, affected by loadout.
        /// </summary>
        public float JumpDuration => (config != null ? config.jumpDuration : 0.716f) * _loadoutJumpMult;

        /// <summary>
        /// Top surface of the board, relative to the player transform.
        /// </summary>
        public float BoardTopLocalY => _footOffset + (config != null ? config.boardHeight : 0.1347773f);

        /// <summary>
        /// Applies loadout modifiers multiplicatively.
        /// </summary>
        public void ApplyLoadoutModifiers(in LoadoutModifiers modifiers)
        {
            _loadoutSpeedMult = modifiers.Speed;
            _loadoutJumpMult = modifiers.Jump;
            _loadoutCrouchMult = modifiers.CrouchDuration;
            _loadoutSteerMult = modifiers.Steer;
        }

        /// <summary>
        /// Returns the speed multiplier (PlayerStats * Loadout).
        /// </summary>
        public float SpeedMultiplier => _loadoutSpeedMult;

        /// <summary>
        /// Returns the steer multiplier from loadout.
        /// </summary>
        public float SteerMultiplier => _loadoutSteerMult;

        public void Awake()
        {
            if (config == null)
            {
                Debug.LogError("SkateboardMotor: Missing config.", this);
                enabled = false;
                return;
            }

            _transform = transform;
            _baseY = _transform.position.y;
            _jumpYRange = config.jumpHeight;
            _crouchDuration = config.crouchDuration;
            CapsuleCollider capsule = GetComponent<CapsuleCollider>();
            _footOffset = capsule != null ? capsule.center.y - capsule.height * 0.5f : -1f;
            _fastFallSpeed = config.fastFallSpeed;

            _state = SkateboardState.Riding;
            UpdateHeight();
        }

        public void RequestJump()
        {
            // Jumping cancels a crouch; in air the request is ignored
            if (_state == SkateboardState.Riding || _state == SkateboardState.Crouching)
            {
                _state = SkateboardState.Jumping;
                _jumpStartTime = Time.time;
            }
        }

        public void RequestCrouch()
        {
            if (_state == SkateboardState.Riding)
            {
                _state = SkateboardState.Crouching;
                _crouchStartTime = Time.time;
            }
            // In air, crouch triggers fast fall
            else if (_state == SkateboardState.Jumping)
            {
                _state = SkateboardState.Falling;
            }
        }
        public void ResetState()
        {
            _state = SkateboardState.Riding;
            _transform.position = new Vector3(_transform.position.x, _baseY, _transform.position.z);
            UpdateHeight();
        }

        public void Update()
        {
            if (_state == SkateboardState.Jumping)
            {
                float t = (Time.time - _jumpStartTime) / config.jumpDuration;
                if (t >= 1f)
                {
                    t = 1f;
                    _state = SkateboardState.Riding;
                }

                float progress = t;
                // Parabola: starts at 0, peaks at 0.5, ends at 1
                float height = _jumpYRange * 4f * progress * (1f - progress);
                _transform.position = new Vector3(_transform.position.x, _baseY + height, _transform.position.z);
            }
            else if (_state == SkateboardState.Crouching)
            {
                // Player stays on the road; the pose and HeadY make the crouch
                // Apply loadout crouch duration multiplier
                float adjustedCrouchDuration = _crouchDuration * _loadoutCrouchMult;
                if (Time.time - _crouchStartTime >= adjustedCrouchDuration)
                {
                    _state = SkateboardState.Riding;
                }
            }
            else if (_state == SkateboardState.Falling)
            {
                float height = _transform.position.y - _fastFallSpeed * Time.deltaTime;

                if (height <= _baseY)
                {
                    height = _baseY;
                    _state = SkateboardState.Crouching;
                    _crouchStartTime = Time.time;
                }

                _transform.position = new Vector3(_transform.position.x, height, _transform.position.z);
            }

            UpdateHeight();
        }

        private void UpdateHeight()
        {
            bool low = _state == SkateboardState.Crouching || _state == SkateboardState.Falling;
            FeetY = _transform.position.y + _footOffset;
            HeadY = FeetY + (low ? config.crouchHeight : config.standingHeight);
        }
    }
}