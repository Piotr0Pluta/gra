using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Progression
{
    public static class PlayerProfile
    {
        private static PlayerProfileData _data;
        private static ShopCatalog _catalog;
        private static PlayerStats _stats;
        private static bool _initialized;

        public static PlayerProfileData Data => _data;
        public static ShopCatalog Catalog
        {
            get
            {
                if (_catalog == null)
                {
                    _catalog = Resources.Load<ShopCatalog>("ShopCatalog");
                }
                return _catalog;
            }
        }
        public static PlayerStats Stats => _stats;

        public static event Action Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _data = new PlayerProfileData();
            _catalog = null;
            _stats = new PlayerStats(1f, 1f, 1f);
            _initialized = false;
            LoadData();
        }

        static PlayerProfile()
        {
            LoadData();
        }

        private static void LoadData()
        {
            if (!_initialized)
            {
                _data = ProfileStorage.Load();
                // Migracja jednorazowa z equippedOutfit na nowe sloty
                if (!string.IsNullOrEmpty(_data.equippedOutfit) && 
                    string.IsNullOrEmpty(_data.equippedShirt) && 
                    string.IsNullOrEmpty(_data.equippedPants) && 
                    string.IsNullOrEmpty(_data.equippedShoes))
                {
                    // Ustaw domyślne wartości z katalogu, jeśli istnieje
                    if (Catalog != null)
                    {
                        if (Catalog.defaultShirt != null)
                            _data.equippedShirt = Catalog.defaultShirt.id;
                        if (Catalog.defaultPants != null)
                            _data.equippedPants = Catalog.defaultPants.id;
                        if (Catalog.defaultShoes != null)
                            _data.equippedShoes = Catalog.defaultShoes.id;
                        
                        // Zapisz zmigrowane dane
                        Save();
                    }
                }
                // Dodaj domyślne przedmioty z katalogu do ownedItemIds, jeśli ich brak
                EnsureDefaultItemsOwned();
                RecalculateStats();
                _initialized = true;
            }
        }

        private static void EnsureDefaultItemsOwned()
        {
            if (Catalog == null) return;

            bool addedAny = false;

            if (Catalog.defaultHat != null)
                addedAny |= TryAddOwnedItem(Catalog.defaultHat.id);
            if (Catalog.defaultOutfit != null)
                addedAny |= TryAddOwnedItem(Catalog.defaultOutfit.id);
            if (Catalog.defaultBoard != null)
                addedAny |= TryAddOwnedItem(Catalog.defaultBoard.id);
            if (Catalog.defaultShirt != null)
                addedAny |= TryAddOwnedItem(Catalog.defaultShirt.id);
            if (Catalog.defaultPants != null)
                addedAny |= TryAddOwnedItem(Catalog.defaultPants.id);
            if (Catalog.defaultShoes != null)
                addedAny |= TryAddOwnedItem(Catalog.defaultShoes.id);

            if (addedAny)
                Save();
        }

        private static bool TryAddOwnedItem(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;

            // Sprawdź czy już istnieje
            if (_data.ownedItemIds != null)
            {
                for (int i = 0; i < _data.ownedItemIds.Length; i++)
                {
                    if (_data.ownedItemIds[i] == id)
                        return false;
                }
            }

            // Dodaj nowy element
            if (_data.ownedItemIds == null)
            {
                _data.ownedItemIds = new string[] { id };
            }
            else
            {
                string[] newOwned = new string[_data.ownedItemIds.Length + 1];
                Array.Copy(_data.ownedItemIds, newOwned, _data.ownedItemIds.Length);
                newOwned[_data.ownedItemIds.Length] = id;
                _data.ownedItemIds = newOwned;
            }
            return true;
        }

        private static void RecalculateStats()
        {
            float speedMult = 1f;
            float strengthMult = 1f;
            float jumpMult = 1f;

            if (Catalog != null && Catalog.skills != null)
            {
                foreach (SkillDefinition skill in Catalog.skills)
                {
                    if (skill == null) continue;

                    int level = GetSkillLevel(skill.type);
                    if (level > 0)
                    {
                        if (skill.type == SkillType.Speed)
                            speedMult += level * skill.valuePerLevel;
                        else if (skill.type == SkillType.Strength)
                            strengthMult += level * skill.valuePerLevel;
                        else if (skill.type == SkillType.Jump)
                            jumpMult += level * skill.valuePerLevel;
                    }
                }
            }

            // Bonusy z装备
            if (Catalog != null && Catalog.equipment != null)
            {
                foreach (EquipmentDefinition eq in Catalog.equipment)
                {
                    if (eq == null) continue;

                    if (IsEquipped(eq) && eq.bonusStat != 0)
                    {
                        if (eq.bonusStat == SkillType.Speed)
                            speedMult += eq.bonusValue;
                        else if (eq.bonusStat == SkillType.Strength)
                            strengthMult += eq.bonusValue;
                        else if (eq.bonusStat == SkillType.Jump)
                            jumpMult += eq.bonusValue;
                    }
                }
            }

            _stats = new PlayerStats(speedMult, strengthMult, jumpMult);
        }

        private static int GetSkillLevel(SkillType type)
        {
            if (_data.skillLevels == null || (int)type < 0 || (int)type >= _data.skillLevels.Length)
            {
                return 0;
            }
            return _data.skillLevels[(int)type];
        }

        private static bool IsEquipped(EquipmentDefinition eq)
        {
            if (eq.slot == EquipmentSlot.Hat)
                return eq.id == _data.equippedHat;
            if (eq.slot == EquipmentSlot.Outfit)
                return eq.id == _data.equippedOutfit;
            if (eq.slot == EquipmentSlot.Board)
                return eq.id == _data.equippedBoard;
            if (eq.slot == EquipmentSlot.Shirt)
                return eq.id == _data.equippedShirt;
            if (eq.slot == EquipmentSlot.Pants)
                return eq.id == _data.equippedPants;
            if (eq.slot == EquipmentSlot.Shoes)
                return eq.id == _data.equippedShoes;
            return false;
        }

        public static void AddExp(int amount)
        {
            LoadData();
            _data.exp += amount;
            while (Catalog != null && Catalog.progression != null)
            {
                int required = GetRequiredExpForNextLevel();
                if (_data.exp >= required && _data.level < 20)
                {
                    _data.exp -= required;
                    _data.level++;
                }
                else
                {
                    break;
                }
            }
            Save();
        }

        public static void AddFunds(int amount)
        {
            LoadData();
            _data.funds += amount;
            Save();
        }

        public static bool TryUpgradeSkill(SkillType type)
        {
            LoadData();
            if (Catalog == null || Catalog.skills == null)
                return false;

            foreach (SkillDefinition skill in Catalog.skills)
            {
                if (skill != null && skill.type == type)
                {
                    return TryUpgradeSkill(skill);
                }
            }
            return false;
        }

        private static bool TryUpgradeSkill(SkillDefinition skill)
        {
            if (skill == null) return false;

            int currentLevel = GetSkillLevel(skill.type);
            if (currentLevel >= skill.maxLevel)
                return false;

            int nextLevel = currentLevel + 1;
            if (_data.level < skill.requiredPlayerLevel[currentLevel])
                return false;

            if (_data.funds < skill.upgradeCost[currentLevel])
                return false;

            _data.funds -= skill.upgradeCost[currentLevel];
            _data.skillLevels[(int)skill.type]++;
            RecalculateStats();
            Save();
            Changed?.Invoke();
            return true;
        }

        public static bool TryBuy(EquipmentDefinition equipment)
        {
            LoadData();
            if (equipment == null) return false;

            if (_data.level < equipment.requiredPlayerLevel)
                return false;

            if (_data.funds < equipment.price)
                return false;

            if (!IsOwned(equipment))
            {
                _data.funds -= equipment.price;
                AddOwnedItem(equipment.id);
            }

            Equip(equipment);
            Save();
            Changed?.Invoke();
            return true;
        }

        private static bool IsOwned(EquipmentDefinition equipment)
        {
            if (equipment == null) return false;
            if (_data.ownedItemIds == null) return false;
            for (int i = 0; i < _data.ownedItemIds.Length; i++)
            {
                if (_data.ownedItemIds[i] == equipment.id)
                    return true;
            }
            return false;
        }

        private static void AddOwnedItem(string id)
        {
            if (string.IsNullOrEmpty(id)) return;

            if (_data.ownedItemIds == null)
            {
                _data.ownedItemIds = new string[] { id };
                return;
            }

            for (int i = 0; i < _data.ownedItemIds.Length; i++)
            {
                if (_data.ownedItemIds[i] == id)
                    return;
            }

            string[] newOwned = new string[_data.ownedItemIds.Length + 1];
            Array.Copy(_data.ownedItemIds, newOwned, _data.ownedItemIds.Length);
            newOwned[_data.ownedItemIds.Length] = id;
            _data.ownedItemIds = newOwned;
        }

        public static void Equip(EquipmentDefinition equipment)
        {
            LoadData();
            if (equipment == null) return;

            if (equipment.slot == EquipmentSlot.Hat)
                _data.equippedHat = equipment.id;
            else if (equipment.slot == EquipmentSlot.Outfit)
                _data.equippedOutfit = equipment.id;
            else if (equipment.slot == EquipmentSlot.Board)
                _data.equippedBoard = equipment.id;
            else if (equipment.slot == EquipmentSlot.Shirt)
                _data.equippedShirt = equipment.id;
            else if (equipment.slot == EquipmentSlot.Pants)
                _data.equippedPants = equipment.id;
            else if (equipment.slot == EquipmentSlot.Shoes)
                _data.equippedShoes = equipment.id;

            RecalculateStats();
            Save();
            Changed?.Invoke();
        }

        public static int GetRequiredExpForNextLevel()
        {
            if (Catalog == null || Catalog.progression == null || _data.level <= 0 || _data.level >= 20)
                return 1000;
            int idx = _data.level - 1;
            if (idx < 0 || idx >= Catalog.progression.expToNextLevel.Length)
                return 1000;
            return Catalog.progression.expToNextLevel[idx];
        }

        public static void Save()
        {
            ProfileStorage.Save(_data);
        }
    }
}
