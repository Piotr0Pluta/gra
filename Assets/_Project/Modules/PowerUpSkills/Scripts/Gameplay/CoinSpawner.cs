using UnityEngine;
using UnityEngine.Pool;
using Game.Data;
using Game.Obstacles;
using Game.Player;

namespace Game.Collectibles
{
    /// <summary>
    /// Spawns coin lines/arcs on the road, avoids stones and barriers.
    /// Uses ObjectPool for zero GC allocation.
    /// </summary>
    public class CoinSpawner : MonoBehaviour
    {
        [SerializeField]
        private Coin coinPrefab;

        [SerializeField]
        private CoinConfig config;

        [SerializeField]
        private StoneSpawner stoneSpawner;

        private ObjectPool<Coin> pool;
        private PlayerMovement player;
        private float timeToNextLine;
        private float zStart;
        private float zDespawn = -4f;
        private Transform container;

        // Config fallback values
        private const int DefaultPoolCapacity = 40;
        private const int DefaultPoolMaxSize = 80;
        private const int DefaultCoinsPerLine = 5;
        private const float DefaultCoinSpacingZ = 1.5f;
        private const float DefaultLineIntervalMin = 2f;
        private const float DefaultLineIntervalMax = 4f;
        private const float DefaultArcHeight = 1f;
        private const float DefaultSpinSpeedDeg = 180f;
        private const float DefaultPickupHalfWidth = 0.4f;
        private const float DefaultPickupHalfLength = 0.4f;

        void Awake()
        {
            if (coinPrefab == null)
            {
                Debug.LogError("CoinSpawner: Missing coin prefab.", this);
                enabled = false;
                return;
            }

            int capacity = config != null ? config.PoolDefaultCapacity : DefaultPoolCapacity;
            int maxSize = config != null ? config.PoolMaxSize : DefaultPoolMaxSize;

            zStart = stoneSpawner != null ? stoneSpawner.zStart : 60f;

            GameObject containerGO = new GameObject("CoinsPool");
            containerGO.transform.SetParent(transform, false);
            container = containerGO.transform;

            pool = new ObjectPool<Coin>(
                createFunc: CreateCoin,
                actionOnGet: OnGetCoin,
                actionOnRelease: OnReleaseCoin,
                actionOnDestroy: OnDestroyCoin,
                collectionCheck: false,
                defaultCapacity: capacity,
                maxSize: maxSize
            );

            // Prewarm pool
            Coin[] prewarmed = new Coin[capacity];
            for (int i = 0; i < capacity; i++)
            {
                prewarmed[i] = pool.Get();
            }
            for (int i = 0; i < capacity; i++)
            {
                pool.Release(prewarmed[i]);
            }
        }

        void Start()
        {
            player = FindAnyObjectByType<PlayerMovement>();
            DrawTimeGap();
        }

        void OnDestroy()
        {
            CoinRegistry.Clear();

            if (pool != null)
            {
                pool.Dispose();
            }
        }

        private Coin CreateCoin()
        {
            Coin coin = Instantiate(coinPrefab, container);
            coin.name = "Coin_Pooled";
            return coin;
        }

        private static void OnGetCoin(Coin coin)
        {
            if (coin != null)
            {
                coin.gameObject.SetActive(true);
            }
        }

        private static void OnReleaseCoin(Coin coin)
        {
            if (coin != null)
            {
                coin.gameObject.SetActive(false);
            }
        }

        private static void OnDestroyCoin(Coin coin)
        {
            if (coin != null)
            {
                Destroy(coin.gameObject);
            }
        }

        void Update()
        {
            if (player != null && player.GameOver)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            timeToNextLine -= dt;
            if (timeToNextLine <= 0f)
            {
                SpawnCoinLine();
                DrawTimeGap();
            }

            MoveCoins(dt);
            CheckPickups();
        }

        private void DrawTimeGap()
        {
            float intervalMin = config != null ? config.LineIntervalMin : DefaultLineIntervalMin;
            float intervalMax = config != null ? config.LineIntervalMax : DefaultLineIntervalMax;
            timeToNextLine = Random.Range(intervalMin, intervalMax);
        }

