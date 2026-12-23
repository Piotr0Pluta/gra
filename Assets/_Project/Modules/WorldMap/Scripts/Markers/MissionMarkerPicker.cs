using UnityEngine;
using UnityEngine.EventSystems;
using Game.Core;

namespace Game.WorldMap
{
    public class MissionMarkerPicker : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private MissionPanel missionPanel;
        [SerializeField] private LayerMask markerMask;

        [Header("Settings")]
        [SerializeField] private float maxRaycastDistance = 100f;

        private WorldMapCameraController cameraController;

        private void OnEnable()
        {
            cameraController = FindObjectOfType<WorldMapCameraController>();
            if (cameraController != null)
                cameraController.Tapped += OnTapped;
        }

        private void OnDisable()
        {
            if (cameraController != null)
                cameraController.Tapped -= OnTapped;
        }

        private void OnTapped(Vector2 screenPos)
        {
            // Ignore taps over UI
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Ray ray = mainCamera.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit hit, maxRaycastDistance, markerMask))
            {
                if (hit.collider.TryGetComponent<MissionMarker>(out MissionMarker marker))
                {
                    missionPanel.Show(marker.Stage);
                }
            }
        }
    }
}