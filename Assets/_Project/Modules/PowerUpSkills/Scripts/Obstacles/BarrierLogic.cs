using UnityEngine;

namespace Game.Obstacles
{
    /// <summary>
    /// Pure logic for barrier collision detection and lane positioning.
    /// Following zero GC Alloc rule: no allocation, no Unity API except Mathf.
    /// </summary>
    public static class BarrierLogic
    {
        private const float TopTolerance = 0.03f;

        /// <summary>
        /// Checks if player collides with barrier.
        /// Player AABB in XZ (halfWidth, halfLength) and Y range (feetY, headY).
        /// Barrier collider is only on crossbar (center Y = 1.20, size Y = 0.20).
        /// </summary>
        public static bool IsHit(Vector3 barrierCenter, Vector3 barrierSize,
            float playerX, float playerZ,
            float playerHalfWidth, float playerHalfLength,
            float feetY, float headY)
        {
            float barrierHalfWidth = Mathf.Abs(barrierSize.x) * 0.5f;
            float barrierHalfLength = Mathf.Abs(barrierSize.z) * 0.5f;

            bool overlapsWidth =
                Mathf.Abs(barrierCenter.x - playerX) <= playerHalfWidth + barrierHalfWidth;

            bool overlapsLength =
                Mathf.Abs(barrierCenter.z - playerZ) <= playerHalfLength + barrierHalfLength;

            if (!overlapsWidth || !overlapsLength)
            {
                return false;
            }

            // Y check: the crossbar spans barrierBottom..barrierTop in world space (spawn Y 0.1 + collider).
            // Feet must stay 0.03 m below the top edge to count as a hit, so a clean jump is not punished.
            float barrierBottom = barrierCenter.y - barrierSize.y * 0.5f;
            float barrierTop = barrierCenter.y + barrierSize.y * 0.5f;

            bool overlapsY = feetY < barrierTop - TopTolerance && headY > barrierBottom;

            return overlapsY;
        }

        /// <summary>
        /// Calculates center X of lane index (0=left, 1=center, 2=right).
        /// </summary>
        public static float LaneCenterX(int laneIndex, float halfRoadWidth)
        {
            if (laneIndex < 0 || laneIndex > 2)
            {
                laneIndex = 1; // default to center
            }

            float laneWidth = 2f * halfRoadWidth / 3f;
            float laneCenter = -halfRoadWidth + laneWidth * laneIndex + laneWidth * 0.5f;
            return laneCenter;
        }

        /// <summary>
        /// Returns barrier width (same as lane width).
        /// </summary>
        public static float Width(float halfRoadWidth)
        {
            return 2f * halfRoadWidth / 3f;
        }
    }
}