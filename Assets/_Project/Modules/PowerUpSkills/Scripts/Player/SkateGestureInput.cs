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

        // A tap is a press shorter than TapMaxDuration, moving less than TapMaxOffsetPx from its start,
        // and not used by a swipe (jump or crouch).
        public const float TapMaxDuration = 0.2f;
        public const float TapMaxOffsetPx = 20f;

        private Vector2 _sumDelta;
        private bool _jumpRequested;
        private bool _crouchRequested;
        private bool _verticalSwipeDone;
        private float _stillTime;
        private float _swipeThreshold;

        private bool _wasPressed;
        private bool _pressGestured;
        private bool _tapReleased;
        private float _pressStartTime;
        private float _pressMaxOffsetSqr;
        private Vector2 _pressStartPos;

        public float HorizontalDelta { get; private set; }

        // Screen position where the last tap started. Valid after ConsumeTap returns true.
        public Vector2 TapPosition { get; private set; }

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
            Vector2 position;
            bool pressed;

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                delta = Touchscreen.current.primaryTouch.delta.ReadValue();
                position = Touchscreen.current.primaryTouch.position.ReadValue();
                pressed = true;
            }
            else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            {
                delta = Mouse.current.delta.ReadValue();
                position = Mouse.current.position.ReadValue();
                pressed = true;
            }
            else
            {
                delta = Vector2.zero;
                position = Vector2.zero;
                pressed = false;
            }

            TrackPress(pressed, position);

            if (!pressed)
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
            _pressGestured = true;
            _stillTime = 0f;
            _sumDelta = Vector2.zero;
        }

        // Marks a press start and tracks its maximum offset. On release, a short press without a swipe becomes a tap.
        private void TrackPress(bool pressed, Vector2 position)
        {
            if (pressed)
            {
                if (!_wasPressed)
                {
                    _pressStartTime = Time.unscaledTime;
                    _pressStartPos = position;
                    _pressMaxOffsetSqr = 0f;
                    _pressGestured = false;
                }

                float offsetSqr = (position - _pressStartPos).sqrMagnitude;
                if (offsetSqr > _pressMaxOffsetSqr)
                {
                    _pressMaxOffsetSqr = offsetSqr;
                }
            }
            else if (_wasPressed)
            {
                float duration = Time.unscaledTime - _pressStartTime;
                bool isTap = !_pressGestured
                    && duration < TapMaxDuration
                    && _pressMaxOffsetSqr < TapMaxOffsetPx * TapMaxOffsetPx;
                if (isTap)
                {
                    _tapReleased = true;
                    TapPosition = _pressStartPos;
                }
            }

            _wasPressed = pressed;
        }

        // True once per tap, on the frame the finger or mouse button is released.
        public bool ConsumeTap()
        {
            bool tapped = _tapReleased;
            _tapReleased = false;
            return tapped;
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
            _tapReleased = false;
            HorizontalDelta = 0f;
        }
    }
}