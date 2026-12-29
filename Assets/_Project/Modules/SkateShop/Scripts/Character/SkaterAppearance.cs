using UnityEngine;
using Game.Progression;

namespace Game.SkateShop.Character
{
    public class SkaterAppearance : MonoBehaviour
    {
        [SerializeField] private MeshFilter hatSlotFilter;
        [SerializeField] private MeshRenderer hatSlotRenderer;
        [SerializeField] private MeshFilter boardSlotFilter;
        [SerializeField] private MeshRenderer boardSlotRenderer;
        [SerializeField] private MeshRenderer[] outfitRenderers;

        private ShopCatalog _catalogCache;

        private void OnEnable()
        {
            PlayerProfile.Changed += OnProfileChanged;
            _catalogCache = PlayerProfile.Catalog;
            ApplyCurrentProfile();
        }

        private void OnDisable()
        {
            PlayerProfile.Changed -= OnProfileChanged;
        }

        private void OnProfileChanged()
        {
            _catalogCache = PlayerProfile.Catalog;
            ApplyCurrentProfile();
        }

        private void ApplyCurrentProfile()
        {
            if (_catalogCache == null) return;

            PlayerProfileData data = PlayerProfile.Data;

            // Hat
            ApplyEquipment(_catalogCache.defaultHat, data.equippedHat, hatSlotFilter, hatSlotRenderer);
            // Board
            ApplyEquipment(_catalogCache.defaultBoard, data.equippedBoard, boardSlotFilter, boardSlotRenderer);
            // Outfit
            ApplyOutfit(_catalogCache.defaultOutfit, data.equippedOutfit);
        }

        private void ApplyEquipment(EquipmentDefinition defaultEq, string equippedId,
            MeshFilter filter, MeshRenderer renderer)
        {
            if (_catalogCache == null) return;

            EquipmentDefinition eq = FindEquipment(equippedId);
            if (eq == null && defaultEq != null)
                eq = defaultEq;

            if (eq != null && eq.mesh != null && eq.material != null)
            {
                if (filter != null)
                    filter.sharedMesh = eq.mesh;
                if (renderer != null)
                    renderer.sharedMaterial = eq.material;
            }
        }

        private void ApplyOutfit(EquipmentDefinition defaultOutfit, string equippedOutfitId)
        {
            if (outfitRenderers == null || outfitRenderers.Length == 0 || _catalogCache == null) return;

            EquipmentDefinition outfit = FindEquipment(equippedOutfitId);
            if (outfit == null)
                outfit = defaultOutfit;

            if (outfit == null || outfit.outfitMaterials == null) return;

            for (int i = 0; i < outfitRenderers.Length && i < outfit.outfitMaterials.Length; i++)
            {
                if (outfitRenderers[i] != null && outfit.outfitMaterials[i] != null)
                    outfitRenderers[i].sharedMaterial = outfit.outfitMaterials[i];
            }
        }

        private EquipmentDefinition FindEquipment(string id)
        {
            if (string.IsNullOrEmpty(id) || _catalogCache == null || _catalogCache.equipment == null)
                return null;

            for (int i = 0; i < _catalogCache.equipment.Length; i++)
            {
                if (_catalogCache.equipment[i] != null && _catalogCache.equipment[i].id == id)
                    return _catalogCache.equipment[i];
            }
            return null;
        }
    }
}
