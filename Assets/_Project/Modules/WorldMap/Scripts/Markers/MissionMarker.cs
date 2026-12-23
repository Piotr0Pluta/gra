using UnityEngine;
using Game.Core;

namespace Game.WorldMap
{
    public class MissionMarker : MonoBehaviour
    {
        [SerializeField] private StageDefinition stage;
        [SerializeField] private Transform ring;
        [SerializeField] private Transform arrow;

        public StageDefinition Stage => stage;

        public Transform Ring => ring;
        public Transform Arrow => arrow;
    }
}