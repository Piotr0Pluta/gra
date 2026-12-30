using UnityEngine;
using Game.Core;
using Game.Scenery;
using Game.Obstacles;
using Game.Progression;

namespace Game.Gameplay
{
    [DefaultExecutionOrder(-100)]
    public class RunBootstrap : MonoBehaviour
    {
        [SerializeField] private StageCatalog fallbackCatalog;
        [SerializeField] private TerrainSpawner terrainSpawner;
        [SerializeField] private StoneSpawner stoneSpawner;
        [SerializeField] private BarrierSpawner barrierSpawner;
        [SerializeField] private PlayerMovement player;

        private void Awake()
        {
            Time.timeScale = 1f;

            StageCatalog catalog = null;
            StageDefinition stage = GameSessionData.SelectedStage;

            if (stage == null)
            {
                catalog = fallbackCatalog;
                if (catalog != null)
                    stage = catalog.DefaultStage;
            }

            if (stage == null)
            {
                Debug.LogError("RunBootstrap: No stage configuration available.");
                return;
            }

            ApplyStage(stage);
        }

        private void ApplyStage(StageDefinition stage)
        {
            if (terrainSpawner != null)
            {
                terrainSpawner.SetTerrainConfig(stage.Terrain);
            }

            if (stoneSpawner != null)
            {
                stoneSpawner.stoneSpeed = stage.StartSpeed;
                stoneSpawner.obstacleDensity = stage.ObstacleDensity;
            }

            if (barrierSpawner != null)
            {
                barrierSpawner.Reset();
            }

            if (player != null)
            {
                player.roadLimit = stage.StartSpeed * PlayerProfile.Stats.SpeedMultiplier;
            }
        }
    }
}
