using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Coin Config", fileName = "CoinConfig")]
    public class CoinConfig : ScriptableObject
    {
        [SerializeField]
        private int pointsPerCoin = 200;

        [SerializeField]
        private int coinsPerLine = 5;

        [SerializeField]
        private float coinSpacingZ = 1.5f;

        [SerializeField]
        private float lineIntervalMin = 2f;

        [SerializeField]
        private float lineIntervalMax = 4f;

        [SerializeField]
        private float arcHeight = 1f;

        [SerializeField]
        private float spinSpeedDeg = 180f;

        [SerializeField]
        private float pickupHalfWidth = 0.4f;

        [SerializeField]
        private float pickupHalfLength = 0.4f;

        [SerializeField]
        private int poolDefaultCapacity = 40;

        [SerializeField]
        private int poolMaxSize = 80;

        public int PointsPerCoin => pointsPerCoin;

        public int CoinsPerLine => coinsPerLine;

        public float CoinSpacingZ => coinSpacingZ;

        public float LineIntervalMin => lineIntervalMin;

        public float LineIntervalMax => lineIntervalMax;

        public float ArcHeight => arcHeight;

        public float SpinSpeedDeg => spinSpeedDeg;

        public float PickupHalfWidth => pickupHalfWidth;

        public float PickupHalfLength => pickupHalfLength;

        public int PoolDefaultCapacity => poolDefaultCapacity;

        public int PoolMaxSize => poolMaxSize;

        void OnValidate()
        {
            if (pointsPerCoin <= 0) pointsPerCoin = 200;
            if (coinsPerLine <= 0) coinsPerLine = 5;
            if (coinSpacingZ <= 0f) coinSpacingZ = 1.5f;
            if (lineIntervalMin <= 0f) lineIntervalMin = 2f;
            if (lineIntervalMax <= 0f) lineIntervalMax = 4f;
            if (lineIntervalMax < lineIntervalMin) lineIntervalMax = lineIntervalMin;
            if (arcHeight <= 0f) arcHeight = 1f;
            if (spinSpeedDeg <= 0f) spinSpeedDeg = 180f;
            if (pickupHalfWidth <= 0f) pickupHalfWidth = 0.4f;
            if (pickupHalfLength <= 0f) pickupHalfLength = 0.4f;
            if (poolDefaultCapacity <= 0) poolDefaultCapacity = 40;
            if (poolMaxSize <= 0) poolMaxSize = 80;
        }
    }
}