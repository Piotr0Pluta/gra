using NUnit.Framework;
using UnityEngine;

namespace GRA.Tests
{
    public class RunCadenceTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void Phase_GetNormalizedToOneUnitInterval()
        {
            Assert.AreEqual(0.25f, RunCadence.NormalizePhase(1.25f), Tolerance);
            Assert.AreEqual(0.75f, RunCadence.NormalizePhase(-0.25f), Tolerance);
            Assert.AreEqual(0f, RunCadence.NormalizePhase(3f), Tolerance);
        }

        [Test]
        public void Thighs_WorkInCounterPhaseBetweenSides()
        {
            foreach (float phase in new[] { 0f, 0.13f, 0.25f, 0.42f, 0.77f })
            {
                float right = RunCadence.ThighAngle(phase, 50f);
                float left = RunCadence.ThighAngle(phase + RunCadence.HalfCycleOffset, 50f);
                Assert.AreEqual(-right, left, Tolerance);
            }
        }

        [Test]
        public void Arms_AreInCounterPhaseToThighOfSameSide()
        {
            foreach (float phase in new[] { 0f, 0.2f, 0.5f, 0.83f })
            {
                float thighAngle = RunCadence.ThighAngle(phase, 40f);
                float armAngle = RunCadence.ArmAngle(phase, 40f);
                Assert.AreEqual(-thighAngle, armAngle, Tolerance);
            }
        }

        [Test]
        public void ThighAngle_AmplitudeGetsClampedToSafeRange()
        {
            foreach (float phase in new[] { 0.1f, 0.25f, 0.6f })
            {
                float angle = RunCadence.ThighAngle(phase, 500f);
                float angleLimit = RunCadence.ThighAngle(phase, 70f);
                float angleZero = RunCadence.ThighAngle(phase, 0f);
                float angleMin = RunCadence.ThighAngle(phase, 5f);
                Assert.AreEqual(angleLimit, angle, Tolerance);
                Assert.AreEqual(angleMin, angleZero, Tolerance);
                Assert.LessOrEqual(Mathf.Abs(angle), 70f + Tolerance);
            }
        }

        [Test]
        public void Knee_BendsOnlyInOneDirectionAndInSafeRange()
        {
            for (int i = 0; i < 12; i++)
            {
                float phase = i / 12f;
                float angle = RunCadence.KneeAngle(phase);
                Assert.GreaterOrEqual(angle, 0f);
                Assert.LessOrEqual(angle, 90f);
            }
        }

        [Test]
        public void Forearm_AlwaysAtLeastSlightlyBent()
        {
            for (int i = 0; i < 12; i++)
            {
                float phase = i / 12f;
                float angle = RunCadence.ForearmAngle(phase);
                Assert.GreaterOrEqual(angle, 30f);
                Assert.LessOrEqual(angle, 100f);
            }
        }

        [Test]
        public void TorsoLean_RemainsSubtle()
        {
            for (int i = 0; i < 12; i++)
            {
                float phase = i / 12f;
                Assert.LessOrEqual(Mathf.Abs(RunCadence.TorsoLean(phase)), 6f);
            }
        }

        [Test]
        public void HipLift_IsSmallComparedToCharacterHeight()
        {
            for (int i = 0; i < 12; i++)
            {
                float phase = i / 12f;
                Assert.LessOrEqual(Mathf.Abs(RunCadence.HipLift(phase)), 0.06f);
            }
        }

        [Test]
        public void Cadence_IsPeriodicFullCycle()
        {
            foreach (float phase in new[] { 0.11f, 0.37f, 0.64f })
            {
                Assert.AreEqual(RunCadence.ThighAngle(phase, 50f), RunCadence.ThighAngle(phase + 1f, 50f), Tolerance);
                Assert.AreEqual(RunCadence.KneeAngle(phase), RunCadence.KneeAngle(phase + 1f), Tolerance);
                Assert.AreEqual(RunCadence.ArmAngle(phase, 40f), RunCadence.ArmAngle(phase + 1f, 40f), Tolerance);
            }
        }
    }
}
