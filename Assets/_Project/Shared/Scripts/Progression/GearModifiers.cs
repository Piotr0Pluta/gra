using UnityEngine;

namespace Game.Progression
{
    [System.Serializable]
    public struct GearModifiers
    {
        [Range(-15f, 15f)]
        public float speedPercent;
        [Range(-15f, 15f)]
        public float jumpPercent;
        [Range(-15f, 15f)]
        public float crouchPercent;
        [Range(-15f, 15f)]
        public float steerPercent;
    }

    public readonly struct LoadoutModifiers
    {
        public readonly float Speed;
        public readonly float Jump;
        public readonly float CrouchDuration;
        public readonly float Steer;

        public static readonly LoadoutModifiers Identity = new LoadoutModifiers(1f, 1f, 1f, 1f);

        public LoadoutModifiers(float speed, float jump, float crouchDuration, float steer)
        {
            Speed = speed;
            Jump = jump;
            CrouchDuration = crouchDuration;
            Steer = steer;
        }
    }
}