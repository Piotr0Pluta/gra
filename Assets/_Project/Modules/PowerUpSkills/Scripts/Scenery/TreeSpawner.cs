using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Serialization;
using Game.Scenery;

// Tree spawner – dynamic scenery that waves in the wind
namespace Game.Scenery
{
    public class TreeSpawner : MonoBehaviour
    {
        // Pool can never exceed maxSize, otherwise released trees would be abandoned.
        private const int MinimalMaxPoolSize = 64;

        [SerializeField]
        [FormerlySerializedAs("konfiguracja")]
        private TreeConfig treeConfig;

        [SerializeField]
        [FormerlySerializedAs("spawnerKamieni")]
        private StoneSpawner stoneSpawner;

        [SerializeField]
        private bool randomClusters = false;

        private ObjectPool<Transform>[] treePools;
        private System.Random random;
        private float[] treeWeightSums;
        private List<Transform> active;
        private List<int> variantIndices;

        private float distanceToSpawn;
        private Transform container;

        void Awake()
        {
            if (treeConfig == null)
            {
                Debug.LogError("TreeSpawner: Missing tree configuration.", this);
                enabled = false;
                return;
            }

            if (stoneSpawner == null)
            {
                Debug.LogWarning("TreeSpawner: Missing reference to StoneSpawner. Automatic search...", this);
                stoneSpawner = FindAnyObjectByType<StoneSpawner>();
                if (stoneSpawner == null)
                {
                    Debug.LogError("TreeSpawner: StoneSpawner not found.", this);
                    enabled = false;
                    return;
                }
            }

            TreeVariant[] variants = treeConfig.Variants;
            if (variants == null || variants.Length == 0)
            {
                Debug.LogError("TreeSpawner: No variants in configuration.", this);
                enabled = false;
                return;
            }

            int variantCount = variants.Length;
            treePools = new ObjectPool<Transform>[variantCount];
            treeWeightSums = new float[variantCount];

            float totalWeight = 0f;
            for (int i = 0; i < variantCount; i++)
            {
                totalWeight += variants[i].weight;
                treeWeightSums[i] = totalWeight;
            }

            if (totalWeight <= 0f)
            {
                Debug.LogError("TreeSpawner: Sum of variant weights must be greater than zero.", this);
                enabled = false;
                return;
            }

            for (int i = 0; i < variantCount; i++)
            {
                treeWeightSums[i] /= totalWeight;
            }

            container = new GameObject("TreesContainer").transform;
            container.SetParent(transform, false);

            int totalPoolSize = 0;
            for (int i = 0; i < variantCount; i++)
            {
                totalPoolSize += variants[i].poolSize;
            }

            for (int i = 0; i < variantCount; i++)
            {
                int index = i;
                TreeVariant variant = variants[i];
                treePools[i] = new ObjectPool<Transform>(
                    createFunc: () =>
                    {
                        Transform tree = Instantiate(variant.prefab, container).transform;
                        tree.gameObject.SetActive(false);
                        return tree;
                    },
                    actionOnGet: t => t.gameObject.SetActive(true),
                    actionOnRelease: t => t.gameObject.SetActive(false),
                    collectionCheck: false,
                    defaultCapacity: variant.poolSize,
                    maxSize: Mathf.Max(MinimalMaxPoolSize, variant.poolSize * 4)
                );
            }

            int totalCapacity = totalPoolSize * 2;
            active = new List<Transform>(totalCapacity);
            variantIndices = new List<int>(totalCapacity);

            random = new System.Random();

            // Prewarm – not doing full prewarm to avoid allocating unnecessary objects before game start
            // Leaving it to dynamic spawn at runtime
        }

        void Start()
        {
            if (stoneSpawner == null || treeConfig == null)
            {
                return;
            }

            if (!randomClusters)
            {
                return;
            }

            // Initial foresting from z disappear to z start
            float zStart = stoneSpawner.zStart;
            float zDisappear = stoneSpawner.zDespawn;

            float intervalZ = Random.Range(treeConfig.MinIntervalZ, treeConfig.MaxIntervalZ);
            distanceToSpawn = intervalZ;

            // Initial spawn
            float z = zStart;
            while (z > zDisappear)
            {
                SpawnCluster(z);
                z -= intervalZ;
            }
        }

