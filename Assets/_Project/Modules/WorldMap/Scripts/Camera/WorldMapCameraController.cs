using System;
using UnityEngine;
using UnityEngine.InputSystem;
using EnhancedTouchSupport = UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport;
using ETouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using ITouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Game.WorldMap
{
    [RequireComponent(typeof(Camera))]
    public class WorldMapCameraController : MonoBehaviour
    {
        [Header("Bounds & Zoom")]
        [SerializeField] private BoxCollider boundsSource;
        [SerializeField] private float minZoom = 15f;
        [SerializeField] private float maxZoom = 50f;
        [SerializeField] private float zoomSpeed = 0.5f;
        [SerializeField] private float tapThresholdPx = 10f;

        // Cache
        private Camera cachedCamera;
        private Vector3 minBounds;
        private Vector3 maxBounds;
        private float currentZoom;

        // Mouse state
        private bool isMouseDragging;

        // Touch state
        private bool isTouchDragging;
        private bool tapCandidate;
        private Vector2 touchStartPosition;
        private float lastPinchDistance;

        // Shared drag state
        private Vector3 dragStartScreen;
        private Vector3 dragStartWorld;

        // Events
        public event Action<Vector2> Tapped;

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
        }

        private void OnDisable()
        {
            EnhancedTouchSupport.Disable();
            isMouseDragging = false;
            isTouchDragging = false;
            lastPinchDistance = 0f;
        }

        private void Awake()
        {
            cachedCamera = GetComponent<Camera>();
            currentZoom = cachedCamera.orthographicSize;

            if (boundsSource != null)
            {
                minBounds = boundsSource.bounds.min;
                maxBounds = boundsSource.bounds.max;
            }

            ClampPosition();
        }

        private void Update()
        {
            if (Time.deltaTime <= 0f)
                return;

            HandleMouse();
            HandleTouch();
        }

        private void HandleMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
                return;

            // Scroll zoom
            float scrollY = mouse.scroll.ReadValue().y;
            if (scrollY != 0f)
                ApplyZoom(-scrollY * zoomSpeed * 0.1f);

            // Left button pan
            Vector2 pos = mouse.position.ReadValue();

            if (mouse.leftButton.wasPressedThisFrame)
            {
                isMouseDragging = true;
                dragStartScreen = new Vector3(pos.x, pos.y, 0f);
                dragStartWorld = GetWorldPositionAtScreen(dragStartScreen);
            }
            else if (isMouseDragging && mouse.leftButton.wasReleasedThisFrame)
            {
                float dragDistance = Vector2.Distance(new Vector2(dragStartScreen.x, dragStartScreen.y), pos);
                if (dragDistance < tapThresholdPx)
                    Tapped?.Invoke(new Vector2(dragStartScreen.x, dragStartScreen.y));
                isMouseDragging = false;
            }
            else if (isMouseDragging && mouse.leftButton.isPressed)
            {
                PanTo(new Vector3(pos.x, pos.y, 0f));
            }
        }

        private void HandleTouch()
        {
            var touches = ETouch.activeTouches;
            int touchCount = touches.Count;

            if (touchCount == 0)
            {
                lastPinchDistance = 0f;
                if (isTouchDragging)
                    FinishTouchDrag();
                return;
            }

            if (touchCount >= 2)
            {
                // Pinch cancels pan and tap
                isTouchDragging = false;
                tapCandidate = false;

                Vector2 p0 = touches[0].screenPosition;
                Vector2 p1 = touches[1].screenPosition;
                float dist = Vector2.Distance(p0, p1);

                if (lastPinchDistance > 0f)
                    ApplyZoom((lastPinchDistance - dist) * zoomSpeed * 0.05f);

                lastPinchDistance = dist;
                return;
            }

            // Exactly one finger
            lastPinchDistance = 0f;
            ETouch touch = touches[0];
            Vector2 pos = touch.screenPosition;

            switch (touch.phase)
            {
                case ITouchPhase.Began:
                    isTouchDragging = true;
                    tapCandidate = true;
                    touchStartPosition = pos;
                    dragStartScreen = new Vector3(pos.x, pos.y, 0f);
                    dragStartWorld = GetWorldPositionAtScreen(dragStartScreen);
                    break;

                case ITouchPhase.Moved:
                case ITouchPhase.Stationary:
                    if (!isTouchDragging)
                    {
                        // Finger left over after a pinch: re-anchor pan, never a tap
                        isTouchDragging = true;
                        tapCandidate = false;
                        dragStartScreen = new Vector3(pos.x, pos.y, 0f);
                        dragStartWorld = GetWorldPositionAtScreen(dragStartScreen);
                        break;
                    }

                    if (tapCandidate && Vector2.Distance(touchStartPosition, pos) >= tapThresholdPx)
                        tapCandidate = false;

                    PanTo(new Vector3(pos.x, pos.y, 0f));
                    break;

                case ITouchPhase.Ended:
                case ITouchPhase.Canceled:
                    if (isTouchDragging)
                        FinishTouchDrag();
                    break;
            }
        }

        private void FinishTouchDrag()
        {
            if (tapCandidate)
                Tapped?.Invoke(touchStartPosition);

            tapCandidate = false;
            isTouchDragging = false;
        }

        private void PanTo(Vector3 currentScreen)
        {
            Vector3 currentWorld = GetWorldPositionAtScreen(currentScreen);
            transform.position += dragStartWorld - currentWorld;
            ClampPosition();
            dragStartWorld = GetWorldPositionAtScreen(currentScreen);
        }

        private void ApplyZoom(float delta)
        {
            currentZoom = Mathf.Clamp(currentZoom + delta, minZoom, maxZoom);
            cachedCamera.orthographicSize = currentZoom;
            ClampPosition();
        }

        private Vector3 GetWorldPositionAtScreen(Vector3 screenPos)
        {
            Vector3 worldPos = cachedCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, cachedCamera.nearClipPlane + 50f));
            return new Vector3(worldPos.x, transform.position.y, worldPos.z);
        }

        private void ClampPosition()
        {
            if (boundsSource == null)
                return;

            float halfSizeX = cachedCamera.orthographicSize * cachedCamera.aspect;
            float halfSizeZ = cachedCamera.orthographicSize;

            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, minBounds.x + halfSizeX, maxBounds.x - halfSizeX);
            pos.z = Mathf.Clamp(pos.z, minBounds.z + halfSizeZ, maxBounds.z - halfSizeZ);
            transform.position = pos;
        }
    }
}
