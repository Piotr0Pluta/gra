using System;

namespace Game.Progression
{
    public struct LoadoutSelection
    {
        public EquipmentDefinition Hat;
        public EquipmentDefinition Shirt;
        public EquipmentDefinition Pants;
        public EquipmentDefinition Shoes;
        public EquipmentDefinition Board;
    }

    public static class LoadoutResolver
    {
        public static void Resolve(PlayerProfileData data, ShopCatalog catalog, ref LoadoutSelection selection)
        {
            if (catalog == null || catalog.equipment == null)
                return;

            EquipmentDefinition[] equipment = catalog.equipment;
            
            // Helper function to find equipment by ID
            EquipmentDefinition FindEquipmentById(string id)
            {
                if (string.IsNullOrEmpty(id))
                    return null;

                for (int i = 0; i < equipment.Length; i++)
                {
                    if (equipment[i] != null && equipment[i].id == id)
                        return equipment[i];
                }
                return null;
            }

            // Resolve each slot, fallback to default if not found
            selection.Hat = FindEquipmentById(data.equippedHat);
            if (selection.Hat == null && catalog.defaultHat != null)
                selection.Hat = catalog.defaultHat;

            selection.Board = FindEquipmentById(data.equippedBoard);
            if (selection.Board == null && catalog.defaultBoard != null)
                selection.Board = catalog.defaultBoard;

            selection.Shirt = FindEquipmentById(data.equippedShirt);
            if (selection.Shirt == null && catalog.defaultShirt != null)
                selection.Shirt = catalog.defaultShirt;

            selection.Pants = FindEquipmentById(data.equippedPants);
            if (selection.Pants == null && catalog.defaultPants != null)
                selection.Pants = catalog.defaultPants;

            selection.Shoes = FindEquipmentById(data.equippedShoes);
            if (selection.Shoes == null && catalog.defaultShoes != null)
                selection.Shoes = catalog.defaultShoes;
        }

        public static LoadoutModifiers ComputeModifiers(in LoadoutSelection selection)
        {
            float speedSum = 0f;
            float jumpSum = 0f;
            float crouchSum = 0f;
            float steerSum = 0f;

            // Accumulate modifiers from each equipment slot
            if (selection.Hat != null)
            {
                speedSum += selection.Hat.modifiers.speedPercent;
                jumpSum += selection.Hat.modifiers.jumpPercent;
                crouchSum += selection.Hat.modifiers.crouchPercent;
                steerSum += selection.Hat.modifiers.steerPercent;
            }

            if (selection.Shirt != null)
            {
                speedSum += selection.Shirt.modifiers.speedPercent;
                jumpSum += selection.Shirt.modifiers.jumpPercent;
                crouchSum += selection.Shirt.modifiers.crouchPercent;
                steerSum += selection.Shirt.modifiers.steerPercent;
            }

            if (selection.Pants != null)
            {
                speedSum += selection.Pants.modifiers.speedPercent;
                jumpSum += selection.Pants.modifiers.jumpPercent;
                crouchSum += selection.Pants.modifiers.crouchPercent;
                steerSum += selection.Pants.modifiers.steerPercent;
            }

            if (selection.Shoes != null)
            {
                speedSum += selection.Shoes.modifiers.speedPercent;
                jumpSum += selection.Shoes.modifiers.jumpPercent;
                crouchSum += selection.Shoes.modifiers.crouchPercent;
                steerSum += selection.Shoes.modifiers.steerPercent;
            }

            if (selection.Board != null)
            {
                speedSum += selection.Board.modifiers.speedPercent;
                jumpSum += selection.Board.modifiers.jumpPercent;
                crouchSum += selection.Board.modifiers.crouchPercent;
                steerSum += selection.Board.modifiers.steerPercent;
            }

            // Convert percentages to multipliers and clamp to [0.85, 1.15]
            float speedMult = 1f + speedSum / 100f;
            float jumpMult = 1f + jumpSum / 100f;
            float crouchMult = 1f + crouchSum / 100f;
            float steerMult = 1f + steerSum / 100f;

            speedMult = Math.Clamp(speedMult, 0.85f, 1.15f);
            jumpMult = Math.Clamp(jumpMult, 0.85f, 1.15f);
            crouchMult = Math.Clamp(crouchMult, 0.85f, 1.15f);
            steerMult = Math.Clamp(steerMult, 0.85f, 1.15f);

            return new LoadoutModifiers(speedMult, jumpMult, crouchMult, steerMult);
        }

        public static LoadoutModifiers ComputeModifiers(PlayerProfileData data, ShopCatalog catalog)
        {
            LoadoutSelection selection = new LoadoutSelection();
            Resolve(data, catalog, ref selection);
            return ComputeModifiers(in selection);
        }
    }
}