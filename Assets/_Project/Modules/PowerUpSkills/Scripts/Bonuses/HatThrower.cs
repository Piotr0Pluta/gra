using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Game.Data;
using Game.Obstacles;
using Game.Player;
using Game.Appearance;

namespace Game.Bonuses
{
    /// <summary>
    /// Hat throwing system replacing Shooting. Uses ObjectPool for HatProjectile.
    /// A throw starts on a short tap (see SkateGestureInput.ConsumeTap). A hat aims at the nearest
    /// stone ahead of the player and homes toward it; without a target it flies a flat arc.
    /// Zero GC Alloc: no allocations in Update after initialization.
    /// </summary>
    public class HatThrower : MonoBehaviour
    {
        [SerializeField]
        private HatThrowConfig config;

        [SerializeField]
        private HatProjectile prefab;

        [SerializeField]
        private BackpackView backpack;

        [SerializeField]
        private SkaterAnimation skaterAnimation;

        [SerializeField]
        private SkaterLoadoutView loadoutView;

        private PlayerMovement player;
        private SkateGestureInput gestureInput;
        private GameMenu gameMenu;
        private StoneSpawner stoneSpawner;
        private ObjectPool<HatProjectile> pool;
        private readonly List<HatProjectile> activeProjectiles = new List<HatProjectile>(16);
        private int poolMaxSize;
        private float lastThrowTime;
        private float releaseDelayTimer;
        private bool waitingForRelease;
        private Transform transformCache;
        private MeshRenderer hatRendererCache;

        // Config fallback values
        private const float DefaultSpeed = 30f;
        private const float DefaultHitRadius = 0.30f;
        private const float DefaultFlatArcApex = 0.25f;
        private const float DefaultSpinSpeedDeg = 720f;
        private const float DefaultDespawnZ = 70f;
        private const float DefaultThrowCooldown = 0.25f;
        private const float DefaultReleaseDelay = 0.30f;
        private const float DefaultAimMinRange = 2f;
        private const float DefaultAimMaxRange = 28f;
        private const float DefaultAimLateralTolerance = 0.6f;
        private const float DefaultHomingAccel = 25f;
        private const float DefaultGroundDespawnY = -0.2f;
        private const int DefaultPoolCapacity = 8;
        private const int DefaultPoolMaxSize = 16;

        // Tuning values that are not in the config
        private const float HomingGain = 6f;   // 1/s: acceleration per metre of error, capped by HomingAccel
        private const float MaxLifetime = 2f;  // s: a hat still in the air after this time is returned
        private const float LaunchForwardOffset = 0.8f;
        private const float LaunchUpOffset = 0.3f;

        // Gravity constant for arc trajectory (m/s^2)
        private const float Gravity = 9.81f;

        void Awake()
        {
            transformCache = transform;
        }

        /// <summary>
        /// Called after AddComponent to configure references.
        /// </summary>
        public void Initialize(HatProjectile projectilePrefab, BackpackView backpackView, SkaterAnimation animation, HatThrowConfig throwConfig)
        {
            prefab = projectilePrefab;
            backpack = backpackView;
            skaterAnimation = animation;
            config = throwConfig;
        }

        void Start()
        {
            player = GetComponent<PlayerMovement>();
            gestureInput = GetComponent<SkateGestureInput>();
            if (gestureInput == null)
            {
                Debug.LogError("HatThrower: Missing SkateGestureInput on the player. Throws are disabled.", this);
            }
            gameMenu = FindAnyObjectByType<GameMenu>();
            stoneSpawner = FindAnyObjectByType<StoneSpawner>();

            // Cache hat renderer from SkaterLoadoutView for hiding during throw
            loadoutView = GetComponentInChildren<SkaterLoadoutView>(true);
            if (loadoutView != null)
            {
                hatRendererCache = loadoutView.GetComponentInChildren<MeshRenderer>(true);
            }

            int capacity = config != null ? config.PoolDefaultCapacity : DefaultPoolCapacity;
            poolMaxSize = config != null ? config.PoolMaxSize : DefaultPoolMaxSize;

            pool = new ObjectPool<HatProjectile>(
                createFunc: CreateProjectile,
                actionOnGet: OnGetProjectile,
                actionOnRelease: OnReleaseProjectile,
                actionOnDestroy: OnDestroyProjectile,
                collectionCheck: false,
                defaultCapacity: capacity,
                maxSize: poolMaxSize
            );

            // Prewarm to poolMaxSize. Flights are capped at poolMaxSize, so Update never instantiates a hat.
            HatProjectile[] prewarmed = new HatProjectile[poolMaxSize];
            for (int i = 0; i < poolMaxSize; i++)
            {
                prewarmed[i] = pool.Get();
            }
            for (int i = 0; i < poolMaxSize; i++)
            {
                pool.Release(prewarmed[i]);
            }
        }

