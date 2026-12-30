using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Data
{
    /// <summary>
    /// Skateboard configuration as ScriptableObject.
    /// Heights are relative to StoneConfig.surfaceHeight.
    /// </summary>
    [CreateAssetMenu(fileName = "SkateboardConfig", menuName = "Game/Data/Skateboard Config")]
    public class SkateboardConfig : ScriptableObject
    {
        /// <summary>
        /// Jump arc height (apex Y - standing Y).
        /// </summary>
        [FormerlySerializedAs("wysokoscSkoku")]
        public float jumpHeight = 1.5f;

        /// <summary>
        /// Jump duration from ground to ground.
        /// </summary>
        [FormerlySerializedAs("czasSkoku")]
        public float jumpDuration = 0.8f;

        /// <summary>
        /// Crouch duration.
        /// </summary>
        [FormerlySerializedAs("czasKucania")]
        public float crouchDuration = 0.8f;

        /// <summary>
        /// Player Y when standing (feet).
        /// </summary>
        [FormerlySerializedAs("wysokoscStojacego")]
        public float standingHeight = 1.8f;

        /// <summary>
        /// Player Y when crouching (feet).
        /// </summary>
        [FormerlySerializedAs("wysokoscKuca")] public float crouchHeight = 0.95f;

        /// <summary>
        /// Swipe threshold in screen fraction (multiplied by Screen.height).
        /// </summary>
        [FormerlySerializedAs("progGestu")]
        public float swipeThresholdScreenFraction = 0.04f;

        /// <summary>
        /// Vertical dominance ratio (vertical delta must be > horizontal * this).
        /// </summary>
        [FormerlySerializedAs("wzglednaDominacjaPionu")]
        public float verticalDominanceRatio = 1.2f;

        /// <summary>
        /// Fast fall speed when crouching in air (Y per second).
        /// </summary>
        [FormerlySerializedAs("predkoscSzybkiegoSpadania")]
        public float fastFallSpeed = 8f;

        /// <summary>
        /// Yaw rotation of stance (lean into turn).
        /// </summary>
        [FormerlySerializedAs("yawStosowania")]
        public float stanceYaw = 15f;

        /// <summary>
        /// Upper surface Y of skateboard (distance from feet).
        /// </summary>
        [FormerlySerializedAs("wysokoscDeski")]
        public float boardHeight = 0.1347773f;
    }
}