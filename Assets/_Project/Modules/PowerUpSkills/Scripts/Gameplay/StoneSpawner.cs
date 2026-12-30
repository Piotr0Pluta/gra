using UnityEngine.Serialization;
using UnityEngine;
using UnityEngine.Pool;
using Game.Obstacles;

// Player stands still while stones appear randomly on the road
// and move toward the player (in negative Z axis direction).
public class StoneSpawner : MonoBehaviour
{
    [FormerlySerializedAs("tagKamienia")] public string stoneTag = "Stone";
    [FormerlySerializedAs("predkoscKamieni")] public float stoneSpeed = 10f;
    [FormerlySerializedAs("gęstośćPrzeszkód")] public float obstacleDensity = 1f;

    [FormerlySerializedAs("zRozpoczecia")] public float zStart = 60f;
    [FormerlySerializedAs("zZnikniecia")] public float zDespawn = -4f;

    [SerializeField]
    [FormerlySerializedAs("konfiguracja")]
    private StoneConfig config;

    [SerializeField]
    private BarrierSpawner barrierSpawner;

    private ObjectPool<Stone>[] pools;
    private float[] cumulativeWeights;
    private PlayerMovement player;
    private float timeToNextStone;
    private Transform container;

    private Stone CreateStone(int index)
    {
        StoneVariant variant = config.variants[index];
        Stone stone = Instantiate(variant.prefab, container);
        stone.Initialize(index, variant.points, ReturnStone);
        return stone;
    }

    void OnDestroy()
    {
        // Registry is static - cannot hold references to stones destroyed with the spawner
        StoneRegistry.Clear();
    }

    void Awake()
    {
        if (config == null)
        {
            Debug.LogError("StoneSpawner: Missing stone configuration.", this);
            enabled = false;
            return;
        }

        if (config.variants == null || config.variants.Length < 1)
        {
            Debug.LogError("StoneSpawner: No variants in configuration.", this);
            enabled = false;
            return;
        }

        int variantCount = config.variants.Length;
        pools = new ObjectPool<Stone>[variantCount];
        cumulativeWeights = new float[variantCount];

        float sum = 0f;
        for (int i = 0; i < variantCount; i++)
        {
            sum += config.variants[i].weight;
            cumulativeWeights[i] = sum;
        }

        if (sum <= 0f)
        {
            Debug.LogError("StoneSpawner: Sum of variant weights must be greater than zero.", this);
            enabled = false;
            return;
        }

        // Cumulative weights normalized to [0, 1], consistent with StoneLogic.PickVariant
        for (int i = 0; i < variantCount; i++)
        {
            cumulativeWeights[i] /= sum;
        }

        GameObject containerGO = new GameObject("StonesPool");
        containerGO.transform.SetParent(transform, false);
        container = containerGO.transform;

        for (int i = 0; i < variantCount; i++)
        {
            int index = i;
            StoneVariant variant = config.variants[i];
            pools[i] = new ObjectPool<Stone>(
                createFunc: () => CreateStone(index),
                // Destroyed stone in pool cannot throw MissingReferenceException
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
                actionOnDestroy: s =>
                {
                    if (s != null)
                    {
                        Destroy(s.gameObject);
                    }
                },
                collectionCheck: false,
                defaultCapacity: variant.poolSize,
                maxSize: variant.poolSize * 2
            );

            // Prewarm: first get all, then return them, so pool really creates poolSize objects
            Stone[] prewarmed = new Stone[variant.poolSize];
            for (int j = 0; j < prewarmed.Length; j++)
            {
                prewarmed[j] = pools[i].Get();
            }
            for (int j = 0; j < prewarmed.Length; j++)
            {
                pools[i].Release(prewarmed[j]);
            }
        }
    }
    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        Reset();
    }

    // Called at game start and "Restart"
    public void Reset()
    {
        DrawTimeGap();
    }

    void Update()
    {
        // After game over stones stand in place
        if (player != null && player.GameOver)
        {
            return;
        }

        timeToNextStone -= Time.deltaTime;
        if (timeToNextStone <= 0f)
        {
            SpawnStone();
            DrawTimeGap();
        }

        MoveStones();
    }

    private void DrawTimeGap()
    {
        timeToNextStone = Random.Range(0.8f / obstacleDensity, 2f / obstacleDensity);
    }

    private void SpawnStone()
    {
        // Check gap to barriers
        if (barrierSpawner != null)
        {
            if (!barrierSpawner.IsZRangeFree(zStart, barrierSpawner.MinGapToStoneZ))
            {
                // Skip spawn, try next frame
                return;
            }
        }

        int variantIndex = StoneLogic.PickVariant(Random.value, cumulativeWeights);
        Stone stone = pools[variantIndex].Get();
        if (stone == null)
        {
            // Object from pool was destroyed - create new instance
            stone = CreateStone(variantIndex);
        }

        float limitX = StoneLogic.XLimit(config.halfRoadWidth, stone.ColliderSize.x);
        float randomX = Random.Range(-limitX, limitX);
        float spawnY = StoneLogic.SpawnHeight(config.surfaceHeight);

        stone.Transform.position = new Vector3(randomX, spawnY, zStart);

        // Rotation only for child Model for variety
        Transform model = stone.Model;
        if (model != null)
        {
            float rotation = Random.value < 0.5f ? 0f : 180f;
            model.localRotation = Quaternion.Euler(0f, rotation, 0f);
        }

        StoneRegistry.Add(stone);
    }

    private void MoveStones()
    {
        bool slowdown = player != null && player.Bonuses != null && player.Bonuses.SlowdownActive;
        float speed = BonusLogic.TrackSpeed(stoneSpeed, slowdown);

        for (int i = StoneRegistry.Active.Count - 1; i >= 0; i--)
        {
            Stone stone = StoneRegistry.Active[i];
            if (stone == null)
            {
                StoneRegistry.Remove(stone);
                continue;
            }
            Transform t = stone.Transform;

            t.position += Vector3.back * speed * Time.deltaTime;

            if (t.position.z <= zDespawn)
            {
                if (player != null)
                {
                    player.AddPoint(stone, config);
                }
                ReturnStone(stone);
            }
        }
    }

    private void ReturnStone(Stone stone)
    {
        // Protection against double returning the same stone
        if (!StoneRegistry.Remove(stone))
        {
            return;
        }

        if (stone == null)
        {
            return;
        }
        int index = stone.VariantIndex;
        if (index >= 0 && index < pools.Length)
        {
            pools[index].Release(stone);
        }
    }

    public void ReleaseAll()
    {
        for (int i = StoneRegistry.Active.Count - 1; i >= 0; i--)
        {
            ReturnStone(StoneRegistry.Active[i]);
        }
    }

    // --- New methods for TreeSpawner ---

    public float CurrentTrackSpeed()
    {
        if (player == null)
        {
            return stoneSpeed;
        }

        bool slowdown = player.Bonuses != null && player.Bonuses.SlowdownActive;
        return BonusLogic.TrackSpeed(stoneSpeed, slowdown);
    }

    public float HalfRoadWidth => config.halfRoadWidth;

    public bool GameOver => player != null && player.GameOver;
}