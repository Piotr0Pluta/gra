using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Hat Throw Config", fileName = "HatThrowConfig")]
    public class HatThrowConfig : ScriptableObject
    {
        [SerializeField]
        private float speed = 30f;

        [SerializeField]
        private float hitRadius = 0.30f;

        [SerializeField]
        private float arcHeight = 0.25f;

        [SerializeField]
        private float spinSpeedDeg = 720f;

        [SerializeField]
        private float despawnZ = 70f;

        [SerializeField]
        private float throwCooldown = 0.25f;

        [SerializeField]
        private float releaseDelay = 0.30f;

        [SerializeField]
        private int poolDefaultCapacity = 8;

        [SerializeField]
        private int poolMaxSize = 16;

        [SerializeField]
        private float aimMaxRange = 28f;

        [SerializeField]
        private float aimMinRange = 2f;

        [SerializeField]
        private float aimLateralTolerance = 0.6f;

        [SerializeField]
        private float homingAccel = 25f;

        [SerializeField]
        private float groundDespawnY = -0.2f;

        [SerializeField]
        private float flatArcApex = 0.25f;

        [SerializeField]
        private float launchOriginMaxOffset = 0.8f;

        [SerializeField]
        private float minLaunchHeightAboveFeet = 0.5f;

        [SerializeField]
        private float groundDespawnGraceTime = 0.15f;

        [SerializeField]
        private float assumedStoneClosingSpeed = 10f;

        public float Speed => speed;

        public float HitRadius => hitRadius;

        public float ArcHeight => arcHeight;

        public float SpinSpeedDeg => spinSpeedDeg;

        public float DespawnZ => despawnZ;

        public float ThrowCooldown => throwCooldown;

        public float ReleaseDelay => releaseDelay;

        public int PoolDefaultCapacity => poolDefaultCapacity;

        public int PoolMaxSize => poolMaxSize;

        public float AimMaxRange => aimMaxRange;

        public float AimMinRange => aimMinRange;

        public float AimLateralTolerance => aimLateralTolerance;

        public float HomingAccel => homingAccel;

        public float GroundDespawnY => groundDespawnY;

        public float FlatArcApex => flatArcApex;

        public float LaunchOriginMaxOffset => launchOriginMaxOffset;

        public float MinLaunchHeightAboveFeet => minLaunchHeightAboveFeet;

        public float GroundDespawnGraceTime => groundDespawnGraceTime;

        public float AssumedStoneClosingSpeed => assumedStoneClosingSpeed;
    }
}