#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Game.Progression;

namespace Game.Editor
{
    public static class SkateShopDataBuilder
    {
        [MenuItem("Game/SkateShop/Generate Data Assets")]
        public static void GenerateAll()
        {
            SkateShopPaths.EnsureFolder("Assets/_Project/Shared/Scripts/Progression");
            SkateShopPaths.EnsureFolder("Assets/_Project/Modules/SkateShop/Data");
            SkateShopPaths.EnsureFolder("Assets/_Project/Modules/SkateShop/Resources");

            // Create Skill Definitions
            CreateSkill("Skill_Speed", SkillType.Speed, "Speed", 10, 0.04f, 0.05f);
            CreateSkill("Skill_Strength", SkillType.Strength, "Strength", 10, 0.06f, 0.05f);
            CreateSkill("Skill_Jump", SkillType.Jump, "Jump", 10, 0.05f, 0.05f);

            // Create Progression Config
            CreateProgressionConfig();

            // Create Equipment
            CreateEquipment("Equipment_Hat_Beanie", EquipmentSlot.Hat, "Beanie", 0, 1, SkillType.Strength, 0.05f, "hat_beanie");
            CreateEquipment("Equipment_Hat_Snapback", EquipmentSlot.Hat, "Snapback Daszkiem", 500, 5, SkillType.Strength, 0.05f, "hat_snapback");
            CreateEquipment("Equipment_Hat_Helmet", EquipmentSlot.Hat, "Kask Pro", 2000, 12, SkillType.Strength, 0.12f, "hat_helmet");
            CreateEquipment("Equipment_Outfit_Basic", EquipmentSlot.Outfit, "T-Shirt + Szorty", 0, 1, SkillType.Speed, 0.05f, "outfit_basic");
            CreateEquipment("Equipment_Outfit_Flannel", EquipmentSlot.Outfit, "Flanela + Bojówki", 750, 6, SkillType.Speed, 0.05f, "outfit_flannel");
            CreateEquipment("Equipment_Outfit_Pro", EquipmentSlot.Outfit, "Koszulka Pro", 2500, 14, SkillType.Speed, 0.10f, "outfit_pro");
            CreateEquipment("Equipment_Board_Garage", EquipmentSlot.Board, "Garage Deck", 0, 1, SkillType.Jump, 0.05f, "board_garage");
            CreateEquipment("Equipment_Board_Flame", EquipmentSlot.Board, "Flame Deck", 600, 4, SkillType.Jump, 0.05f, "board_flame");
            CreateEquipment("Equipment_Board_GoldPro", EquipmentSlot.Board, "Gold Pro Deck", 3000, 15, SkillType.Jump, 0.12f, "board_goldpro");

            // Create Shop Catalog
            CreateShopCatalog();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("SkateShopDataBuilder: assety danych wygenerowane.");
        }

        private static void CreateSkill(string name, SkillType type, string displayName, int maxLevel, float valuePerLevel, float bonusValue)
        {
            string path = "Assets/_Project/Modules/SkateShop/Data/" + name + ".asset";
            SkillDefinition skill = ScriptableObject.CreateInstance<SkillDefinition>();
            skill.type = type;
            skill.displayName = displayName;
            skill.icon = null;
            skill.maxLevel = maxLevel;
            skill.valuePerLevel = valuePerLevel;
            skill.upgradeCost = new int[maxLevel];
            skill.requiredPlayerLevel = new int[maxLevel];

            for (int i = 0; i < maxLevel; i++)
            {
                skill.upgradeCost[i] = Mathf.CeilToInt(100f * Mathf.Pow(i + 1, 1.5f));
                skill.requiredPlayerLevel[i] = i + 1;
            }

            CreateAsset(skill, path);
        }

        private static void CreateProgressionConfig()
        {
            string path = "Assets/_Project/Modules/SkateShop/Data/ProgressionConfig.asset";
            ProgressionConfig config = ScriptableObject.CreateInstance<ProgressionConfig>();
            config.expToNextLevel = new int[20];
            for (int i = 0; i < 20; i++)
            {
                config.expToNextLevel[i] = 100 + 50 * i;
            }
            config.startingFunds = 200;
            config.expPerMeter = 0.1f;
            config.fundsPerMeter = 0.05f;
            config.expPerBonus = 10;

            CreateAsset(config, path);
        }

