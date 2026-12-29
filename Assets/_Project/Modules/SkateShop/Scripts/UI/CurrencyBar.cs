using UnityEngine;
using Game.Progression;
using UnityEngine.UI;

namespace Game.SkateShop.UI
{
    public class CurrencyBar : MonoBehaviour
    {
        [SerializeField] private Text levelText;
        [SerializeField] private Slider expSlider;
        [SerializeField] private Text fundsText;

        private void OnEnable()
        {
            PlayerProfile.Changed += OnProfileChanged;
            UpdateUI();
        }

        private void OnDisable()
        {
            PlayerProfile.Changed -= OnProfileChanged;
        }

        private void OnProfileChanged()
        {
            UpdateUI();
        }

        private void UpdateUI()
        {
            PlayerProfileData data = PlayerProfile.Data;

            if (levelText != null)
            {
                levelText.text = "LVL " + data.level;
            }

            if (expSlider != null)
            {
                float current = data.exp;
                float required = PlayerProfile.GetRequiredExpForNextLevel();
                expSlider.value = required > 0 ? current / required : 0f;
            }

            if (fundsText != null)
            {
                fundsText.text = "$ " + data.funds;
            }
        }
    }
}
