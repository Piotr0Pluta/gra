using UnityEngine;

namespace Game.Progression
{
    [CreateAssetMenu(menuName = "Game/Progression/Shop Catalog")]
    public class ShopCatalog : ScriptableObject
    {
        public ProgressionConfig progression;
        public SkillDefinition[] skills;
        public EquipmentDefinition[] equipment;
        public EquipmentDefinition defaultHat;
        public EquipmentDefinition defaultOutfit;
        public EquipmentDefinition defaultBoard;
        public EquipmentDefinition defaultShirt;
        public EquipmentDefinition defaultPants;
        public EquipmentDefinition defaultShoes;
    }
}
