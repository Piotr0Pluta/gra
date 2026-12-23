using UnityEngine;
using UnityEngine.Serialization;
using Game.Scenery;

// Tree configuration for dynamic scenery system
namespace Game.Scenery
{
    [System.Serializable]
    public struct TreeVariant
    {
        public GameObject prefab;
        [FormerlySerializedAs("waga")] public float weight;
        [FormerlySerializedAs("rozmiarPuli")] public int poolSize;
    }

    [CreateAssetMenu(menuName = "Game/Tree Config")]
    public class TreeConfig : ScriptableObject
    {
        [SerializeField]
        private TreeVariant[] variants;

        [FormerlySerializedAs("marginesOdDrogi")]
        [SerializeField]
        private float marginFromRoad = 1.5f;

        [FormerlySerializedAs("szerokoscPasa")]
        [SerializeField]
        private float stripWidth = 12f;

        [FormerlySerializedAs("minSkupisko")]
        [SerializeField]
        private int minCluster = 3;

        [FormerlySerializedAs("maxSkupisko")]
        [SerializeField]
        private int maxCluster = 7;

        [FormerlySerializedAs("szansaSkupiska")]
        [SerializeField]
        private float clusterChance = 0.8f;

        [FormerlySerializedAs("promienSkupiska")]
        [SerializeField]
        private float clusterRadius = 3f;

        [FormerlySerializedAs("skalaMin")]
        [SerializeField]
        private float scaleMin = 0.8f;

        [FormerlySerializedAs("skalaMax")]
        [SerializeField]
        private float scaleMax = 1.35f;

        [FormerlySerializedAs("odstepZMin")]
        [SerializeField]
        private float minIntervalZ = 9f;

        [FormerlySerializedAs("odstepZMax")]
        [SerializeField]
        private float maxIntervalZ = 15f;

        public TreeVariant[] Variants => variants;

        public float MarginFromRoad => marginFromRoad;

        public float StripWidth => stripWidth;

        public int MinCluster => minCluster;

        public int MaxCluster => maxCluster;

        public float ClusterChance => clusterChance;

        public float ClusterRadius => clusterRadius;

        public float ScaleMin => scaleMin;

        public float ScaleMax => scaleMax;

        public float MinIntervalZ => minIntervalZ;

        public float MaxIntervalZ => maxIntervalZ;

#if UNITY_EDITOR
        void OnValidate()
        {
            if (minCluster < 1)
            {
                minCluster = 1;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (maxCluster < minCluster)
            {
                maxCluster = minCluster;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (clusterChance < 0f)
            {
                clusterChance = 0f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (clusterChance > 1f)
            {
                clusterChance = 1f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (clusterRadius < 0f)
            {
                clusterRadius = 0f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (scaleMin <= 0f)
            {
                scaleMin = 0.1f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (scaleMax <= scaleMin)
            {
                scaleMax = scaleMin + 0.1f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (minIntervalZ <= 0f)
            {
                minIntervalZ = 5f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (maxIntervalZ < minIntervalZ)
            {
                maxIntervalZ = minIntervalZ;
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
                        variants[i].poolSize = 45;
                        UnityEditor.EditorUtility.SetDirty(this);
                    }

                    if (variants[i].prefab == null)
                    {
                        Debug.LogWarning("TreeConfig: Variant " + i + " has null as prefab.", this);
                    }
                }

                if (totalWeight <= 0f)
                {
                    Debug.LogError("TreeConfig: Sum of weights must be greater than zero.", this);
                }
            }
        }
#endif
    }
}