        void OnDestroy()
        {
            if (pool != null)
            {
                pool.Dispose();
            }
        }

        private HatProjectile CreateProjectile()
        {
            if (prefab == null)
            {
                Debug.LogError("HatThrower: Missing prefab.", this);
                return null;
            }

            HatProjectile projectile = Instantiate(prefab);
            projectile.name = "HatProjectile_Pooled";
            return projectile;
        }

        private static void OnGetProjectile(HatProjectile projectile)
        {
            if (projectile != null)
            {
                projectile.gameObject.SetActive(true);
            }
        }

        private static void OnReleaseProjectile(HatProjectile projectile)
        {
            if (projectile != null)
            {
                projectile.gameObject.SetActive(false);
            }
        }

        private static void OnDestroyProjectile(HatProjectile projectile)
        {
            if (projectile != null)
            {
                Destroy(projectile.gameObject);
            }
        }

        void Update()
        {
            // Consume the tap every frame, so a tap during game over or a pause does not fire later.
            bool tapped = gestureInput != null && gestureInput.ConsumeTap();

            if (player == null || player.GameOver || Time.timeScale <= 0f)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            // Update backpack hat count
            if (backpack != null && player.Bonuses != null)
            {
                backpack.SetHatCount(player.Bonuses.Ammo);
            }

            // Handle release delay
            if (waitingForRelease)
            {
                float releaseDelay = config != null ? config.ReleaseDelay : DefaultReleaseDelay;
                releaseDelayTimer += dt;

                // Check animation release frame using ConsumeThrowRelease
                if (skaterAnimation != null && skaterAnimation.ConsumeThrowRelease())
                {
                    LaunchProjectile();
                    waitingForRelease = false;
                }
                else if (releaseDelayTimer >= releaseDelay)
                {
                    // Fallback if animation didn't trigger
                    LaunchProjectile();
                    waitingForRelease = false;
                }
            }

            // A tap that started on the menu UI does not throw
            if (tapped && IsTapOnPlayfield())
            {
                TryStartThrow();
            }

            // Move projectiles
            MoveProjectiles(dt);
        }

        private bool IsTapOnPlayfield()
        {
            return gameMenu == null || !gameMenu.IsScreenPointOnMenuUI(gestureInput.TapPosition);
        }

        private void TryStartThrow()
        {
            float cooldown = config != null ? config.ThrowCooldown : DefaultThrowCooldown;

            if (Time.time - lastThrowTime < cooldown)
            {
                return;
            }

            if (player.Bonuses == null || !player.Bonuses.TryDispenseRound())
            {
                return;
            }

            lastThrowTime = Time.time;
            releaseDelayTimer = 0f;
            waitingForRelease = true;

            // Trigger throw animation
            if (skaterAnimation != null)
            {
                skaterAnimation.PlayThrow();
            }
        }

