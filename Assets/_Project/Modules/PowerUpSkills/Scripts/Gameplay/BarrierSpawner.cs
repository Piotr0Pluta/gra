using UnityEngine;
using UnityEngine.Pool;


namespace Game.Obstacles
{
    /// <summary>
    /// Spawns barriers in one of 3 lanes, moves them toward player.
    /// ObjectPool<Barrier> with prewarm like StoneSpawner.
    /// </summary>
    public class BarrierSpawner : MonoBehaviour
    {
        [SerializeField]
        private BarrierConfig config;

        [SerializeField]
        private StoneSpawner stoneSpawner;

        private ObjectPool<Barrier>[] pools;
        private PlayerMovement player;
        private float timeToNextBarrier;
        private Transform container;
        private float zStart;
        private float zDespawn;

        public float MinGapToStoneZ => config != null ? config.minGapToStoneZ : 0f;

        private Barrier CreateBarrier(int laneIndex)
        {
            Barrier barrier = Instantiate(config.prefab, container);
            barrier.Initialize(b => ReturnBarrier(b, laneIndex));
            return barrier;
        }

        void OnDestroy()
        {
            // Registry is static - cannot hold references to barriers destroyed with the spawner
            BarrierRegistry.Clear();
        }

        void Awake()
        {
            if (config == null)
            {
                Debug.LogError("BarrierSpawner: Missing config.", this);
                enabled = false;
                return;
            }

            if (config.prefab == null)
            {
                Debug.LogError("BarrierSpawner: Missing prefab.", this);
                enabled = false;
                return;
            }

            int laneCount = 3;
            pools = new ObjectPool<Barrier>[laneCount];

            GameObject containerGO = new GameObject("BarriersPool");
            containerGO.transform.SetParent(transform, false);
            container = containerGO.transform;

            for (int i = 0; i < laneCount; i++)
            {
                int index = i;
                pools[i] = new ObjectPool<Barrier>(
                    createFunc: () => CreateBarrier(index),
                    actionOnGet: b =>
                    {
                        if (b != null)
                        {
                            b.gameObject.SetActive(true);
                        }
                    },
                    actionOnRelease: b =>
                    {
                        if (b != null)
                        {
                            b.gameObject.SetActive(false);
                        }
                    },
                    actionOnDestroy: b =>
                    {
                        if (b != null)
                        {
                            Destroy(b.gameObject);
                        }
                    },
                    collectionCheck: false,
                    defaultCapacity: config.poolSize,
                    maxSize: config.poolSize * 2
                );

                // Prewarm
                Barrier[] prewarmed = new Barrier[config.poolSize];
                for (int j = 0; j < prewarmed.Length; j++)
                {
                    prewarmed[j] = pools[i].Get();
                }
                for (int j = 0; j < prewarmed.Length; j++)
                {
                    pools[i].Release(prewarmed[j]);
                }
            }

            zStart = 60f;
            zDespawn = -4f;
        }

        void Start()
        {
            player = FindAnyObjectByType<PlayerMovement>();
            if (stoneSpawner == null)
            {
                stoneSpawner = FindAnyObjectByType<StoneSpawner>();
            }
            Reset();
        }

        // Called at game start and "Restart"
        public void Reset()
        {
            DrawTimeGap();
        }

        void Update()
        {
            // After game over barriers stand in place
            if (player != null && player.GameOver)
            {
                return;
            }

            timeToNextBarrier -= Time.deltaTime;
            if (timeToNextBarrier <= 0f)
            {
                SpawnBarrier();
                DrawTimeGap();
            }

            MoveBarriers();
        }

        private void DrawTimeGap()
        {
            timeToNextBarrier = Random.Range(config.minInterval, config.maxInterval);
        }

        private void SpawnBarrier()
        {
            // Pick random lane (0, 1, 2)
            int laneIndex = (int)Random.Range(0f, 3f);
            if (laneIndex > 2) laneIndex = 2;

            // Check gap to last stone if StoneSpawner available
            if (stoneSpawner != null)
            {
                // Registry order is not preserved (swap-remove), so check every stone
                for (int i = StoneRegistry.Active.Count - 1; i >= 0; i--)
                {
                    Stone stone = StoneRegistry.Active[i];

                    if (stone != null && stone.Transform.position.z > zStart - config.minGapToStoneZ)
                    {
                        return; // Skip spawn
                    }
                }
            }

            Barrier barrier = pools[laneIndex].Get();
            if (barrier == null)
            {
                barrier = CreateBarrier(laneIndex);
            }

            // X from lane center, Y from stone surface, Z from start
            float halfRoadWidth = stoneSpawner != null ? stoneSpawner.HalfRoadWidth : 3f;
            float laneX = BarrierLogic.LaneCenterX(laneIndex, halfRoadWidth);
            float spawnY = stoneSpawner != null ? stoneSpawner.HalfRoadWidth : 0.1f;
            // Fix: use 0.1f as surfaceHeight default, not halfRoadWidth
            spawnY = 0.1f;

            barrier.Transform.position = new Vector3(laneX, spawnY, zStart);

            BarrierRegistry.Add(barrier);
        }

        private void MoveBarriers()
        {
            float speed = stoneSpawner != null ? stoneSpawner.CurrentTrackSpeed() : 10f;

            for (int i = BarrierRegistry.Active.Count - 1; i >= 0; i--)
            {
                Barrier barrier = BarrierRegistry.Active[i];
                if (barrier == null)
                {
                    BarrierRegistry.Remove(barrier);
                    continue;
                }

                Vector3 pos = barrier.Transform.position;
                pos.z -= speed * Time.deltaTime;
                barrier.Transform.position = pos;

                if (pos.z < zDespawn)
                {
                    barrier.Release();
                }
            }
        }

        /// <summary>
        /// Returns barrier to pool.
        /// </summary>
        private void ReturnBarrier(Barrier barrier, int laneIndex)
        {
            // Registry removal also guards against returning the same barrier twice
            if (BarrierRegistry.Remove(barrier))
            {
                pools[laneIndex].Release(barrier);
            }
        }

        /// <summary>
        /// Checks if Z range is free from barriers (for stone spawner).
        /// </summary>
        public bool IsZRangeFree(float zStart, float gap)
        {
            for (int i = BarrierRegistry.Active.Count - 1; i >= 0; i--)
            {
                Barrier barrier = BarrierRegistry.Active[i];
                if (barrier != null && barrier.Transform != null)
                {
                    float barrierZ = barrier.Transform.position.z;
                    if (barrierZ >= zStart - gap && barrierZ <= zStart + gap)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Releases all active barriers.
        /// </summary>
        public void ReleaseAll()
        {
            for (int i = BarrierRegistry.Active.Count - 1; i >= 0; i--)
            {
                Barrier barrier = BarrierRegistry.Active[i];
                if (barrier != null)
                {
                    barrier.Release();
                }
            }
            BarrierRegistry.Clear();
        }
    }
}