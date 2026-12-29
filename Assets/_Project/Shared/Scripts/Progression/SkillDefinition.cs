using UnityEngine;

namespace Game.Progression
{
    [CreateAssetMenu(menuName = "Game/Progression/Skill")]
    public class SkillDefinition : ScriptableObject
    {
        public SkillType type;
        public string displayName;
        public Sprite icon;
        public int maxLevel = 10;
        public float valuePerLevel;
        public int[] upgradeCost;
        public int[] requiredPlayerLevel;

        private void OnValidate()
        {
            if (maxLevel <= 0)
            {
                maxLevel = 10;
            }

            if (upgradeCost == null || upgradeCost.Length != maxLevel)
            {
                upgradeCost = new int[maxLevel];
                for (int i = 0; i < maxLevel; i++)
                {
                    upgradeCost[i] = Mathf.CeilToInt(100f * Mathf.Pow(i + 1, 1.5f));
                }
            }

            if (requiredPlayerLevel == null || requiredPlayerLevel.Length != maxLevel)
            {
                requiredPlayerLevel = new int[maxLevel];
                for (int i = 0; i < maxLevel; i++)
                {
                    requiredPlayerLevel[i] = i + 1;
                }
            }
        }
    }
}