        private void LaunchProjectile()
        {
            if (pool == null || activeProjectiles.Count >= poolMaxSize)
            {
                return;
            }

            Vector3 origin = GetLaunchOrigin();
            float speed = config != null ? config.Speed : DefaultSpeed;

            Stone target = FindAimTarget(origin);
            Vector3 velocity;
            if (target != null)
            {
                velocity = AimVelocity(origin, target.ColliderCenter, speed);
            }
            else
            {
                // Flat arc: vertical speed that reaches FlatArcApex above the launch point
                float apex = config != null ? config.FlatArcApex : DefaultFlatArcApex;
                // Calculate vertical velocity for point 15m ahead at Y = 0.4m + road height
                float roadY = player != null && player.Motor != null ? player.Motor.FeetY : transformCache.position.y - 1f;
                float targetY = roadY + 0.4f;
                float targetZ = origin.z + 15f;
                float T = Mathf.Max(0.05f, (targetZ - origin.z) / speed);
                float verticalSpeed = (targetY - origin.y + 0.5f * Gravity * T * T) / T;
                velocity = new Vector3(0f, verticalSpeed, speed);
            }

            HatProjectile projectile = pool.Get();
            if (projectile == null)
            {
                return;
            }

            projectile.Launch(origin, velocity);
            projectile.SetTarget(target);
            activeProjectiles.Add(projectile);
        }

        private Vector3 GetLaunchOrigin()
        {
            // Priority 1: SkaterAnimation.ThrowHand (right hand) with validation
            if (skaterAnimation != null && skaterAnimation.ThrowHand != null)
            {
                Vector3 handPos = skaterAnimation.ThrowHand.position;
                
                // Validate against backpack throw origin
                if (backpack != null && backpack.ThrowOrigin != null)
                {
                    Vector3 originPos = backpack.ThrowOrigin.position;
                    float maxOffset = config != null ? config.LaunchOriginMaxOffset : 0.8f;
                    
                    // Check distance from valid origin
                    if (Vector3.Distance(handPos, originPos) <= maxOffset)
                    {
                        // Check minimum height above feet
                        float minHeight = config != null ? config.MinLaunchHeightAboveFeet : 0.5f;
                        if (player != null && player.Motor != null)
                        {
                            float feetY = player.Motor.FeetY;
                            if (handPos.y >= feetY + minHeight)
                            {
                                return handPos;
                            }
                        }
                    }
                }
            }
            
            // Priority 2: backpack throw origin
            if (backpack != null && backpack.ThrowOrigin != null)
            {
                return backpack.ThrowOrigin.position;
            }
            
            // Fallback: approximate position
            return transformCache.position + Vector3.forward * LaunchForwardOffset + Vector3.up * LaunchUpOffset;
        }

        // Nearest stone ahead of the origin, within the aim range and lateral tolerance (half stone width + tolerance).
        private Stone FindAimTarget(Vector3 origin)
        {
            float minRange = config != null ? config.AimMinRange : DefaultAimMinRange;
            float maxRange = config != null ? config.AimMaxRange : DefaultAimMaxRange;
            float lateral = config != null ? config.AimLateralTolerance : DefaultAimLateralTolerance;

            Stone best = null;
            float bestDistance = float.MaxValue;
            List<Stone> stones = StoneRegistry.Active;
            for (int i = stones.Count - 1; i >= 0; i--)
            {
                Stone stone = stones[i];
                if (stone == null)
                {
                    continue;
                }

                Vector3 center = stone.ColliderCenter;
                Vector3 size = stone.ColliderSize;
                float distance = center.z - origin.z;
                if (distance < minRange || distance > maxRange)
                {
                    continue;
                }

                if (Mathf.Abs(center.x - origin.x) > Mathf.Abs(size.x) * 0.5f + lateral)
                {
                    continue;
                }

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = stone;
                }
            }
            return best;
        }

        // Launch velocity that brings the hat to the target's center height at T = distance / (forwardSpeed + vClose).
        // vClose is relative closing speed (stone moving toward player)
        private Vector3 AimVelocity(Vector3 origin, Vector3 targetCenter, float forwardSpeed)
        {
            // Get relative closing speed
            float vClose = GetClosingSpeed();
            
            float flightTime = Mathf.Max(0.05f, (targetCenter.z - origin.z) / (forwardSpeed + vClose));
            float verticalSpeed = (targetCenter.y - origin.y + 0.5f * Gravity * flightTime * flightTime) / flightTime;
            return new Vector3(0f, verticalSpeed, forwardSpeed);
        }

        private float GetClosingSpeed()
        {
            // Use cached StoneSpawner
            if (stoneSpawner != null)
            {
                return stoneSpawner.CurrentTrackSpeed();
            }
            
            // Fallback to config value
            return config != null ? config.AssumedStoneClosingSpeed : 10f;
        }

