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
        public GearModifiers modifiers;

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

            modifiers.speedPercent = Mathf.Clamp(modifiers.speedPercent, -15f, 15f);
            modifiers.jumpPercent = Mathf.Clamp(modifiers.jumpPercent, -15f, 15f);
            modifiers.crouchPercent = Mathf.Clamp(modifiers.crouchPercent, -15f, 15f);
            modifiers.steerPercent = Mathf.Clamp(modifiers.steerPercent, -15f, 15f);
        }
    }
}
