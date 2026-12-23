using UnityEngine;
using Game.Scenery;
using Game.Obstacles;

namespace Game.Core
{
    [CreateAssetMenu(fileName = "StageDefinition", menuName = "Game/Stage Definition")]
    public class StageDefinition : ScriptableObject
    {
        [SerializeField] private string stageId;
        [SerializeField] private string displayName;
        [SerializeField] private TerrainConfig terrain;
        [SerializeField] private StoneConfig stones;
        [SerializeField] private float speedMultiplier = 1.0f;
        [SerializeField] private Vector2 mapPosition;

        public string StageId => stageId;
        public string DisplayName => displayName;
        public TerrainConfig Terrain => terrain;
        public StoneConfig Stones => stones;
        public float SpeedMultiplier => speedMultiplier;
        public Vector2 MapPosition => mapPosition;
    }
}