        private void MoveProjectiles(float dt)
        {
            float hitRadius = config != null ? config.HitRadius : DefaultHitRadius;
            float spinSpeed = config != null ? config.SpinSpeedDeg : DefaultSpinSpeedDeg;
            float despawnZ = config != null ? config.DespawnZ : DefaultDespawnZ;
            float groundY = config != null ? config.GroundDespawnY : DefaultGroundDespawnY;
            float graceTime = config != null ? config.GroundDespawnGraceTime : 0.15f;
            float homingAccel = config != null ? config.HomingAccel : DefaultHomingAccel;

            for (int i = activeProjectiles.Count - 1; i >= 0; i--)
            {
                HatProjectile projectile = activeProjectiles[i];
                if (projectile == null || !projectile.Active)
                {
                    activeProjectiles.RemoveAt(i);
                    continue;
                }

                Transform t = projectile.Transform;
                if (t == null)
                {
                    ReturnToPool(projectile, i);
                    continue;
                }

                projectile.Advance(dt);
                if (projectile.Elapsed >= MaxLifetime)
                {
                    ReturnToPool(projectile, i);
                    continue;
                }

                // Get velocity from projectile
                Vector3 velocity = projectile.Velocity;
                float speed = velocity.magnitude;
                if (speed <= 0f)
                {
                    ReturnToPool(projectile, i);
                    continue;
                }

                // Movement with sub-stepping
                float distance = speed * dt;
                int substeps = BonusLogic.MovementSubstepCount(distance, hitRadius);
                float substepDt = dt / substeps;
                Stone target = projectile.Target;

                bool destroyed = false;
                for (int step = 0; step < substeps && !destroyed; step++)
                {
                    // Apply gravity to velocity (v_y -= g * dt)
                    velocity.y -= Gravity * substepDt;

                    // Light homing on X and Y toward the target's current center (Z is the flight direction)
                    if (target != null && target.gameObject.activeInHierarchy)
                    {
                        Vector3 targetCenter = target.ColliderCenter;
                        Vector3 p = t.position;
                        velocity.x += Mathf.Clamp((targetCenter.x - p.x) * HomingGain, -homingAccel, homingAccel) * substepDt;
                        velocity.y += Mathf.Clamp((targetCenter.y - p.y) * HomingGain, -homingAccel, homingAccel) * substepDt;
                    }

                    // Move by velocity
                    Vector3 movement = velocity * substepDt;
                    t.position += movement;

                    // Spin around Y
                    t.Rotate(Vector3.up, spinSpeed * substepDt, Space.Self);

                    if (HitStone(t.position, hitRadius))
                    {
                        ReturnToPool(projectile, i);
                        destroyed = true;
                    }
                }

                // Update projectile velocity after all substeps
                if (!destroyed)
                {
                    projectile.SetVelocity(velocity);

                    // Despawn after passing the player, or after falling below the road
                    if (t.position.z >= despawnZ || (t.position.y < groundY && projectile.Elapsed >= graceTime))
                    {
                        ReturnToPool(projectile, i);
                    }
                }
            }
        }

        private bool HitStone(Vector3 projectilePosition, float hitRadius)
        {
            for (int i = StoneRegistry.Active.Count - 1; i >= 0; i--)
            {
                Stone stone = StoneRegistry.Active[i];
                if (stone == null)
                {
                    continue;
                }

                if (BonusLogic.IsProjectileHit3D(
                        projectilePosition,
                        stone.ColliderCenter,
                        stone.ColliderSize,
                        hitRadius))
                {
                    stone.Release();
                    if (player != null)
                    {
                        player.AddPointsForDestroyedStone(stone);
                    }
                    return true;
                }
            }

            return false;
        }

        private void ReturnToPool(HatProjectile projectile, int listIndex)
        {
            if (projectile == null)
            {
                return;
            }

            projectile.Deactivate();

            // Swap-remove from list
            int lastIndex = activeProjectiles.Count - 1;
            if (listIndex < lastIndex)
            {
                activeProjectiles[listIndex] = activeProjectiles[lastIndex];
            }
            activeProjectiles.RemoveAt(lastIndex);

            pool.Release(projectile);
        }
    }
}