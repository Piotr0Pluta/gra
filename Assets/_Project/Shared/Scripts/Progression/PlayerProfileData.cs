using System;

namespace Game.Progression
{
    [Serializable]
    public struct PlayerProfileData
    {
        public int version;
        public int level;
        public int exp;
        public int funds;
        public int[] skillLevels;
        public string[] ownedItemIds;
        public string equippedHat;
        public string equippedOutfit;
        public string equippedBoard;
        public string equippedShirt;
        public string equippedPants;
        public string equippedShoes;
    }
}
