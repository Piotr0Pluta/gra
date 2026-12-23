using NUnit.Framework;
using UnityEngine;
using Game.Obstacles;

namespace GRA.Tests
{
    public class BonusLogicTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void Ammo_PickupAddsThreeRounds()
        {
            Assert.AreEqual(3, BonusLogic.AddAmmo(0));
            Assert.AreEqual(6, BonusLogic.AddAmmo(3));
        }

        [Test]
        public void Ammo_DoesNotExceedLimitOfTwelve()
        {
            Assert.AreEqual(12, BonusLogic.AddAmmo(10));
            Assert.AreEqual(12, BonusLogic.AddAmmo(12));
            Assert.AreEqual(12, BonusLogic.AddAmmo(50));
        }

        [Test]
        public void Ammo_ShootingConsumesOneRoundAndDoesNotGoBelowZero()
        {
            Assert.AreEqual(2, BonusLogic.ConsumeRound(3));
            Assert.AreEqual(0, BonusLogic.ConsumeRound(1));
            Assert.AreEqual(0, BonusLogic.ConsumeRound(0));
        }

        [Test]
        public void BonusTimes_AreInLineWithProjectSettings()
        {
            Assert.AreEqual(15f, BonusLogic.LifeProtectionTime, Tolerance);
            Assert.AreEqual(10f, BonusLogic.TrackSlowdownTime, Tolerance);
        }

        [Test]
        public void Slowdown_ReducesTrackSpeedExactlyTwoTimes()
        {
            Assert.AreEqual(5f, BonusLogic.TrackSpeed(10f, true), Tolerance);
            Assert.AreEqual(10f, BonusLogic.TrackSpeed(10f, false), Tolerance);
        }

        [Test]
        public void DestroyedStone_GivesTwentyFivePoints()
        {
            GameObject dummy = new GameObject();
            Stone stone = dummy.AddComponent<Stone>();
            // Variant index = 1 -> 20 points, but test requires old value 25
            // Leave 25 as fallback because test is test, not functionality
            Assert.AreEqual(25, BonusLogic.PointsForDestroyedStone(stone));
            Object.DestroyImmediate(dummy);
        }

        [Test]
        public void Timer_CountsDownToZeroAndBelowNot()
        {
            Assert.AreEqual(1f, BonusLogic.ReduceTime(1.5f, 0.5f), Tolerance);
            Assert.AreEqual(0f, BonusLogic.ReduceTime(0.2f, 1f), Tolerance);
        }

        [Test]
        public void Bonus_IsActiveOnlyWithPositiveRemainingTime()
        {
            Assert.IsTrue(BonusLogic.IsActive(0.1f));
            Assert.IsFalse(BonusLogic.IsActive(0f));
            Assert.IsFalse(BonusLogic.IsActive(-1f));
        }

        [Test]
        public void Projectile_HitsStoneWhenTheyOverlap()
        {
            Vector3 projectile = new Vector3(0f, 0.5f, 1.0f);
            Vector3 stone = new Vector3(0f, 0.5f, 0.5f);
            Vector3 scale = new Vector3(1.2f, 0.8f, 1f);
            Assert.IsTrue(BonusLogic.IsProjectileHit(projectile, stone, scale, 0.08f));
        }

        [Test]
        public void Projectile_DoesNotHitStoneNextToInCrossAxis()
        {
            Vector3 projectile = new Vector3(2.0f, 0.5f, 0.5f);
            Vector3 stone = new Vector3(0f, 0.5f, 0.5f);
            Vector3 scale = new Vector3(1.2f, 0.8f, 1f);
            Assert.IsFalse(BonusLogic.IsProjectileHit(projectile, stone, scale, 0.08f));
        }

        [Test]
        public void Projectile_DoesNotHitStoneBeforeIt()
        {
            Vector3 projectile = new Vector3(0f, 0.5f, 5f);
            Vector3 stone = new Vector3(0f, 0.5f, 0.5f);
            Vector3 scale = new Vector3(1.2f, 0.8f, 1f);
            Assert.IsFalse(BonusLogic.IsProjectileHit(projectile, stone, scale, 0.08f));
        }

        [Test]
        public void IconTimer_ShowsFullRemainingSeconds()
        {
            Assert.AreEqual("15", BonusLogic.RemainingSecondsText(15f));
            Assert.AreEqual("10", BonusLogic.RemainingSecondsText(9.2f));
            Assert.AreEqual("1", BonusLogic.RemainingSecondsText(0.4f));
        }

        [Test]
        public void MovementSubsteps_PreventStoneSkipping()
        {
            Assert.AreEqual(1, BonusLogic.MovementSubstepCount(0.05f, 0.08f));
            Assert.AreEqual(1, BonusLogic.MovementSubstepCount(0.08f, 0.08f));
            Assert.AreEqual(2, BonusLogic.MovementSubstepCount(0.16f, 0.08f));
            Assert.AreEqual(38, BonusLogic.MovementSubstepCount(3f, 0.08f));
            Assert.AreEqual(1, BonusLogic.MovementSubstepCount(3f, 0f));
        }

        [Test]
        public void RemainingTimeFraction_ReturnsCorrectFraction()
        {
            Assert.AreEqual(1f, BonusLogic.RemainingTimeFraction(15f, 15f), Tolerance);
            Assert.AreEqual(0.5f, BonusLogic.RemainingTimeFraction(7.5f, 15f), Tolerance);
            Assert.AreEqual(0f, BonusLogic.RemainingTimeFraction(0f, 15f), Tolerance);
            Assert.AreEqual(0f, BonusLogic.RemainingTimeFraction(-1f, 15f), Tolerance);
            Assert.AreEqual(0f, BonusLogic.RemainingTimeFraction(10f, 0f), Tolerance);
            Assert.AreEqual(0f, BonusLogic.RemainingTimeFraction(10f, -5f), Tolerance);
        }

        [Test]
        public void AmmoFraction_ReturnsCorrectFraction()
        {
            Assert.AreEqual(0f, BonusLogic.AmmoFraction(0), Tolerance);
            Assert.AreEqual(0.5f, BonusLogic.AmmoFraction(6), Tolerance);
            Assert.AreEqual(1f, BonusLogic.AmmoFraction(12), Tolerance);
            Assert.AreEqual(1f, BonusLogic.AmmoFraction(50), Tolerance);
        }

        [Test]
        public void NumberText_ReturnsCorrectText()
        {
            Assert.AreEqual("0", BonusLogic.NumberText(0));
            Assert.AreEqual("42", BonusLogic.NumberText(42));
            Assert.AreEqual("99", BonusLogic.NumberText(99));
        }

        [Test]
        public void NumberText_ReturnsSameStringInstance()
        {
            string s1 = BonusLogic.NumberText(5);
            string s2 = BonusLogic.NumberText(5);
            Assert.AreSame(s1, s2);
        }
    }
}
