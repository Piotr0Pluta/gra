using UnityEngine;
using UnityEngine.Serialization;
using Game.Scenery;

// Terrain segment – MonoBehaviour on prefab, no Update
namespace Game.Scenery
{
    public class TerrainSegment : MonoBehaviour
    {
        private const string PlantingPointsContainerName = "PlantingPoints";

        [SerializeField]
        private Transform[] plantingPoints;

        private Transform cachedTransform;

        public Transform[] PlantingPoints => plantingPoints ??= BuildPlantingPoints();

        public Transform CachedTransform => cachedTransform ??= transform;

        public int VariantIndex { get; set; }

        void Awake()
        {
            cachedTransform = transform;
            plantingPoints = ClearPoints(plantingPoints);

            // Array assigned in editor takes precedence, otherwise build it from container children.
            if (plantingPoints.Length == 0)
            {
                plantingPoints = BuildPlantingPoints();
            }
        }

        // Removes empty elements (missing references), so spawner doesn't hit null in loop.
        private static Transform[] ClearPoints(Transform[] source)
        {
            if (source == null || source.Length == 0)
            {
                return System.Array.Empty<Transform>();
            }

            int valid = 0;
            for (int i = 0; i < source.Length; i++)
            {
                if (source[i] != null)
                {
                    valid++;
                }
            }

            if (valid == source.Length)
            {
                return source;
            }

            Transform[] result = new Transform[valid];
            int index = 0;
            for (int i = 0; i < source.Length; i++)
            {
                if (source[i] != null)
                {
                    result[index++] = source[i];
                }
            }
            return result;
        }

        // Called only in Awake (or once when no array), not in game loop.
        private Transform[] BuildPlantingPoints()
        {
            Transform container = transform.Find(PlantingPointsContainerName);
            if (container == null)
            {
                return System.Array.Empty<Transform>();
            }

            // GetComponentsInChildren returns container first, skip it.
            Transform[] all = container.GetComponentsInChildren<Transform>();
            if (all.Length <= 1)
            {
                return System.Array.Empty<Transform>();
            }

            Transform[] points = new Transform[all.Length - 1];
            System.Array.Copy(all, 1, points, 0, points.Length);
            return points;
        }
    }
}
