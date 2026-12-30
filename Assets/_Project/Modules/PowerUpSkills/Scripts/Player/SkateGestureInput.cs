using UnityEngine;
using UnityEngine.InputSystem;
using Game.Data;

namespace Game.Player
{
    /// <summary>
    /// Reads swipe gestures from touch or mouse, exposes horizontal delta and one-time jump/crouch requests.
    /// Zero GC Alloc: uses only Vector2, no LINQ, no events with lambdas, no strings.
    /// </summary>
    public class SkateGestureInput : MonoBehaviour
    {
        private const float SwipeMemory = 0.2f;
        private const float RearmDelay = 0.08f;
        private const float StillPixels = 2f;

        [SerializeField]
        private SkateboardConfig config;

        private Vector2 _sumDelta;
        private bool _jumpRequested;
        private bool _crouchRequested;
        private bool _verticalSwipeDone;
        private float _stillTime;
        private float _swipeThreshold;

        public float HorizontalDelta { get; private set; }

        public void Awake()
        {
            if (config == null)
            {
                Debug.LogError("SkateGestureInput: Missing config.", this);
                enabled = false;
                return;
            }
            _swipeThreshold = config.swipeThresholdScreenFraction * Screen.height;
        }

        public void Update()
        {
            // Read input non-allocating
            Vector2 delta;
            bool pressed;

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                delta = Touchscreen.current.primaryTouch.delta.ReadValue();
                pressed = true;
            }
            else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            {
                delta = Mouse.current.delta.ReadValue();
                pressed = true;
            }
            else
            {
                _sumDelta = Vector2.zero;
                _verticalSwipeDone = false;
                HorizontalDelta = 0f;
                return;
            }

            // Steering follows the finger every frame
            HorizontalDelta = delta.x;

            float deltaTime = Time.unscaledDeltaTime;

            // One swipe gives one action: wait until the pointer stops moving vertically
            if (_verticalSwipeDone)
            {
                _stillTime = Mathf.Abs(delta.y) < StillPixels ? _stillTime + deltaTime : 0f;
                _verticalSwipeDone = _stillTime < RearmDelay;
                return;
            }

            // Old movement fades out, so earlier steering does not block a later swipe
            _sumDelta = _sumDelta * Mathf.Exp(-deltaTime / SwipeMemory) + delta;

            float vertical = Mathf.Abs(_sumDelta.y);

            if (vertical < _swipeThreshold
                || vertical < Mathf.Abs(_sumDelta.x) * config.verticalDominanceRatio)
            {
                return;
            }

            if (_sumDelta.y < 0f)
            {
                _crouchRequested = true;
            }
            else
            {
                _jumpRequested = true;
            }

            _verticalSwipeDone = true;
            _stillTime = 0f;
            _sumDelta = Vector2.zero;
        }

        public bool ConsumeJump()
        {
            bool requested = _jumpRequested;
            _jumpRequested = false;
            return requested;
        }

        public bool ConsumeCrouch()
        {
            bool requested = _crouchRequested;
            _crouchRequested = false;
            return requested;
        }

        public void ResetGesture()
        {
            _sumDelta = Vector2.zero;
            _jumpRequested = false;
            _crouchRequested = false;
            _verticalSwipeDone = false;
            HorizontalDelta = 0f;
        }
    }
}