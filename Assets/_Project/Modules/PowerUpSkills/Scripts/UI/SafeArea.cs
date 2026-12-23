using UnityEngine;

namespace Game.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class SafeArea : MonoBehaviour
    {
        private RectTransform rectTransform;
        private float previousWidth;
        private float previousHeight;
        private Rect previousSafeArea;

        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            previousWidth = Screen.width;
            previousHeight = Screen.height;
            previousSafeArea = Screen.safeArea;
            UpdateAnchors();
        }

        void Update()
        {
            if (Screen.width != previousWidth || Screen.height != previousHeight || Screen.safeArea != previousSafeArea)
            {
                UpdateAnchors();
                previousWidth = Screen.width;
                previousHeight = Screen.height;
                previousSafeArea = Screen.safeArea;
            }
        }

        void UpdateAnchors()
        {
            Rect safe = Screen.safeArea;
            float xMin = safe.xMin / Screen.width;
            float xMax = safe.xMax / Screen.width;
            float yMin = safe.yMin / Screen.height;
            float yMax = safe.yMax / Screen.height;

            rectTransform.anchorMin = new Vector2(xMin, yMin);
            rectTransform.anchorMax = new Vector2(xMax, yMax);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }
    }
}
