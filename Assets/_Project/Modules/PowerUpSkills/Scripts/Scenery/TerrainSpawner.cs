using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Serialization;
using Game.Scenery;

// Terrain segment spawner – left and right side, continuous strip without gaps
namespace Game.Scenery
{
    [DefaultExecutionOrder(100)]
    public class TerrainSpawner : MonoBehaviour
    {
        // Pool can never exceed maxSize, otherwise released segment would be abandoned.
        private const int MinimalMaxPoolSize = 64;

        [SerializeField]
        [FormerlySerializedAs("konfiguracja")]
        private TerrainConfig terrainConfig;

        [SerializeField]
        [FormerlySerializedAs("spawnerKamieni")]
        private StoneSpawner stoneSpawner;

        [SerializeField]
        [FormerlySerializedAs("spawnerDrzew")]
        private TreeSpawner treeSpawner;

        private ObjectPool<TerrainSegment>[] segmentPools;
        private float[] cumulativeWeights;
        private List<TerrainSegment>[] segmentChains;
        private int[] variantIndices;
        private float[] zPositions;
        private Transform[] containers;
        private int variantCount;
        private SegmentVariant[] variants;

        private const int chainCount = 2;

        // Called by RunBootstrap (execution order -100) before this component's Awake.
        public void SetTerrainConfig(TerrainConfig config)
        {
            terrainConfig = config;
        }

        void Awake()
        {
            if (terrainConfig == null)
            {
                Debug.LogError("TerrainSpawner: Missing terrain configuration.", this);
                enabled = false;
                return;
            }

            if (stoneSpawner == null)
            {
                Debug.LogWarning("TerrainSpawner: Missing reference to StoneSpawner. Automatic search...", this);
                stoneSpawner = FindAnyObjectByType<StoneSpawner>();
                if (stoneSpawner == null)
                {
                    Debug.LogError("TerrainSpawner: StoneSpawner not found.", this);
                    enabled = false;
                    return;
                }
            }

            if (treeSpawner == null)
            {
                Debug.LogWarning("TerrainSpawner: Missing reference to TreeSpawner. Automatic search...", this);
                treeSpawner = FindAnyObjectByType<TreeSpawner>();
                if (treeSpawner == null)
                {
                    Debug.LogWarning("TerrainSpawner: TreeSpawner not found.", this);
                }
            }

            variants = terrainConfig.Variants;
            if (variants == null || variants.Length == 0)
            {
                Debug.LogError("TerrainSpawner: No variants in configuration.", this);
                enabled = false;
                return;
            }

            variantCount = variants.Length;
            segmentPools = new ObjectPool<TerrainSegment>[variantCount];
            cumulativeWeights = new float[variantCount];

            float totalWeight = 0f;
            for (int i = 0; i < variantCount; i++)
            {
                totalWeight += variants[i].weight;
                cumulativeWeights[i] = totalWeight;
            }

            if (totalWeight <= 0f)
            {
                Debug.LogError("TerrainSpawner: Sum of variant weights must be greater than zero.", this);
                enabled = false;
                return;
            }

            for (int i = 0; i < variantCount; i++)
            {
                cumulativeWeights[i] /= totalWeight;
            }

            containers = new Transform[chainCount];
            for (int i = 0; i < chainCount; i++)
            {
                containers[i] = new GameObject("TerrainContainer" + (i == 0 ? "Left" : "Right")).transform;
                containers[i].SetParent(transform, false);
            }

            segmentChains = new List<TerrainSegment>[chainCount];
            variantIndices = new int[chainCount];
            zPositions = new float[chainCount];

            for (int i = 0; i < chainCount; i++)
            {
                segmentChains[i] = new List<TerrainSegment>(64);
                variantIndices[i] = -1;
                zPositions[i] = float.MinValue;
            }

            for (int i = 0; i < variantCount; i++)
            {
                SegmentVariant variant = variants[i];
                // No actionOnDestroy: segments are never destroyed at runtime.
                segmentPools[i] = new ObjectPool<TerrainSegment>(
                    createFunc: () =>
                    {
                        GameObject go = Instantiate(variant.prefab, containers[0], false);
                        go.SetActive(false);
                        return go.GetComponent<TerrainSegment>();
                    },
                    actionOnGet: s =>
                    {
                        if (s != null)
                        {
                            s.gameObject.SetActive(true);
                        }
                    },
                    actionOnRelease: s =>
                    {
                        if (s != null)
                        {
                            s.gameObject.SetActive(false);
                        }
                    },
                    collectionCheck: false,
                    defaultCapacity: variant.poolSize,
                    maxSize: Mathf.Max(MinimalMaxPoolSize, variant.poolSize * 4)
                );
            }

            // Prewarm: first get all, then return them, so pool really creates poolSize objects.
            for (int i = 0; i < variantCount; i++)
            {
                TerrainSegment[] prewarmed = new TerrainSegment[variants[i].poolSize];
                for (int j = 0; j < prewarmed.Length; j++)
                {
                    prewarmed[j] = segmentPools[i].Get();
                }
                for (int j = 0; j < prewarmed.Length; j++)
                {
                    segmentPools[i].Release(prewarmed[j]);
                }
            }
        }

