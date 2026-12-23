using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Core
{
    public static class GameSessionData
    {
        public static StageDefinition SelectedStage { get; private set; }
        public static bool HasStage => SelectedStage != null;
        public static string StageName => SelectedStage?.DisplayName ?? string.Empty;
        public static string DistrictName => SelectedStage?.DistrictName ?? string.Empty;
        public static float StartSpeed => SelectedStage?.StartSpeed ?? 10f;
        public static float ObstacleDensity => SelectedStage?.ObstacleDensity ?? 1f;
        public static StageDifficulty Difficulty => SelectedStage != null ? SelectedStage.Difficulty : StageDifficulty.Easy;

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
