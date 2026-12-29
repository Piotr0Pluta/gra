using UnityEngine;
using Game.Progression;
using UnityEngine.UI;

namespace Game.SkateShop.UI
{
    public class SkillRow : MonoBehaviour
    {
        [SerializeField] private Text skillName;
        [SerializeField] private Text levelText;
        [SerializeField] private Text bonusText;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private Text upgradeCostText;

        private SkillType _skillType;

        public void Initialize(SkillType type, SkillDefinition definition)
        {
            _skillType = type;
            if (skillName != null)
                skillName.text = definition.displayName;
        }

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

            if (data.skillLevels == null || (int)_skillType >= data.skillLevels.Length)
                return;

            int currentLevel = data.skillLevels[(int)_skillType];

            if (levelText != null)
            {
                levelText.text = currentLevel + "/10";
            }

            // Calculate current bonus percentage
            float bonus = 0f;
            ShopCatalog catalog = PlayerProfile.Catalog;
            if (catalog != null && catalog.skills != null)
            {
                foreach (SkillDefinition skill in catalog.skills)
                {
                    if (skill != null && skill.type == _skillType)
                    {
                        bonus = currentLevel * skill.valuePerLevel;
                        break;
                    }
                }
            }

            if (bonusText != null)
            {
                bonusText.text = "+" + (bonus * 100f).ToString("0") + "%";
            }

            if (upgradeButton != null)
            {
                SkillDefinition skillDef = GetSkillDefinition();
                if (skillDef != null && currentLevel < skillDef.maxLevel)
                {
                    int cost = skillDef.upgradeCost[currentLevel];
                    int requiredLevel = skillDef.requiredPlayerLevel[currentLevel];

                    bool canUpgrade = data.level >= requiredLevel && data.funds >= cost;

                    upgradeButton.interactable = canUpgrade;

                    if (upgradeCostText != null)
                    {
                        upgradeCostText.text = "$ " + cost;
                    }
                }
                else
                {
                    upgradeButton.interactable = false;
                    if (upgradeCostText != null)
                        upgradeCostText.text = "MAX";
                }
            }
        }

        private SkillDefinition GetSkillDefinition()
        {
            ShopCatalog catalog = PlayerProfile.Catalog;
            if (catalog == null || catalog.skills == null)
                return null;

            foreach (SkillDefinition skill in catalog.skills)
            {
                if (skill != null && skill.type == _skillType)
                    return skill;
            }
            return null;
        }

        public void OnUpgradeClicked()
        {
            PlayerProfile.TryUpgradeSkill(_skillType);
        }
    }
}
