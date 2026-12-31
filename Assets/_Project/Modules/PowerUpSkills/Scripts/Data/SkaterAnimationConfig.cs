using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Skater Animation Config", fileName = "SkaterAnimationConfig")]
    public class SkaterAnimationConfig : ScriptableObject
    {
        [SerializeField]
        private float poseSharpness = 10f;

        [SerializeField]
        private float breathAmplitude = 0.02f;

        [SerializeField]
        private float breathFrequency = 1.5f;

        [SerializeField]
        private float pushCycleSpeedFactor = 2f;

        [SerializeField]
        private float pushThighAngle = 60f;

        [SerializeField]
        private float pushShinAngle = 30f;

        [SerializeField]
        private float leanMaxDeg = 15f;

        [SerializeField]
        private float armSwingDeg = 30f;

        [SerializeField]
        private float landingSquash = 1.2f;

        [SerializeField]
        private float landingRecovery = 0.3f;

        [SerializeField]
        private float throwDuration = 0.55f;

        [SerializeField]
        private float throwWindupDeg = 20f;

        [SerializeField]
        private float throwReleaseDeg = 90f;

        [SerializeField]
        private float leanMaxRollDeg = 16f;

        [SerializeField]
        private float leanVelocityGain = 6f;

        [SerializeField]
        private float leanAccelGain = 0.1f;

        [SerializeField]
        private float leanFrequencyHz = 2.2f;

        [SerializeField]
        private float leanDampingRatio = 0.55f;

        [SerializeField]
        private float boardRollFactor = 0.5f;

        [SerializeField]
        private float headCounterRoll = 0.5f;

        [SerializeField]
        private float armCounterbalance = 0.5f;

        [SerializeField]
        private float innerKneeBend = 0.6f;

        [SerializeField]
        private float chestYawIntoTurn = 0.3f;

        [SerializeField]
        private float stanceHipsYawDeg = 80f;

        [SerializeField]
        private float stanceChestYawDeg = -35f;

        [SerializeField]
        private float stanceHeadYawDeg = -40f;

        [SerializeField]
        private float frontFootAngleDeg = 60f;

        [SerializeField]
        private float rearFootAngleDeg = 85f;

        [SerializeField]
        private float ridingKneeDeg = 25f;

        [SerializeField]
        private float pushIntervalMin = 5f;

        [SerializeField]
        private float pushIntervalMax = 7f;

        [SerializeField]
        private float pushDuration = 0.9f;

        [SerializeField]
        private float landingKneeAbsorbDeg = 45f;

        [SerializeField]
        private float ridingArmAbductDeg = 12f;

        [SerializeField]
        private float ridingElbowDeg = 15f;

        [SerializeField]
        private float ridingHipFlexDeg = 20f;

        [SerializeField]
        private float armCounterMaxDeg = 8f;

        [SerializeField]
        private float jumpHipFlexDeg = 40f;

        [SerializeField]
        private float jumpKneeExtraDeg = 45f;

        [SerializeField]
        private float jumpArmAbductDeg = 25f;

        [SerializeField]
        private float jumpElbowDeg = 25f;

        [SerializeField]
        private float crouchHipFlexDeg = 65f;

        [SerializeField]
        private float crouchKneeExtraDeg = 70f;

        [SerializeField]
        private float crouchSpineDeg = 12f;

        [SerializeField]
        private float crouchChestDeg = 18f;

        [SerializeField]
        private float crouchArmForwardDeg = 25f;

        [SerializeField]
        private float poseBlendInTime = 0.08f;

        [SerializeField]
        private float poseBlendOutTime = 0.12f;

        [SerializeField]
        private float kneeMaxDeg = 140f;

        [SerializeField]
        private float hipFlexMaxDeg = 120f;

        [SerializeField]
        private float elbowMaxDeg = 145f;

        [SerializeField]
        private float lateralAccelClamp = 40f;

        [SerializeField]
        private float rootCorrectionMaxM = 0.6f;

        public float PoseSharpness => poseSharpness;

        public float BreathAmplitude => breathAmplitude;

        public float BreathFrequency => breathFrequency;

        public float PushCycleSpeedFactor => pushCycleSpeedFactor;

        public float PushThighAngle => pushThighAngle;

        public float PushShinAngle => pushShinAngle;

        public float LeanMaxDeg => leanMaxDeg;

        public float ArmSwingDeg => armSwingDeg;

        public float LandingSquash => landingSquash;

        public float LandingRecovery => landingRecovery;

        public float ThrowDuration => throwDuration;

        public float ThrowWindupDeg => throwWindupDeg;

        public float ThrowReleaseDeg => throwReleaseDeg;

        public float LeanMaxRollDeg => leanMaxRollDeg;

        public float LeanVelocityGain => leanVelocityGain;

        public float LeanAccelGain => leanAccelGain;

        public float LeanFrequencyHz => leanFrequencyHz;

        public float LeanDampingRatio => leanDampingRatio;

        public float BoardRollFactor => boardRollFactor;

        public float HeadCounterRoll => headCounterRoll;

        public float ArmCounterbalance => armCounterbalance;

        public float InnerKneeBend => innerKneeBend;

        public float ChestYawIntoTurn => chestYawIntoTurn;

        public float StanceHipsYawDeg => stanceHipsYawDeg;

        public float StanceChestYawDeg => stanceChestYawDeg;

        public float StanceHeadYawDeg => stanceHeadYawDeg;

        public float FrontFootAngleDeg => frontFootAngleDeg;

        public float RearFootAngleDeg => rearFootAngleDeg;

        public float RidingKneeDeg => ridingKneeDeg;

        public float PushIntervalMin => pushIntervalMin;

        public float PushIntervalMax => pushIntervalMax;

        public float PushDuration => pushDuration;

        public float LandingKneeAbsorbDeg => landingKneeAbsorbDeg;

        public float RidingArmAbductDeg => ridingArmAbductDeg;

        public float RidingElbowDeg => ridingElbowDeg;

        public float RidingHipFlexDeg => ridingHipFlexDeg;

        public float ArmCounterMaxDeg => armCounterMaxDeg;

        public float JumpHipFlexDeg => jumpHipFlexDeg;

        public float JumpKneeExtraDeg => jumpKneeExtraDeg;

        public float JumpArmAbductDeg => jumpArmAbductDeg;

        public float JumpElbowDeg => jumpElbowDeg;

        public float CrouchHipFlexDeg => crouchHipFlexDeg;

        public float CrouchKneeExtraDeg => crouchKneeExtraDeg;

        public float CrouchSpineDeg => crouchSpineDeg;

        public float CrouchChestDeg => crouchChestDeg;

        public float CrouchArmForwardDeg => crouchArmForwardDeg;

        public float PoseBlendInTime => poseBlendInTime;

        public float PoseBlendOutTime => poseBlendOutTime;

        public float KneeMaxDeg => kneeMaxDeg;

        public float HipFlexMaxDeg => hipFlexMaxDeg;

        public float ElbowMaxDeg => elbowMaxDeg;

        public float LateralAccelClamp => lateralAccelClamp;

        public float RootCorrectionMaxM => rootCorrectionMaxM;
    }
}