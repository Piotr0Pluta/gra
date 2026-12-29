using UnityEngine;
using Game.Progression;
using UnityEngine.UI;

namespace Game.SkateShop.UI
{
    public class EquipmentCard : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Text nameText;
        [SerializeField] private Text statusText;
        [SerializeField] private Button equipButton;
        [SerializeField] private Text equipButtonText;

        private EquipmentDefinition _equipment;
        private EquipmentSlot _slot;

        public void Initialize(EquipmentDefinition equipment, EquipmentSlot slot)
        {
            _equipment = equipment;
            _slot = slot;

            if (nameText != null)
                nameText.text = equipment.displayName;

            UpdateStatus();
        }

        private void OnEnable()
        {
            PlayerProfile.Changed += OnProfileChanged;
            UpdateStatus();
        }

        private void OnDisable()
        {
            PlayerProfile.Changed -= OnProfileChanged;
        }

        private void OnProfileChanged()
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (_equipment == null) return;

            PlayerProfileData data = PlayerProfile.Data;
            ShopCatalog catalog = PlayerProfile.Catalog;

            bool isOwned = IsOwned(_equipment.id);
            bool isEquipped = IsEquipped(_equipment);
            bool canAfford = data.funds >= _equipment.price;
            bool canLevel = data.level >= _equipment.requiredPlayerLevel;

            bool isLocked = !canLevel;
            bool canBuy = !isOwned && canAfford && !isLocked;
            bool canEquip = isOwned && !isEquipped;

            if (statusText != null)
            {
                if (isLocked)
                    statusText.text = "LVL " + _equipment.requiredPlayerLevel;
                else if (!isOwned && canAfford)
                    statusText.text = "BUY $" + _equipment.price;
                else if (isOwned && !isEquipped)
                    statusText.text = "EQUIP";
                else if (isEquipped)
                    statusText.text = "EQUIPPED";
            }

            if (equipButton != null)
            {
                equipButton.interactable = canBuy || canEquip;
            }

            if (equipButtonText != null)
            {
                if (canBuy)
                    equipButtonText.text = "BUY";
                else if (canEquip)
                    equipButtonText.text = "EQUIP";
                else if (isEquipped)
                    equipButtonText.text = "EQUIPPED";
                else
                    equipButtonText.text = "";
            }
        }

        private bool IsOwned(string id)
        {
            if (string.IsNullOrEmpty(id) || PlayerProfile.Data.ownedItemIds == null)
                return false;

            for (int i = 0; i < PlayerProfile.Data.ownedItemIds.Length; i++)
            {
                if (PlayerProfile.Data.ownedItemIds[i] == id)
                    return true;
            }
            return false;
        }

        private bool IsEquipped(EquipmentDefinition eq)
        {
            if (eq == null) return false;
            if (eq.slot == EquipmentSlot.Hat)
                return eq.id == PlayerProfile.Data.equippedHat;
            if (eq.slot == EquipmentSlot.Outfit)
                return eq.id == PlayerProfile.Data.equippedOutfit;
            if (eq.slot == EquipmentSlot.Board)
                return eq.id == PlayerProfile.Data.equippedBoard;
            return false;
        }

        public void OnButtonClicked()
        {
            if (_equipment == null) return;

            PlayerProfileData data = PlayerProfile.Data;
            bool isOwned = IsOwned(_equipment.id);

            if (!isOwned)
            {
                PlayerProfile.TryBuy(_equipment);
            }
            else
            {
                PlayerProfile.Equip(_equipment);
            }
        }
    }
}