        void Start()
        {
            if (stoneSpawner == null || terrainConfig == null)
            {
                return;
            }

            float zStart = stoneSpawner.zStart;
            float zDisappear = stoneSpawner.zDespawn;
            float segmentLength = terrainConfig.SegmentLength;
            int frontBuffer = terrainConfig.FrontBuffer;

            float offset = terrainConfig.OffsetFromRoad;
            float halfRoad = stoneSpawner.HalfRoadWidth;

            // Capacity calculated from actual distance so Add/Insert in Update won't reallocate buffer.
            int requiredCapacity = Mathf.CeilToInt((zStart - zDisappear) / segmentLength) + frontBuffer + 8;

            for (int i = 0; i < chainCount; i++)
            {
                if (segmentChains[i].Capacity < requiredCapacity)
                {
                    segmentChains[i].Capacity = requiredCapacity;
                }

                float side = i == 0 ? -1f : 1f;
                float x = side * (halfRoad + offset);
                float rotationY = i == 0 ? 180f : 0f;

                float z = zStart + segmentLength * frontBuffer;

                while (z > zDisappear - segmentLength)
                {
                    int variantIndex = (i + Mathf.FloorToInt(z / segmentLength)) % variantCount;
                    if (variantIndex < 0) variantIndex = 0;
                    TerrainSegment segment = GetSegment(variantIndex, i);
                    segment.CachedTransform.position = new Vector3(x, 0f, z);
                    segment.CachedTransform.rotation = Quaternion.Euler(0f, rotationY, 0f);
                    segment.VariantIndex = variantIndex;

                    segmentChains[i].Add(segment);
                    SeedSegment(segment);

                    z -= segmentLength;
                }

                if (segmentChains[i].Count > 0)
                {
                    zPositions[i] = segmentChains[i][segmentChains[i].Count - 1].CachedTransform.position.z;
                }
            }
        }

        TerrainSegment GetSegment(int variantIndex, int chainIndex)
        {
            if (variantIndex < 0 || variantIndex >= segmentPools.Length)
            {
                variantIndex = 0;
            }

            TerrainSegment segment = segmentPools[variantIndex].Get();
            if (segment != null)
            {
                segment.VariantIndex = variantIndex;
                // Active segment lives under its side container (0 = Left, 1 = Right); idle ones keep last parent.
                segment.CachedTransform.SetParent(containers[chainIndex], false);
            }
            return segment;
        }

