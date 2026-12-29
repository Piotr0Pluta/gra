using UnityEngine;

namespace Game.Progression
{
    [CreateAssetMenu(menuName = "Game/Progression/Equipment")]
    public class EquipmentDefinition : ScriptableObject
    {
        public string id;
        public EquipmentSlot slot;
        public string displayName;
        public Sprite icon;
        public int price;
        public int requiredPlayerLevel;
        public SkillType bonusStat;
        public float bonusValue;
        public Mesh mesh;
        public Material material;
        public Material[] outfitMaterials;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(id))
            {
                id = name;
            }

            if (outfitMaterials == null)
            {
                outfitMaterials = new Material[0];
            }
        }
    }
}
