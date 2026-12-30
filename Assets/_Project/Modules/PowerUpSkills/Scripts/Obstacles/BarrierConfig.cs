using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Obstacles
{
    /// <summary>
    /// Barrier spawner configuration as ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "BarrierConfig", menuName = "Game/Obstacles/Barrier Config")]
    public class BarrierConfig : ScriptableObject
    {
        [FormerlySerializedAs("prefab")]
        public Barrier prefab;

        /// <summary>
        /// Pool size per lane (total pool = 3 * poolSize).
        /// </summary>
        [FormerlySerializedAs("rozmiarPuli")]
        public int poolSize = 16;

        /// <summary>
        /// Minimum time between barriers.
        /// </summary>
        [FormerlySerializedAs("minimalnyInterwal")]
        public float minInterval = 1.5f;

        /// <summary>
        /// Maximum time between barriers.
        /// </summary>
        [FormerlySerializedAs("maksymalnyInterwal")]
        public float maxInterval = 3f;

        /// <summary>
        /// Minimum Z gap between barrier and stone.
        /// </summary>
        [FormerlySerializedAs("minimalnaOdstępaDoKamienia")]
        public float minGapToStoneZ = 5f;
    }
}