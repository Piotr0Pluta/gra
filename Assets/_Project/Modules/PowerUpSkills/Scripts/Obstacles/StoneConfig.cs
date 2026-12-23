using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Obstacles
{
    [System.Serializable]
    public struct StoneVariant
    {
        public Stone prefab;
        [FormerlySerializedAs("waga")] public float weight;
        [FormerlySerializedAs("rozmiarPuli")] public int poolSize;
        [FormerlySerializedAs("punkty")] public int points;
    }

    /// <summary>
    /// Stone variants configuration as ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "StoneConfig", menuName = "Game/Obstacles/Stone Config")]
    public class StoneConfig : ScriptableObject
    {
        [FormerlySerializedAs("warianty")] public StoneVariant[] variants;

        /// <summary>
        /// Y height of road surface top. Stone pivot is at bottom, so this is spawn y.
        /// </summary>
        [FormerlySerializedAs("wysokoscNawierzchni")]
        public float surfaceHeight = 0.1f;

        /// <summary>
        /// Half road width.
        /// </summary>
        [FormerlySerializedAs("polowaSzerokosciDrogi")]
        public float halfRoadWidth = 3f;
    }
}