using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Bonus Config")]
    public class BonusConfig : ScriptableObject
    {
        [System.Serializable]
        public struct BonusDescription
        {
            [FormerlySerializedAs("typ")]
            public BonusType type;
            [FormerlySerializedAs("prefab")]
            public RoadBonus prefab;
            [FormerlySerializedAs("kolorZnaku")]
            public Color signColor;
            [FormerlySerializedAs("ikonaUI")]
            public Sprite iconUI;
        }

        [FormerlySerializedAs("bonusy")]
        [SerializeField] private BonusDescription[] bonuses = new BonusDescription[3];

        [FormerlySerializedAs("kolorAktywny")]
        [Tooltip("Green color of active circle")] [SerializeField] private Color activeColor = new Color(0.20f, 0.85f, 0.30f, 1f);
        [FormerlySerializedAs("kolorNieaktywny")]
        [Tooltip("Gray color of inactive circle")] [SerializeField] private Color inactiveColor = new Color(0.55f, 0.55f, 0.55f, 0.55f);
        [FormerlySerializedAs("kolorZnakuNieaktywnego")]
        [Tooltip("Gray color of inactive sign")] [SerializeField] private Color inactiveSignColor = new Color(0.60f, 0.60f, 0.60f, 0.60f);

        [FormerlySerializedAs("obrysKolizji")]
        [Tooltip("Collision outline (width, height, depth)")] [SerializeField] private Vector3 colliderOutline = new Vector3(0.7f, 0.8f, 0.7f);
        [FormerlySerializedAs("predkoscObrotu")]
        [Tooltip("Rotation speed in degrees per second")] [SerializeField] private float rotationSpeed = 90f;
        [FormerlySerializedAs("wysokoscNadDroga")]
        [Tooltip("Height above road [y]")] [SerializeField] private float heightAboveRoad = 0.90f;

        [FormerlySerializedAs("rozgrzaniePuli")]
        [Tooltip("Pool warmup (number of objects)")] [SerializeField] private int poolWarmup = 2;
        [FormerlySerializedAs("maksPuli")]
        [Tooltip("Maximum number of objects in pool")] [SerializeField] private int maxPoolSize = 8;

        public BonusDescription Describe(BonusType type)
        {
            return bonuses[(int)type];
        }

        public Color ActiveColor => activeColor;
        public Color InactiveColor => inactiveColor;
        public Color InactiveSignColor => inactiveSignColor;
        public Vector3 ColliderOutline => colliderOutline;
        public float RotationSpeed => rotationSpeed;
        public float HeightAboveRoad => heightAboveRoad;
        public int PoolWarmup => poolWarmup;
        public int MaxPoolSize => maxPoolSize;

        void OnValidate()
        {
            if (bonuses.Length != 3)
            {
                Debug.LogWarning($@"BonusConfig: bonuses.Length = {bonuses.Length}, expected 3.", this);
            }

            for (int i = 0; i < bonuses.Length; i++)
            {
                if (bonuses[i].type != (BonusType)i)
                {
                    Debug.LogWarning($@"BonusConfig: bonuses[{i}].type = {bonuses[i].type}, expected {(BonusType)i}.", this);
                }
            }
        }
    }
}
