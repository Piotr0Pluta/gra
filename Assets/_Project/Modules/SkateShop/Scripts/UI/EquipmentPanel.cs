using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Game.Progression;

namespace Game.SkateShop.UI
{
    public class EquipmentPanel : MonoBehaviour
    {
        [SerializeField] private EquipmentCard[] hatCards;
        [SerializeField] private EquipmentCard[] outfitCards;
        [SerializeField] private EquipmentCard[] boardCards;
        [SerializeField] private ToggleGroup toggleGroup;

        private Dictionary<EquipmentSlot, EquipmentCard[]> _cardsBySlot;

        private void Awake()
        {
            _cardsBySlot = new Dictionary<EquipmentSlot, EquipmentCard[]>
            {
                { EquipmentSlot.Hat, hatCards },
                { EquipmentSlot.Outfit, outfitCards },
                { EquipmentSlot.Board, boardCards }
            };
        }

        private void OnEnable()
        {
            PlayerProfile.Changed += OnProfileChanged;
            RefreshCards();
        }

        private void OnDisable()
        {
            PlayerProfile.Changed -= OnProfileChanged;
        }

        private void OnProfileChanged()
        {
            RefreshCards();
        }

        private void RefreshCards()
        {
            ShopCatalog catalog = PlayerProfile.Catalog;
            if (catalog == null || catalog.equipment == null)
                return;

            // Group equipment by slot
            Dictionary<EquipmentSlot, List<EquipmentDefinition>> equipmentBySlot =
                new Dictionary<EquipmentSlot, List<EquipmentDefinition>>();

            for (int i = 0; i < catalog.equipment.Length; i++)
            {
                EquipmentDefinition eq = catalog.equipment[i];
                if (eq == null) continue;

                if (!equipmentBySlot.ContainsKey(eq.slot))
                    equipmentBySlot[eq.slot] = new List<EquipmentDefinition>();
                equipmentBySlot[eq.slot].Add(eq);
            }

            // Populate cards for each slot
            foreach (var kvp in _cardsBySlot)
            {
                EquipmentSlot slot = kvp.Key;
                EquipmentCard[] cards = kvp.Value;

                if (!equipmentBySlot.ContainsKey(slot)) continue;

                List<EquipmentDefinition> slotEquipment = equipmentBySlot[slot];
                for (int i = 0; i < cards.Length && i < slotEquipment.Count; i++)
                {
                    if (cards[i] != null)
                        cards[i].Initialize(slotEquipment[i], slot);
                }
            }
        }
    }
}
