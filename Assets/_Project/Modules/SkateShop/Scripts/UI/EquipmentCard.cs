using UnityEngine;
using Game.Progression;
using UnityEngine.UI;
using System.Text;

namespace Game.SkateShop.UI
{
    public class EquipmentCard : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Text nameText;
        [SerializeField] private Text statusText;
        [SerializeField] private Text modifiersText;
        [SerializeField] private Button equipButton;
        [SerializeField] private Text equipButtonText;

        private EquipmentDefinition _equipment;
        private EquipmentSlot _slot;
        private string _cachedModifiersLabel;

        private void Awake()
        {
            // Podpięcie tylko raz: karty z puli są ponownie inicjalizowane, więc nie w Initialize.
            if (equipButton != null)
                equipButton.onClick.AddListener(OnButtonClicked);
        }

        public void Initialize(EquipmentDefinition equipment, EquipmentSlot slot)
        {
            _equipment = equipment;
            _slot = slot;

            if (nameText != null)
                nameText.text = equipment.displayName;

            // Build modifiers label once at initialization
            BuildModifiersLabel();

            if (modifiersText != null)
                modifiersText.text = _cachedModifiersLabel;

            UpdateStatus();
        }

        private void BuildModifiersLabel()
        {
            if (_equipment == null)
            {
                _cachedModifiersLabel = "";
                return;
            }

            GearModifiers mod = _equipment.modifiers;
            StringBuilder sb = new StringBuilder();
            bool hasAny = false;

            if (mod.speedPercent != 0)
            {
                sb.Append(FormatModifier("Speed", mod.speedPercent));
                hasAny = true;
            }
            if (mod.jumpPercent != 0)
            {
                if (hasAny) sb.Append("\n");
                sb.Append(FormatModifier("Jump", mod.jumpPercent));
                hasAny = true;
            }
            if (mod.crouchPercent != 0)
            {
                if (hasAny) sb.Append("\n");
                sb.Append(FormatModifier("Crouch", mod.crouchPercent));
                hasAny = true;
            }
            if (mod.steerPercent != 0)
            {
                if (hasAny) sb.Append("\n");
                sb.Append(FormatModifier("Steer", mod.steerPercent));
                hasAny = true;
            }

            _cachedModifiersLabel = hasAny ? sb.ToString() : "";
        }

        private string FormatModifier(string statName, float value)
        {
            string sign = value > 0 ? "+" : "";
            return $"{statName} {sign}{value:F0}%";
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
                else
                    statusText.text = "$" + _equipment.price;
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

            PlayerProfileData data = PlayerProfile.Data;

            switch (eq.slot)
            {
                case EquipmentSlot.Hat:
                    return eq.id == data.equippedHat;
                case EquipmentSlot.Shirt:
                    return eq.id == data.equippedShirt;
                case EquipmentSlot.Pants:
                    return eq.id == data.equippedPants;
                case EquipmentSlot.Shoes:
                    return eq.id == data.equippedShoes;
                case EquipmentSlot.Outfit:
                    return eq.id == data.equippedOutfit;
                case EquipmentSlot.Board:
                    return eq.id == data.equippedBoard;
            }
            return false;
        }

        public void OnButtonClicked()
        {
            if (_equipment == null) return;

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