        void Update()
        {
            if (stoneSpawner == null || stoneSpawner.GameOver)
            {
                return;
            }

            float speed = stoneSpawner.CurrentTrackSpeed();
            float dz = speed * Time.deltaTime;
            float segmentLength = terrainConfig.SegmentLength;
            int frontBuffer = terrainConfig.FrontBuffer;

            float zStart = stoneSpawner.zStart;
            float zDisappear = stoneSpawner.zDespawn;

            // Both sides go through exactly the same code; difference is only chain index (x and rotation).
            for (int i = 0; i < chainCount; i++)
            {
                // List order: index 0 = segment furthest ahead (largest Z),
                // last index = segment closest to disappearance line (smallest Z).
                List<TerrainSegment> chain = segmentChains[i];

                for (int j = chain.Count - 1; j >= 0; j--)
                {
                    TerrainSegment s = chain[j];
                    if (s == null)
                    {
                        chain.RemoveAt(j);
                        continue;
                    }

                    Transform tr = s.CachedTransform;
                    if (tr == null)
                    {
                        chain.RemoveAt(j);
                        continue;
                    }

                    tr.Translate(0f, 0f, -dz, Space.World);
                }

                // Removing from end of list (segment that actually passed zDisappear).
                while (chain.Count > 0)
                {
                    int last = chain.Count - 1;
                    TerrainSegment segment = chain[last];
                    if (segment == null)
                    {
                        chain.RemoveAt(last);
                        continue;
                    }

                    if (segment.CachedTransform.position.z + segmentLength * 0.5f > zDisappear)
                    {
                        break;
                    }

                    chain.RemoveAt(last);
                    segmentPools[segment.VariantIndex].Release(segment);
                }

                // Position of next segment ahead; when empty list rebuild chain from disappearance line.
                float zNew = chain.Count > 0
                    ? chain[0].CachedTransform.position.z + segmentLength
                    : zDisappear;

                float zMaxFront = zStart + frontBuffer * segmentLength;

                if (zNew - segmentLength < zMaxFront)
                {
                    float side = i == 0 ? -1f : 1f;
                    float x = side * (stoneSpawner.HalfRoadWidth + terrainConfig.OffsetFromRoad);
                    float rotationY = i == 0 ? 180f : 0f;

                    while (zNew - segmentLength < zMaxFront)
                    {
                        int variantIndex = (i + Mathf.FloorToInt(zNew / segmentLength)) % variantCount;
                        if (variantIndex < 0) variantIndex = 0;

                        TerrainSegment segment = GetSegment(variantIndex, i);
                        segment.CachedTransform.position = new Vector3(x, 0f, zNew);
                        segment.CachedTransform.rotation = Quaternion.Euler(0f, rotationY, 0f);
                        segment.VariantIndex = variantIndex;

                        chain.Insert(0, segment);

                        // Plant trees once when segment appears (not every frame).
                        SeedSegment(segment);

                        zNew += segmentLength;
                    }
                }

                if (chain.Count > 0)
                {
                    zPositions[i] = chain[chain.Count - 1].CachedTransform.position.z;
                }
            }
        }

        void SeedSegment(TerrainSegment segment)
        {
            if (treeSpawner == null || segment == null)
            {
                return;
            }

            Transform[] plantingPoints = segment.PlantingPoints;
            if (plantingPoints == null || plantingPoints.Length == 0)
            {
                return;
            }

            float chance = terrainConfig.SeedingChance;
            int maxTrees = terrainConfig.MaxTreesPerSegment;
            float minimalX = stoneSpawner.HalfRoadWidth + 1.4f;

            int treeCount = 0;
            for (int j = 0; j < plantingPoints.Length; j++)
            {
                Transform tr = plantingPoints[j];
                if (tr == null)
                {
                    continue;
                }

                if (treeCount >= maxTrees)
                {
                    break;
                }

                if (Random.value >= chance)
                {
                    continue;
                }

                // No X/Z spread: point lies exactly on terrain surface, slight Y reduction buries trunk base.
                Vector3 position = tr.position - new Vector3(0f, 0.15f, 0f);

                // Skip if tree would enter road
                if (Mathf.Abs(position.x) < minimalX)
                {
                    continue;
                }

                if (treeSpawner.PlantTree(position))
                {
                    treeCount++;
                }
            }
        }

        public void ReleaseAll()
        {
            for (int i = 0; i < chainCount; i++)
            {
                List<TerrainSegment> chain = segmentChains[i];
                for (int j = chain.Count - 1; j >= 0; j--)
                {
                    if (chain[j] == null)
                    {
                        continue;
                    }
                    segmentPools[chain[j].VariantIndex].Release(chain[j]);
                }
                chain.Clear();
                zPositions[i] = float.MinValue;
            }
        }

        void OnDestroy()
        {
            for (int i = 0; i < chainCount; i++)
            {
                segmentChains[i].Clear();
                zPositions[i] = float.MinValue;
            }
        }
    }
}