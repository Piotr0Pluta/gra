using UnityEngine.Serialization;
using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;
using Game.Data;

// Randomly spawns bonus objects (pistol, life protection, slowdown) on the road
// and moves them toward the player, just like stones, with track slowdown accounted for.
public class BonusSpawner : MonoBehaviour
{
    [FormerlySerializedAs("tagBonusu")] [SerializeField] private string bonusTag = "Bonus";
    [FormerlySerializedAs("minimalnyOdstepCzasowy")] [SerializeField] private float minTimeGap = 4f;
    [FormerlySerializedAs("maksymalnyOdstepCzasowy")] [SerializeField] private float maxTimeGap = 8f;
    [FormerlySerializedAs("limitDrogi")] [SerializeField] private float roadLimit = 2.5f;
    [FormerlySerializedAs("zRozpoczecia")] [SerializeField] private float zStart = 60f;
    [FormerlySerializedAs("zZnikniecia")] [SerializeField] private float zDespawn = -4f;

    [FormerlySerializedAs("konfiguracja")] [SerializeField] private BonusConfig config;
    [FormerlySerializedAs("spawnerKamieni")] [SerializeField] private StoneSpawner stoneSpawner;

    private ObjectPool<RoadBonus>[] pools;
    private PlayerMovement player;
    private readonly List<RoadBonus> active = new List<RoadBonus>(16);
    private float timeToNextBonus;
    private GameObject bonusContainer;

    void Awake()
    {
        if (config == null)
        {
            Debug.LogError("BonusSpawner: Missing bonus configuration.", this);
            enabled = false;
            return;
        }

        bonusContainer = new GameObject("BonusPool");
        bonusContainer.transform.SetParent(transform, false);

        int warmup = config.PoolWarmup;
        int max = config.MaxPoolSize;

        pools = new ObjectPool<RoadBonus>[3];
        for (int i = 0; i < 3; i++)
        {
            BonusType type = (BonusType)i;
            BonusConfig.BonusDescription description = config.Describe(type);

            pools[i] = new ObjectPool<RoadBonus>(
                () =>
                {
                    RoadBonus bonus = Instantiate(description.prefab, bonusContainer.transform);
                    bonus.gameObject.SetActive(true);
                    return bonus;
                },
                (bonus) => bonus.gameObject.SetActive(true),
                (bonus) => bonus.gameObject.SetActive(false),
                collectionCheck: false,
                defaultCapacity: warmup,
                maxSize: max
            );
        }

        WarmUpPool();
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerCharacter>() as PlayerCharacter != null ? FindAnyObjectByType<PlayerMovement>() : null;

        if (stoneSpawner == null)
        {
            stoneSpawner = FindAnyObjectByType<StoneSpawner>();
        }

        if (stoneSpawner == null)
        {
            Debug.LogError("BonusSpawner: Missing reference to StoneSpawner - bonus speed must be same as stone and terrain speed.", this);
            enabled = false;
            return;
        }

        Reset();
    }

    public void Reset()
    {
        timeToNextBonus = Random.Range(minTimeGap, maxTimeGap);
    }

    void Update()
    {
        if (player != null && player.GameOver)
        {
            return;
        }

        timeToNextBonus -= Time.deltaTime;
        if (timeToNextBonus <= 0f)
        {
            SpawnBonus();
            Reset();
        }

        MoveBonuses();
    }

    private void WarmUpPool()
    {
        for (int i = 0; i < 3; i++)
        {
            int count = config.PoolWarmup;
            for (int j = 0; j < count; j++)
            {
                RoadBonus bonus = pools[i].Get();
                pools[i].Release(bonus);
            }
        }
    }

    private void SpawnBonus()
    {
        BonusType drawn = (BonusType)Random.Range(0, 3);
        RoadBonus bonus = pools[(int)drawn].Get();
        bonus.Type = drawn;

        float randomX = Random.Range(-roadLimit, roadLimit);
        bonus.CachedTransform.position = new Vector3(randomX, config.HeightAboveRoad, zStart);
        bonus.CachedTransform.rotation = Quaternion.identity;

        active.Add(bonus);
    }

    private void MoveBonuses()
    {
        // Same current speed as stones and terrain (accounts for slowdown).
        float speed = stoneSpawner.CurrentTrackSpeed();
        float rotation = config.RotationSpeed * Time.deltaTime;

        for (int i = active.Count - 1; i >= 0; i--)
        {
            RoadBonus bonus = active[i];
            Transform t = bonus.CachedTransform;

            t.position += Vector3.back * speed * Time.deltaTime;
            t.Rotate(0f, rotation, 0f, Space.World);

            if (t.position.z <= zDespawn)
            {
                pools[(int)bonus.Type].Release(bonus);
                active.RemoveAt(i);
                continue;
            }

            if (CollidingWithPlayer(t.position))
            {
                if (player != null && player.Bonuses != null)
                {
                    player.Bonuses.PickUpBonus(bonus.Type);
                }
                pools[(int)bonus.Type].Release(bonus);
                active.RemoveAt(i);
            }
        }
    }

    private bool CollidingWithPlayer(Vector3 bonusPosition)
    {
        if (player == null)
        {
            return false;
        }

        return GameLogic.IsStoneCollidingWithPlayer(
            bonusPosition,
            config.ColliderOutline,
            player.transform.position.x,
            player.transform.position.z,
            0.5f,
            0.5f);
    }

    public void ReturnAll()
    {
        for (int i = 0; i < active.Count; i++)
        {
            pools[(int)active[i].Type].Release(active[i]);
        }
        active.Clear();
    }
}