using UnityEngine;
using UnityEngine.Serialization;
using Game.Scenery;

// Terrain configuration for dynamic system
namespace Game.Scenery
{
    [System.Serializable]
    public struct SegmentVariant
    {
        public GameObject prefab;
        [FormerlySerializedAs("waga")] public float weight;
        [FormerlySerializedAs("rozmiarPuli")] public int poolSize;
    }

    [CreateAssetMenu(menuName = "Game/Terrain Config")]
    public class TerrainConfig : ScriptableObject
    {
        [FormerlySerializedAs("dlugoscSegmentu")]
        [SerializeField]
        private float segmentLength = 22f;

        [FormerlySerializedAs("offsetOdDrogi")]
        [SerializeField]
        private float offsetFromRoad = 2.5f;

        [FormerlySerializedAs("zapasPrzod")]
        [SerializeField]
        private int frontBuffer = 3;

        [FormerlySerializedAs("warianty")]
        [SerializeField]
        private SegmentVariant[] variants;

        [FormerlySerializedAs("szansaObsadzeniaPunktu")]
        [SerializeField]
        private float seedingChance = 0.6f;

        [FormerlySerializedAs("maxDrzewNaSegment")]
        [SerializeField]
        private int maxTreesPerSegment = 8;

        public float SegmentLength => segmentLength;

        public float OffsetFromRoad => offsetFromRoad;

        public int FrontBuffer => frontBuffer;

        public SegmentVariant[] Variants => variants;

        public float SeedingChance => seedingChance;

        public int MaxTreesPerSegment => maxTreesPerSegment;

#if UNITY_EDITOR
        void OnValidate()
        {
            if (segmentLength < 20f)
            {
                segmentLength = 20f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (segmentLength > 25f)
            {
                segmentLength = 25f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (offsetFromRoad < 0f)
            {
                offsetFromRoad = 0f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (frontBuffer < 1)
            {
                frontBuffer = 1;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (seedingChance < 0f)
            {
                seedingChance = 0f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (seedingChance > 1f)
            {
                seedingChance = 1f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (maxTreesPerSegment < 0)
            {
                maxTreesPerSegment = 0;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (variants != null && variants.Length > 0)
            {
                float totalWeight = 0f;
                for (int i = 0; i < variants.Length; i++)
                {
                    totalWeight += variants[i].weight;

                    if (variants[i].weight <= 0f)
                    {
                        variants[i].weight = 1f;
                        UnityEditor.EditorUtility.SetDirty(this);
                    }

                    if (variants[i].poolSize < 1)
                    {
                        variants[i].poolSize = 4;
                        UnityEditor.EditorUtility.SetDirty(this);
                    }

                    if (variants[i].prefab == null)
                    {
                        Debug.LogWarning("TerrainConfig: Variant " + i + " has null as prefab.", this);
                    }
                }

                if (totalWeight <= 0f)
                {
                    Debug.LogError("TerrainConfig: Sum of weights must be greater than zero.", this);
                }
            }
        }
#endif
    }
}