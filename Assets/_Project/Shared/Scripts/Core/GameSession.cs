using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Core
{
    public static class GameSession
    {
        public static StageDefinition SelectedStage { get; private set; }

        public static void Select(StageDefinition stage)
        {
            SelectedStage = stage;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SelectedStage = null;
        }
    }
}
