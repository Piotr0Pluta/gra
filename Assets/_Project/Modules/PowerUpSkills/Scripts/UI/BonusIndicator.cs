using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public class BonusIndicator : MonoBehaviour
    {
        private Image background;
        private Image fill;
        private Text counter;
        private Image sign;

        private bool initialized;
        private bool previousActive;
        private float previousFraction;
        private int previousCount;

        private RectTransform signRect;

        public static BonusIndicator Create(RectTransform parent, string name, Sprite signSprite, Font font)
        {
            GameObject container = new GameObject($"Indicator_{name}");
            container.transform.SetParent(parent, false);
            container.AddComponent<CanvasRenderer>();
            container.AddComponent<GraphicRaycaster>();

            RectTransform rect = container.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(80f, 80f);

            BonusIndicator component = container.AddComponent<BonusIndicator>();

            // Background circle (72x72, at bottom of rendering order)
            GameObject backgroundObj = new GameObject("Background");
            backgroundObj.transform.SetParent(rect, false);
            component.background = backgroundObj.AddComponent<Image>();
            component.background.sprite = BonusGraphicsGenerator.Circle;
            component.background.type = Image.Type.Sliced;
            component.background.color = new Color(0.10f, 0.10f, 0.12f, 0.75f);
            component.background.raycastTarget = false;

            RectTransform backgroundRect = component.background.GetComponent<RectTransform>();
            backgroundRect.anchorMin = new Vector2(0.5f, 0.5f);
            backgroundRect.anchorMax = new Vector2(0.5f, 0.5f);
            backgroundRect.pivot = new Vector2(0.5f, 0.5f);
            backgroundRect.sizeDelta = new Vector2(72f, 72f);
            backgroundRect.anchoredPosition = Vector2.zero;

            // Circle fill (clock)
            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(backgroundRect, false);
            component.fill = fillObj.AddComponent<Image>();
            component.fill.sprite = BonusGraphicsGenerator.Circle;
            component.fill.type = Image.Type.Filled;
            component.fill.fillMethod = Image.FillMethod.Radial360;
            component.fill.fillOrigin = (int)Image.Origin360.Top;
            component.fill.fillClockwise = false;
            component.fill.raycastTarget = false;

            RectTransform fillRect = component.fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.pivot = new Vector2(0.5f, 0.5f);
            fillRect.sizeDelta = Vector2.zero;
            fillRect.anchoredPosition = Vector2.zero;

            // Bonus sign (in center, behind clock and counter)
            GameObject signObj = new GameObject("Sign");
            signObj.transform.SetParent(backgroundRect, false);
            component.sign = signObj.AddComponent<Image>();
            component.sign.sprite = signSprite;
            component.sign.preserveAspect = true;
            component.sign.raycastTarget = false;

            RectTransform signRect = component.sign.GetComponent<RectTransform>();
            signRect.anchorMin = new Vector2(0.5f, 0.5f);
            signRect.anchorMax = new Vector2(0.5f, 0.5f);
            signRect.pivot = new Vector2(0.5f, 0.5f);
            signRect.sizeDelta = new Vector2(62f, 62f);
            signRect.anchoredPosition = Vector2.zero;

            component.signRect = signRect;

            // Add Outline component for bonus sign
            Outline signOutline = signObj.AddComponent<Outline>();
            signOutline.effectColor = new Color(0f, 0f, 0f, 0.75f);
            signOutline.effectDistance = new Vector2(1.2f, -1.2f);
            signOutline.useGraphicAlpha = true;

            // Counter (on top, with Outline)
            GameObject counterObj = new GameObject("Counter");
            counterObj.transform.SetParent(backgroundRect, false);
            component.counter = counterObj.AddComponent<Text>();
            component.counter.font = font;
            component.counter.fontSize = 30;
            component.counter.fontStyle = FontStyle.Bold;
            component.counter.alignment = TextAnchor.MiddleCenter;
            component.counter.color = Color.white;
            component.counter.raycastTarget = false;
            component.counter.text = "";

            // Add Outline component for counter
            Outline outline = counterObj.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = true;

            RectTransform counterRect = component.counter.GetComponent<RectTransform>();
            counterRect.anchorMin = Vector2.zero;
            counterRect.anchorMax = Vector2.one;
            counterRect.pivot = new Vector2(0.5f, 0.5f);
            counterRect.sizeDelta = Vector2.zero;
            counterRect.anchoredPosition = Vector2.zero;

            component.previousActive = false;
            component.previousFraction = -1f;
            component.previousCount = -1;

            return component;
        }

        public void Set(bool active, float fraction, int count, Color activeColor, Color inactiveColor, Color signColor, Color inactiveSignColor)
        {
            bool changedActive = !initialized || active != previousActive;
            initialized = true;
            bool changedCount = count != previousCount;

            if (changedActive)
            {
                background.color = active ? new Color(activeColor.r, activeColor.g, activeColor.b, 0.30f) : inactiveColor;
                fill.color = new Color(0.08f, 0.08f, 0.10f, 0.45f);
                counter.enabled = active && count > 0;
                if (!active)
                {
                    fill.fillAmount = 0f;
                }
            }

            if (active)
            {
                fill.fillAmount = fraction;
                sign.color = Color.white;
            }

            if (changedCount)
            {
                counter.text = BonusLogic.NumberText(count);
            }

            previousActive = active;
            previousFraction = fraction;
            previousCount = count;
        }

        public void SetSignOffset(Vector2 offset)
        {
            signRect.anchoredPosition = offset;
        }
    }
}