        private static void CreateEquipment(string name, EquipmentSlot slot, string displayName, int price, int requiredLevel, SkillType bonusStat, float bonusValue, string id)
        {
            string path = "Assets/_Project/Modules/SkateShop/Data/" + name + ".asset";
            EquipmentDefinition eq = ScriptableObject.CreateInstance<EquipmentDefinition>();
            eq.id = id;
            eq.slot = slot;
            eq.displayName = displayName;
            eq.icon = null;
            eq.price = price;
            eq.requiredPlayerLevel = requiredLevel;
            eq.bonusStat = bonusStat;
            eq.bonusValue = bonusValue;

            if (slot == EquipmentSlot.Hat)
            {
                eq.mesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Project/Modules/SkateShop/Art/Meshes/Mesh_Hat_Beanie.asset");
                eq.material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Modules/SkateShop/Art/Materials/M_Hat_Beanie.mat");
            }
            else if (slot == EquipmentSlot.Board)
            {
                eq.mesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/_Project/Modules/SkateShop/Art/Meshes/Mesh_Board_Standard.asset");
                eq.material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Modules/SkateShop/Art/Materials/M_Board_Garage.mat");
            }
            else if (slot == EquipmentSlot.Outfit)
            {
                eq.outfitMaterials = new Material[3]
                {
                    AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Modules/SkateShop/Art/Materials/M_Outfit_Basic_Shirt.mat"),
                    AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Modules/SkateShop/Art/Materials/M_Outfit_Basic_Pants.mat"),
                    AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Modules/SkateShop/Art/Materials/M_Outfit_Basic_Shoes.mat")
                };
            }

            CreateAsset(eq, path);
        }

        private static void CreateShopCatalog()
        {
            string path = "Assets/_Project/Modules/SkateShop/Resources/ShopCatalog.asset";
            ShopCatalog catalog = ScriptableObject.CreateInstance<ShopCatalog>();

            catalog.progression = AssetDatabase.LoadAssetAtPath<ProgressionConfig>("Assets/_Project/Modules/SkateShop/Data/ProgressionConfig.asset");

            List<SkillDefinition> skills = new List<SkillDefinition>();
            skills.Add(AssetDatabase.LoadAssetAtPath<SkillDefinition>("Assets/_Project/Modules/SkateShop/Data/Skill_Speed.asset"));
            skills.Add(AssetDatabase.LoadAssetAtPath<SkillDefinition>("Assets/_Project/Modules/SkateShop/Data/Skill_Strength.asset"));
            skills.Add(AssetDatabase.LoadAssetAtPath<SkillDefinition>("Assets/_Project/Modules/SkateShop/Data/Skill_Jump.asset"));
            catalog.skills = skills.ToArray();

            List<EquipmentDefinition> equipment = new List<EquipmentDefinition>();
            equipment.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Hat_Beanie.asset"));
            equipment.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Hat_Snapback.asset"));
            equipment.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Hat_Helmet.asset"));
            equipment.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Outfit_Basic.asset"));
            equipment.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Outfit_Flannel.asset"));
            equipment.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Outfit_Pro.asset"));
            equipment.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Board_Garage.asset"));
            equipment.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Board_Flame.asset"));
            equipment.Add(AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Board_GoldPro.asset"));
            catalog.equipment = equipment.ToArray();

            catalog.defaultHat = AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Hat_Beanie.asset");
            catalog.defaultOutfit = AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Outfit_Basic.asset");
            catalog.defaultBoard = AssetDatabase.LoadAssetAtPath<EquipmentDefinition>("Assets/_Project/Modules/SkateShop/Data/Equipment_Board_Garage.asset");

            CreateAsset(catalog, path);
        }

        private static void CreateAsset(Object obj, string path)
        {
            Object existing = AssetDatabase.LoadAssetAtPath<Object>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(obj, existing);
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(obj);
            }
            else
            {
                AssetDatabase.CreateAsset(obj, path);
            }
        }
    }
}
#endif
