using UnityEngine;

namespace Game.Progression
{
    [CreateAssetMenu(menuName = "Game/Progression/Config")]
    public class ProgressionConfig : ScriptableObject
    {
        public int[] expToNextLevel;
        public int startingFunds = 200;
        public float expPerMeter = 0.1f;
        public float fundsPerMeter = 0.05f;
        public int expPerBonus = 10;

        private void OnValidate()
        {
            if (expToNextLevel == null || expToNextLevel.Length == 0)
            {
                expToNextLevel = new int[20];
                for (int i = 0; i < 20; i++)
                {
                    expToNextLevel[i] = 100 + 50 * i;
                }
            }
        }
    }
}
