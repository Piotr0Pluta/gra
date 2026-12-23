using UnityEngine;

namespace Game.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class ObszarBezpieczny : MonoBehaviour
    {
        private RectTransform rectTransform;
        private float poprzedniaWidth;
        private float poprzedniaHeight;
        private Rect poprzednieSafeArea;

        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            poprzedniaWidth = Screen.width;
            poprzedniaHeight = Screen.height;
            poprzednieSafeArea = Screen.safeArea;
        }

        void Update()
        {
            if (Screen.width != poprzedniaWidth || Screen.height != poprzedniaHeight || Screen.safeArea != poprzednieSafeArea)
            {
                UpdateAnchors();
                poprzedniaWidth = Screen.width;
                poprzedniaHeight = Screen.height;
                poprzednieSafeArea = Screen.safeArea;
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
