using NUnit.Framework;
using UnityEngine;
using Game.Obstacles;

namespace GRA.Tests
{
    public class GameLogicTests
    {
        private const float PlayerHalfWidth = 0.5f;
        private const float PlayerHalfLength = 0.5f;

        // Player stands at (0, 0), stones have bounds x [-0.6, 0.6], z [24.5, 25.5]
        private static Bounds StoneBounds(float centerX, float centerZ, float width, float length)
        {
            return new Bounds(
                new Vector3(centerX, 0.5f, centerZ),
                new Vector3(width, 0.8f, length));
        }

        [Test]
        public void Collision_DetectedWhenStoneOverlapsPlayer()
        {
            Bounds stone = StoneBounds(0f, 0f, 1.2f, 1f);
            bool result = GameLogic.IsStoneCollidingWithPlayer(stone, 0f, 0f, PlayerHalfWidth, PlayerHalfLength);
            Assert.IsTrue(result);
        }

        [Test]
        public void Collision_NotDetectedWhenStonePassesPlayerFromSide()
        {
            // Stone center x = 1.6: bounds x [1.0, 2.2], player occupies x [-0.5, 0.5]
            Bounds stone = StoneBounds(1.6f, 0f, 1.2f, 1f);
            bool result = GameLogic.IsStoneCollidingWithPlayer(stone, 0f, 0f, PlayerHalfWidth, PlayerHalfLength);
            Assert.IsFalse(result);
        }

        [Test]
        public void Collision_NotDetectedWhenStoneIsStillApproaching()
        {
            Bounds stone = StoneBounds(0f, 5f, 1.2f, 1f);
            bool result = GameLogic.IsStoneCollidingWithPlayer(stone, 0f, 0f, PlayerHalfWidth, PlayerHalfLength);
            Assert.IsFalse(result);
        }

        [Test]
        public void Collision_DetectedWhenStoneTouchesPlayerEdge()
        {
            // Stone starts exactly at player edge (z = 0.5)
            Bounds stone = StoneBounds(0f, 1f, 1.2f, 1f);
            bool result = GameLogic.IsStoneCollidingWithPlayer(stone, 0f, 0f, PlayerHalfWidth, PlayerHalfLength);
            Assert.IsTrue(result);
        }

        [Test]
        public void CollisionWithTransform_DetectedWhenStoneOverlapsPlayer()
        {
            // Stone with scale 1.2 x 1 standing on player (0, 0)
            bool result = GameLogic.IsStoneCollidingWithPlayer(
                new Vector3(0f, 0.5f, 0f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PlayerHalfWidth, PlayerHalfLength);
            Assert.IsTrue(result);
        }

        [Test]
        public void CollisionWithTransform_NotDetectedWhenStoneIsStillFar()
        {
            // Stone just approaching from longer distance (z = 50)
            bool result = GameLogic.IsStoneCollidingWithPlayer(
                new Vector3(0f, 0.5f, 50f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PlayerHalfWidth, PlayerHalfLength);
            Assert.IsFalse(result);
        }

        [Test]
        public void CollisionWithTransform_NotDetectedWhenStonePassesPlayerFromSide()
        {
            // Distance in X axis exceeds sum of halves (1.6 > 0.5 + 0.6)
            bool result = GameLogic.IsStoneCollidingWithPlayer(
                new Vector3(1.61f, 0.5f, 0f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PlayerHalfWidth, PlayerHalfLength);
            Assert.IsFalse(result);
        }

        [Test]
        public void CollisionWithTransform_DetectedOnlyAtPlayerEdge()
        {
            // Boundary in Z axis: half player + half stone = 1.0
            bool atBoundary = GameLogic.IsStoneCollidingWithPlayer(
                new Vector3(0f, 0.5f, 1f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PlayerHalfWidth, PlayerHalfLength);
            bool JustPastBoundary = GameLogic.IsStoneCollidingWithPlayer(
                new Vector3(0f, 0.5f, 1.01f), new Vector3(1.2f, 0.8f, 1f),
                0f, 0f, PlayerHalfWidth, PlayerHalfLength);
            Assert.IsTrue(atBoundary);
            Assert.IsFalse(JustPastBoundary);
        }

        [Test]
        public void Points_IncreaseWithEachDodgedStone()
        {
            StoneConfig config = ScriptableObject.CreateInstance<StoneConfig>();
            config.variants = new StoneVariant[3];
            config.variants[0] = new StoneVariant { points = 10 };
            config.variants[1] = new StoneVariant { points = 20 };
            config.variants[2] = new StoneVariant { points = 30 };

            Assert.AreEqual(10, GameLogic.PointsForDodgedStone(0, 0, config));
            Assert.AreEqual(27, GameLogic.PointsForDodgedStone(7, 1, config));

            ScriptableObject.DestroyImmediate(config);
        }

        [Test]
        public void PointsText_ContainsCurrentNumber()
        {
            Assert.AreEqual("Punkty: 0", GameLogic.PointsText(0));
            Assert.AreEqual("Punkty: 12", GameLogic.PointsText(12));
        }

        [Test]
        public void LifeLoss_SubtractsOneLife()
        {
            Assert.AreEqual(2, GameLogic.LoseLife(3));
            Assert.AreEqual(1, GameLogic.LoseLife(2));
        }

        [Test]
        public void LifeLoss_DoesNotGoBelowZero()
        {
            Assert.AreEqual(0, GameLogic.LoseLife(1));
            Assert.AreEqual(0, GameLogic.LoseLife(0));
        }

        [Test]
        public void GameOver_OnlyAtZeroLives()
        {
            Assert.IsFalse(GameLogic.IsGameOver(3));
            Assert.IsFalse(GameLogic.IsGameOver(1));
            Assert.IsTrue(GameLogic.IsGameOver(0));
        }

        [Test]
        public void FormatTime_InLineWithMinuteSecondFormat()
        {
            Assert.AreEqual("00:07.3", GameLogic.FormatTime(7.3f));
            Assert.AreEqual("01:05.0", GameLogic.FormatTime(65.0f));
            Assert.AreEqual("00:00.0", GameLogic.FormatTime(-5f));
        }

        [Test]
        public void LivesText_ShowsFullHeartListOnStart()
        {
            string text = GameLogic.LivesText(3, 3);
            Assert.AreEqual("Zycia: \u2665 \u2665 \u2665", text);
        }

        [Test]
        public void LivesText_ShowsLostLivesAsDots()
        {
            string text = GameLogic.LivesText(1, 3);
            Assert.AreEqual("Zycia: \u2665 \u00B7 \u00B7", text);
        }

        [Test]
        public void LivesText_EmptyListAfterLosingAll()
        {
            string text = GameLogic.LivesText(0, 3);
            Assert.AreEqual("Zycia: \u00B7 \u00B7 \u00B7", text);
        }
    }
}