        void Update()
        {
            if (stoneSpawner == null || stoneSpawner.GameOver)
            {
                return;
            }

            float speed = stoneSpawner.CurrentTrackSpeed();
            float dz = speed * Time.deltaTime;

            if (randomClusters)
            {
                distanceToSpawn -= dz;
                if (distanceToSpawn <= 0f)
                {
                    float zStart = stoneSpawner.zStart;
                    SpawnCluster(zStart);
                    distanceToSpawn = Random.Range(treeConfig.MinIntervalZ, treeConfig.MaxIntervalZ);
                }
            }

            MoveTrees(dz);
        }

        void MoveTrees(float dz)
        {
            float zDisappear = stoneSpawner.zDespawn;

            for (int i = active.Count - 1; i >= 0; i--)
            {
                Transform tr = active[i];
                if (tr == null)
                {
                    RemoveActive(i);
                    continue;
                }

                tr.Translate(0f, 0f, -dz, Space.World);

                if (tr.position.z <= zDisappear)
                {
                    treePools[variantIndices[i]].Release(tr);
                    RemoveActive(i);
                }
            }
        }

        // Swap-remove from both parallel lists (no element shifting, no allocation).
        void RemoveActive(int index)
        {
            int lastIndex = active.Count - 1;
            if (index < lastIndex)
            {
                active[index] = active[lastIndex];
                variantIndices[index] = variantIndices[lastIndex];
            }

            active.RemoveAt(lastIndex);
            variantIndices.RemoveAt(lastIndex);
        }

        void SpawnCluster(float z)
        {
            if (stoneSpawner == null || treeConfig == null)
            {
                return;
            }

            float halfRoad = stoneSpawner.HalfRoadWidth;
            float margin = treeConfig.MarginFromRoad;
            float minX = TreeLogic.MinX(halfRoad, margin);

            // Random side (left/right)
            bool leftSide = Random.value < 0.5f;
            float side = leftSide ? -1f : 1f;

            // Random number of trees in cluster
            int treeCount = 1;
            if (Random.value < treeConfig.ClusterChance)
            {
                treeCount = TreeLogic.TreeCountInCluster(ref random, treeConfig.MinCluster, treeConfig.MaxCluster);
            }

            // Random center position X
            float maxX = TreeLogic.MaxX(halfRoad, margin, treeConfig.StripWidth);
            float centerX = side * Random.Range(minX, maxX);

            for (int i = 0; i < treeCount; i++)
            {
                Vector3 position;
                if (treeCount > 1)
                {
                    position = TreeLogic.DrawPointInCluster(ref random, new Vector3(centerX, 0f, z), treeConfig.ClusterRadius);
                }
                else
                {
                    position = new Vector3(centerX, 0f, z);
                }

                // Clamp X outside road margin
                position.x = TreeLogic.ClampXOutsideRoad(position.x, side, minX);

                // Variant selection
                int variantIndex = TreeLogic.PickVariant(Random.value, treeWeightSums);

                if (PoolAvailable(variantIndex))
                {
                    Transform tree = treePools[variantIndex].Get();
                    tree.position = position;

                    // Scale
                    float scale = Random.Range(treeConfig.ScaleMin, treeConfig.ScaleMax);
                    tree.localScale = Vector3.one * scale;

                    // Y-axis rotation
                    float rotationY = Random.Range(0f, 360f);
                    tree.rotation = Quaternion.Euler(0f, rotationY, 0f);

                    active.Add(tree);
                    variantIndices.Add(variantIndex);
                }
            }
        }

        bool PoolAvailable(int variantIndex)
        {
            if (variantIndex < 0 || variantIndex >= treePools.Length)
            {
                return false;
            }

            return true;
        }

        public bool PlantTree(Vector3 position)
        {
            if (stoneSpawner == null || treeConfig == null)
            {
                return false;
            }

            int variantIndex = TreeLogic.PickVariant(Random.value, treeWeightSums);

            if (PoolAvailable(variantIndex))
            {
                Transform tree = treePools[variantIndex].Get();
                if (tree == null)
                {
                    return false;
                }

                tree.position = position;

                float scale = Random.Range(treeConfig.ScaleMin, treeConfig.ScaleMax);
                tree.localScale = Vector3.one * scale;

                float rotationY = Random.Range(0f, 360f);
                tree.rotation = Quaternion.Euler(0f, rotationY, 0f);

                active.Add(tree);
                variantIndices.Add(variantIndex);

                return true;
            }

            return false;
        }

        public void ReleaseAll()
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Transform tr = active[i];
                if (tr == null)
                {
                    continue;
                }

                treePools[variantIndices[i]].Release(tr);
            }
            active.Clear();
            variantIndices.Clear();
        }
    }
}