using UnityEngine;

namespace Game.Obstacles
{
    /// <summary>
    /// Pure logic for variant selection, spawn position calculation, and limits.
    /// Following zero GC Alloc rule: no allocation, no Unity API except Mathf.
    /// </summary>
    public static class StoneLogic
    {
        /// <summary>
        /// Selects variant index based on random value in [0, 1) range and cumulative weight sum.
        /// Assumes last element of cumulativeWeights is 1.0.
        /// </summary>
        public static int PickVariant(float random01, float[] cumulativeWeights)
        {
            for (int i = 0; i < cumulativeWeights.Length; i++)
            {
                if (random01 < cumulativeWeights[i])
                {
                    return i;
                }
            }
            return cumulativeWeights.Length - 1;
        }

        /// <summary>
        /// Calculates y pivot for stone that should sit at bottom (pivot at bottom).
        /// SurfaceHeight is y of road top, so pivot = surfaceHeight.
        /// </summary>
        public static float SpawnHeight(float surfaceHeight)
        {
            return surfaceHeight;
        }

        /// <summary>
        /// Gives maximum X range where stone doesn't stick out past the road.
        /// Formula: halfRoadWidth - halfStoneWidthX
        /// </summary>
        public static float XLimit(float halfRoadWidth, float stoneWidthX)
        {
            return Mathf.Max(0f, halfRoadWidth - (stoneWidthX * 0.5f));
        }
    }
}
