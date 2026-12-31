using UnityEngine;
using Game.Obstacles;
using Game.Progression;

// Bonus types appearing on the road.
public enum BonusType
{
    Pistol,        // ammo for shooting stones
    LifeProtection,// for 15s collision with stone doesn't cost life
    Slowdown       // for 10s stones move 2x slower
}

// Pure bonus logic - no MonoBehaviour, fully unit testable
// in Assets/Tests.
public static class BonusLogic
{
    public static int AmmoPerBonus = 3;   // ammo per pistol bonus
    public const int MaxAmmo = 12;     // ammo accumulation limit
    public const float LifeProtectionTime = 15f;
    public const float TrackSlowdownTime = 10f;
    public const float SlowdownMultiplier = 0.5f; // track speed 2x slower

    public static int PointsForDestroyedStone(Stone stone)
    {
        return stone != null ? stone.Points : 25;
    }

    public static int AddAmmo(int current, int amount = 3)
    {
        return Mathf.Min(MaxAmmo, current + amount);
    }

    public static int ConsumeRound(int current)
    {
        return Mathf.Max(0, current - 1);
    }

    public static float ReduceTime(float remaining, float deltaTime)
    {
        return Mathf.Max(0f, remaining - deltaTime);
    }

    public static bool IsActive(float remaining)
    {
        return remaining > 0f;
    }

    public static float TrackSpeed(float baseSpeed, bool slowdownActive)
    {
        float profileMult = PlayerProfile.Stats.SpeedMultiplier;
        float finalSpeed = baseSpeed * profileMult;
        return slowdownActive ? finalSpeed * SlowdownMultiplier : finalSpeed;
    }

    // Check if projectile with given center and radius hit a stone
    // with given center and scale (X and Z axes are sufficient in this game).
    public static bool IsProjectileHit(
        Vector3 projectileCenter,
        Vector3 stoneCenter,
        Vector3 stoneScale,
        float projectileRadius)
    {
        float stoneHalfWidth = Mathf.Abs(stoneScale.x) * 0.5f;
        float stoneHalfLength = Mathf.Abs(stoneScale.z) * 0.5f;

        bool inWidth =
            Mathf.Abs(projectileCenter.x - stoneCenter.x) <= stoneHalfWidth + projectileRadius;
        bool inLength =
            Mathf.Abs(projectileCenter.z - stoneCenter.z) <= stoneHalfLength + projectileRadius;

        return inWidth && inLength;
    }

    // Sphere (projectile center, radius) against an axis-aligned box (stone collider center and size).
    // Distance from the sphere center to the closest box point is compared with the radius. No allocation.
    public static bool IsProjectileHit3D(
        Vector3 projectileCenter,
        Vector3 stoneCenter,
        Vector3 stoneSize,
        float projectileRadius)
    {
        float dx = Mathf.Max(0f, Mathf.Abs(projectileCenter.x - stoneCenter.x) - Mathf.Abs(stoneSize.x) * 0.5f);
        float dy = Mathf.Max(0f, Mathf.Abs(projectileCenter.y - stoneCenter.y) - Mathf.Abs(stoneSize.y) * 0.5f);
        float dz = Mathf.Max(0f, Mathf.Abs(projectileCenter.z - stoneCenter.z) - Mathf.Abs(stoneSize.z) * 0.5f);
        return dx * dx + dy * dy + dz * dz <= projectileRadius * projectileRadius;
    }

    // Text on bonus icon timer: remaining full seconds.
    public static string RemainingSecondsText(float remaining)
    {
        return NumberText(Mathf.CeilToInt(remaining));
    }

    // New methods for HUD
    public static float RemainingTimeFraction(float remaining, float total)
    {
        if (total <= 0f)
        {
            return 0f;
        }
        return Mathf.Clamp01(remaining / total);
    }

    public static float RemainingTimeFraction(float remaining, float total, float maxTime)
    {
        if (maxTime <= 0f)
        {
            return 0f;
        }
        return Mathf.Clamp01(remaining / maxTime);
    }

    public static float AmmoFraction(int ammo)
    {
        return Mathf.Clamp01((float)ammo / MaxAmmo);
    }

    private static readonly string[] NumberStrings = GenerateNumberStrings();

    private static string[] GenerateNumberStrings()
    {
        string[] result = new string[100];
        for (int i = 0; i < 100; i++)
        {
            result[i] = i.ToString();
        }
        return result;
    }

    public static string NumberText(int value)
    {
        if (value >= 0 && value < NumberStrings.Length)
        {
            return NumberStrings[value];
        }
        return value.ToString();
    }

    // Number of projectile movement substeps, none can be longer than
    // maxStep - this prevents projectile from "skipping over" stone in long
    // frame (anti-tunneling sampling of track).
    public static int MovementSubstepCount(float distance, float maxStep)
    {
        if (maxStep <= 0f || distance <= maxStep)
        {
            return 1;
        }

        return Mathf.CeilToInt(distance / maxStep);
    }
}