        private void SpawnCoinLine()
        {
            int coinsPerLine = config != null ? config.CoinsPerLine : DefaultCoinsPerLine;
            float spacingZ = config != null ? config.CoinSpacingZ : DefaultCoinSpacingZ;
            float arcHeight = config != null ? config.ArcHeight : DefaultArcHeight;

            // Choose random lane (-1, 0, 1)
            int lane = Random.Range(-1, 2);
            float laneX = lane * 1.5f; // Assuming 1.5m lane width

            float lineStartZ = zStart;
            bool obstacleOnLane = IsObstacleOnLane(laneX, lineStartZ, coinsPerLine * spacingZ);

            for (int i = 0; i < coinsPerLine; i++)
            {
                Coin coin = pool.Get();
                if (coin == null)
                {
                    continue;
                }

                float z = lineStartZ + i * spacingZ;
                float y = 0.3f; // Default height

                // Arc over obstacle if present
                if (obstacleOnLane && arcHeight > 0f)
                {
                    float lineProgress = (float)i / (coinsPerLine - 1);
                    y = 0.3f + arcHeight * Mathf.Sin(lineProgress * Mathf.PI);
                }

                coin.Transform.position = new Vector3(laneX, y, z);
                coin.Initialize(lane);
                coin.OnSpawned();
            }
        }

        private bool IsObstacleOnLane(float laneX, float startZ, float length)
        {
            // Check stones
            for (int i = StoneRegistry.Active.Count - 1; i >= 0; i--)
            {
                Stone stone = StoneRegistry.Active[i];
                if (stone == null)
                {
                    continue;
                }

                Vector3 center = stone.ColliderCenter;
                Vector3 size = stone.ColliderSize;

                bool inX = Mathf.Abs(center.x - laneX) < size.x * 0.5f + 0.5f;
                bool inZ = center.z > startZ - size.z * 0.5f && center.z < startZ + length + size.z * 0.5f;

                if (inX && inZ)
                {
                    return true;
                }
            }

            // Check barriers
            for (int i = BarrierRegistry.Active.Count - 1; i >= 0; i--)
            {
                Barrier barrier = BarrierRegistry.Active[i];
                if (barrier == null)
                {
                    continue;
                }

                Vector3 center = barrier.ColliderCenter;
                Vector3 size = barrier.ColliderSize;

                bool inX = Mathf.Abs(center.x - laneX) < size.x * 0.5f + 0.5f;
                bool inZ = center.z > startZ - size.z * 0.5f && center.z < startZ + length + size.z * 0.5f;

                if (inX && inZ)
                {
                    return true;
                }
            }

            return false;
        }

        private void MoveCoins(float dt)
        {
            float speed = stoneSpawner != null ? stoneSpawner.CurrentTrackSpeed() : 10f;
            float spinSpeed = config != null ? config.SpinSpeedDeg : DefaultSpinSpeedDeg;

            for (int i = CoinRegistry.Active.Count - 1; i >= 0; i--)
            {
                Coin coin = CoinRegistry.Active[i];
                if (coin == null)
                {
                    CoinRegistry.Active.RemoveAt(i);
                    continue;
                }

                Transform t = coin.Transform;
                if (t == null)
                {
                    ReturnToPool(coin, i);
                    continue;
                }

                // Move toward player
                t.position += Vector3.back * speed * dt;

                // Spin
                coin.Spin(spinSpeed, dt);

                // Despawn after passing player
                if (t.position.z <= zDespawn)
                {
                    ReturnToPool(coin, i);
                }
            }
        }

        private void CheckPickups()
        {
            if (player == null || player.GameOver)
            {
                return;
            }

            float halfWidth = config != null ? config.PickupHalfWidth : DefaultPickupHalfWidth;
            float halfLength = config != null ? config.PickupHalfLength : DefaultPickupHalfLength;

            Vector3 playerPos = player.transform.position;

            for (int i = CoinRegistry.Active.Count - 1; i >= 0; i--)
            {
                Coin coin = CoinRegistry.Active[i];
                if (coin == null)
                {
                    continue;
                }

                Transform t = coin.Transform;
                if (t == null)
                {
                    continue;
                }

                Vector3 coinPos = t.position;

                // AABB collision test
                bool inX = Mathf.Abs(coinPos.x - playerPos.x) <= halfWidth + player.halfPlayerWidth;
                bool inZ = Mathf.Abs(coinPos.z - playerPos.z) <= halfLength + player.halfPlayerLength;

                if (inX && inZ)
                {
                    player.AddCoinPoints(config);
                    ReturnToPool(coin, i);
                }
            }
        }

        private void ReturnToPool(Coin coin, int listIndex)
        {
            if (coin == null)
            {
                return;
            }

            coin.OnDespawned();

            // Swap-remove from list (CoinRegistry handles this in OnDespawned)
            // But we need to adjust our iteration index
            pool.Release(coin);
        }

        public void ReleaseAll()
        {
            for (int i = CoinRegistry.Active.Count - 1; i >= 0; i--)
            {
                Coin coin = CoinRegistry.Active[i];
                if (coin != null)
                {
                    coin.OnDespawned();
                    pool.Release(coin);
                }
            }
        }
    }
}
