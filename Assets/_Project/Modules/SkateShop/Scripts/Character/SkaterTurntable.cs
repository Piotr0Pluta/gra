using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.SkateShop.Character
{
    public class SkaterTurntable : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 30f;
        [SerializeField] private float inertiaDecay = 0.95f;
        [SerializeField] private float autoRotateSpeed = 5f;

        private float _targetRotationY;
        private float _currentVelocity;
        private Touchscreen _touchscreen;
        private Mouse _mouse;

        private void Awake()
        {
            _touchscreen = Touchscreen.current;
            _mouse = Mouse.current;
        }

        private void Update()
        {
            HandleInput();
            UpdateRotation();
        }

        private void HandleInput()
        {
            // Touch input
            if (_touchscreen != null && _touchscreen.primaryTouch.press.isPressed)
            {
                Vector2 delta = _touchscreen.primaryTouch.delta.ReadValue();
                if (delta.magnitude > 0.1f)
                {
                    float rotation = -delta.x * rotationSpeed * Time.deltaTime;
                    _targetRotationY += rotation;
                    _currentVelocity = 0f;
                }
            }
            // Mouse input
            else if (_mouse != null && _mouse.leftButton.isPressed)
            {
                Vector2 delta = _mouse.delta.ReadValue();
                if (delta.x != 0f)
                {
                    float rotation = -delta.x * rotationSpeed * Time.deltaTime;
                    _targetRotationY += rotation;
                    _currentVelocity = 0f;
                }
            }
            else
            {
                // Auto-rotate when idle
                _targetRotationY += autoRotateSpeed * Time.deltaTime;
                _currentVelocity = Mathf.Lerp(_currentVelocity, 0f, 1f - inertiaDecay);
            }
        }

        private void UpdateRotation()
        {
            // Inertia decay
            float rotation = _currentVelocity * Time.deltaTime;

            // Apply rotation
            transform.rotation = Quaternion.Euler(0f, _targetRotationY + rotation, 0f);
        }
    }
}
