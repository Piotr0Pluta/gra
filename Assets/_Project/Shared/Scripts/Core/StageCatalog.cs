using UnityEngine;

namespace Game.Core
{
    [CreateAssetMenu(fileName = "StageCatalog", menuName = "Game/Stage Catalog")]
    public class StageCatalog : ScriptableObject
    {
        [SerializeField] private StageDefinition[] stages;
        [SerializeField] private StageDefinition defaultStage;

        public StageDefinition[] Stages => stages;
        public StageDefinition DefaultStage => defaultStage;
    }
}
