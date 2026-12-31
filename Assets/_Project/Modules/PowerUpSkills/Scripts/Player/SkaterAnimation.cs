using UnityEngine;
using Game.Data;

namespace Game.Player
{
    /// <summary>
    /// Animates character model for skateboard states: stance, jump, crouch, lean.
    /// Reads SkateboardMotor.State and applies poses to CharacterModel bones.
    /// Zero GC Alloc: no allocations in Update.
    /// Features: stance "regular", lean spring, push cycle, knee absorption on landing.
    /// </summary>
    public class SkaterAnimation : MonoBehaviour
    {
        [SerializeField]
        private SkateboardMotor motor;

        [SerializeField]
        private CharacterModel model;

        [SerializeField]
        private SkaterAnimationConfig config;

        private enum Bone
        {
            Hips,
            Spine,
            Chest,
            Neck,
            Head,
            ClavicleL,
            UpperArmL,
            ForearmL,
            HandL,
            ThighL,
            ShinL,
            FootL,
            ClavicleR,
            UpperArmR,
            ForearmR,
            HandR,
            ThighR,
            ShinR,
            FootR,
            Count
        }

        // Bone system
        private Transform[] _bones;
        private Quaternion[] _baseRot;
        private Vector3[] _offsetDeg;
        private Vector3 _rootRestLocalPos;

        // Spring-damper lean system
        private float _currentLeanRollRad;
        private float _currentLeanVelocity;
        
        // State tracking
        private SkateboardState _prevState;
        private float _landingAbsorbTime;
        private bool _landingAbsorbActive;
        
        // Push cycle tracking
        private float _pushTimer;
        private bool _pushActive;
        private float _pushTime;
        
        // Lateral movement smoothing
        private float _prevX;
        private float _smoothedLateralVelocity;
        private float _smoothedLateralAcceleration;
        
        // Throw animation state
        private bool _throwPlaying;
        private float _throwTime;
        private bool _throwReleaseConsumed;

        // Jump and crouch blending
        private float _jumpWeight;
        private float _crouchWeight;
        private float _jumpPhase; // 0..1 within jump duration
        
        // Board transform reference (visual board)
        private Transform _boardTransform;

        /// <summary>
        /// Hand transform for throwing (right hand).
        /// </summary>
        public Transform ThrowHand => model?.HandR;

        /// <summary>
        /// Called right after AddComponent: references are not available yet in Awake.
        /// </summary>
        public void Initialize(SkateboardMotor skateboardMotor, CharacterModel characterModel, SkaterAnimationConfig animationConfig = null)
        {
            motor = skateboardMotor;
            model = characterModel;
            config = animationConfig;

            if (motor == null)
            {
                Debug.LogError("SkaterAnimation: Missing motor.", this);
                enabled = false;
                return;
            }

            if (model == null)
            {
                Debug.LogError("SkaterAnimation: Missing model.", this);
                enabled = false;
                return;
            }

            // Initialize bone system
            InitializeBones();
            
            // Find board transform (visual)
            _boardTransform = FindBoardTransform();
            
            // Initialize smoothed values
            _prevX = transform.position.x;
            _smoothedLateralVelocity = 0f;
            _smoothedLateralAcceleration = 0f;
            
            // Initialize jump/crouch weights
            _jumpWeight = 0f;
            _crouchWeight = 0f;
            _jumpPhase = 0f;
        }

        private void InitializeBones()
        {
            int boneCount = (int)Bone.Count;
            _bones = new Transform[boneCount];
            _baseRot = new Quaternion[boneCount];
            _offsetDeg = new Vector3[boneCount];

            // Map bones
            _bones[(int)Bone.Hips] = model.Hips;
            _bones[(int)Bone.Spine] = model.Spine;
            _bones[(int)Bone.Chest] = model.Chest;
            _bones[(int)Bone.Neck] = model.Neck;
            _bones[(int)Bone.Head] = model.Head;
            _bones[(int)Bone.ClavicleL] = model.ClavicleL;
            _bones[(int)Bone.UpperArmL] = model.UpperArmL;
            _bones[(int)Bone.ForearmL] = model.ForearmL;
            _bones[(int)Bone.HandL] = model.HandL;
            _bones[(int)Bone.ThighL] = model.ThighL;
            _bones[(int)Bone.ShinL] = model.ShinL;
            _bones[(int)Bone.FootL] = model.FootL;
            _bones[(int)Bone.ClavicleR] = model.ClavicleR;
            _bones[(int)Bone.UpperArmR] = model.UpperArmR;
            _bones[(int)Bone.ForearmR] = model.ForearmR;
            _bones[(int)Bone.HandR] = model.HandR;
            _bones[(int)Bone.ThighR] = model.ThighR;
            _bones[(int)Bone.ShinR] = model.ShinR;
            _bones[(int)Bone.FootR] = model.FootR;

            // Store base rotations
            for (int i = 0; i < boneCount; i++)
            {
                if (_bones[i] != null)
                {
                    _baseRot[i] = _bones[i].localRotation;
                }
            }

            // Store root rest position
            if (model.Root != null)
            {
                _rootRestLocalPos = model.Root.localPosition;
            }
        }

        private Transform FindBoardTransform()
        {
            // Look for skateboard in children
            foreach (Transform child in transform)
            {
                if (child.name.Contains("Skateboard") || child.name.Contains("Board"))
                {
                    return child;
                }
            }
            
            // Fallback to motor's transform if it has a child named "Board"
            if (motor != null)
            {
                Transform motorTransform = motor.transform;
                foreach (Transform child in motorTransform)
                {
                    if (child.name.Contains("Skateboard") || child.name.Contains("Board"))
                    {
                        return child;
                    }
                }
            }
            
            return null;
        }

        public void Update()
        {
            if (model == null || motor == null || model.Root == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            // Zero offset accumulators at start of frame
            for (int i = 0; i < (int)Bone.Count; i++)
            {
                _offsetDeg[i] = Vector3.zero;
            }

            SkateboardState state = motor.State;

            // Detect landing (Jumping -> Riding transition)
            if (_prevState == SkateboardState.Jumping && state == SkateboardState.Riding)
            {
                _landingAbsorbActive = true;
                _landingAbsorbTime = 0f;
            }
            _prevState = state;

            // Get config values with fallbacks
            float leanMaxRollDeg = config?.LeanMaxRollDeg ?? 16f;
            float leanVelocityGain = config?.LeanVelocityGain ?? 6f;
            float leanAccelGain = config?.LeanAccelGain ?? 0.1f;
            float leanFrequencyHz = config?.LeanFrequencyHz ?? 2.2f;
            float leanDampingRatio = config?.LeanDampingRatio ?? 0.55f;
            float boardRollFactor = config?.BoardRollFactor ?? 0.5f;
            float headCounterRoll = config?.HeadCounterRoll ?? 0.5f;
            float armCounterbalance = config?.ArmCounterbalance ?? 0.5f;
            float armCounterMaxDeg = config?.ArmCounterMaxDeg ?? 8f;
            float innerKneeBend = config?.InnerKneeBend ?? 0.6f;
            float chestYawIntoTurn = config?.ChestYawIntoTurn ?? 0.3f;
            float pushIntervalMin = config?.PushIntervalMin ?? 5f;
            float pushIntervalMax = config?.PushIntervalMax ?? 7f;
            float pushDuration = config?.PushDuration ?? 0.9f;
            float landingKneeAbsorbDeg = config?.LandingKneeAbsorbDeg ?? 45f;
            float throwDuration = config?.ThrowDuration ?? 0.55f;
            float ridingArmAbductDeg = config?.RidingArmAbductDeg ?? 12f;
            float ridingElbowDeg = config?.RidingElbowDeg ?? 15f;
            float ridingHipFlexDeg = config?.RidingHipFlexDeg ?? 20f;
            float jumpHipFlexDeg = config?.JumpHipFlexDeg ?? 40f;
            float jumpKneeExtraDeg = config?.JumpKneeExtraDeg ?? 45f;
            float jumpArmAbductDeg = config?.JumpArmAbductDeg ?? 25f;
            float jumpElbowDeg = config?.JumpElbowDeg ?? 25f;
            float crouchHipFlexDeg = config?.CrouchHipFlexDeg ?? 65f;
            float crouchKneeExtraDeg = config?.CrouchKneeExtraDeg ?? 70f;
            float crouchSpineDeg = config?.CrouchSpineDeg ?? 12f;
            float crouchChestDeg = config?.CrouchChestDeg ?? 18f;
            float crouchArmForwardDeg = config?.CrouchArmForwardDeg ?? 25f;
            float poseBlendInTime = config?.PoseBlendInTime ?? 0.08f;
            float poseBlendOutTime = config?.PoseBlendOutTime ?? 0.12f;
            float kneeMaxDeg = config?.KneeMaxDeg ?? 140f;
            float hipFlexMaxDeg = config?.HipFlexMaxDeg ?? 120f;
            float elbowMaxDeg = config?.ElbowMaxDeg ?? 145f;
            float lateralAccelClamp = config?.LateralAccelClamp ?? 40f;
            float rootCorrectionMaxM = config?.RootCorrectionMaxM ?? 0.6f;

            // Calculate lateral velocity and acceleration (corrected formula)
            float currentX = transform.position.x;
            float vRaw = (currentX - _prevX) / dt;
            
            // Smooth velocity with τ = 0.06s
            float smoothingFactorV = 1f - Mathf.Exp(-dt / 0.06f);
            float vSmoothed = Mathf.Lerp(_smoothedLateralVelocity, vRaw, smoothingFactorV);
            
            // Calculate acceleration and clamp
            float aRaw = (vSmoothed - _smoothedLateralVelocity) / dt;
            aRaw = Mathf.Clamp(aRaw, -lateralAccelClamp, lateralAccelClamp);
            
            // Smooth acceleration with τ = 0.10s
            float smoothingFactorA = 1f - Mathf.Exp(-dt / 0.10f);
            _smoothedLateralAcceleration = Mathf.Lerp(_smoothedLateralAcceleration, aRaw, smoothingFactorA);
            _smoothedLateralVelocity = vSmoothed;
            _prevX = currentX;

            // Calculate target lean angle
            float targetLeanRollDeg = Mathf.Clamp(
                _smoothedLateralVelocity * leanVelocityGain + _smoothedLateralAcceleration * leanAccelGain,
                -leanMaxRollDeg, 
                leanMaxRollDeg
            );
            float targetLeanRollRad = targetLeanRollDeg * Mathf.Deg2Rad;

            // Update spring-damper system (semi-implicit Euler)
            if (dt > 1f / 60f) // Substep for large dt
            {
                int steps = Mathf.CeilToInt(dt * 60f);
                float substepDt = dt / steps;
                for (int i = 0; i < steps; i++)
                {
                    UpdateLeanSpring(targetLeanRollRad, leanFrequencyHz, leanDampingRatio, substepDt);
                }
            }
            else
            {
                UpdateLeanSpring(targetLeanRollRad, leanFrequencyHz, leanDampingRatio, dt);
            }

            // Apply stance offsets
            ApplyStance(ridingArmAbductDeg, ridingElbowDeg, ridingHipFlexDeg);

            // Apply lean offsets
            ApplyLean(_currentLeanRollRad, boardRollFactor, headCounterRoll, armCounterbalance, armCounterMaxDeg, innerKneeBend, chestYawIntoTurn);

            // Update push cycle
            UpdatePushCycle(state, pushIntervalMin, pushIntervalMax, pushDuration, dt);

            // Apply landing absorption
            if (_landingAbsorbActive)
            {
                _landingAbsorbTime += dt;
                float absorbDuration = 0.25f; // Fixed recovery time
                if (_landingAbsorbTime < absorbDuration)
                {
                    float absorbProgress = _landingAbsorbTime / absorbDuration;
                    float kneeAngle = Mathf.Lerp(landingKneeAbsorbDeg, 0f, absorbProgress);
                    ApplyLandingAbsorption(kneeAngle);
                }
                else
                {
                    _landingAbsorbActive = false;
                }
            }

            // Update throw animation
            if (_throwPlaying)
            {
                _throwTime += dt;
                if (_throwTime >= throwDuration)
                {
                    _throwPlaying = false;
                    _throwTime = 0f;
                    _throwReleaseConsumed = false;
                }
                else
                {
                    ApplyThrowAnimation(_throwTime / throwDuration);
                }
            }

            // Update jump/crouch weights
            UpdatePoseWeights(state, poseBlendInTime, poseBlendOutTime, dt);

            // Apply state poses with blending
            ApplyStatePose(state, jumpHipFlexDeg, jumpKneeExtraDeg, jumpArmAbductDeg, jumpElbowDeg,
                          crouchHipFlexDeg, crouchKneeExtraDeg, crouchSpineDeg, crouchChestDeg, crouchArmForwardDeg);

            // Compose final pose with anatomical clamping
            ComposePose(kneeMaxDeg, hipFlexMaxDeg, elbowMaxDeg);

            // Plant feet on board
            PlantFeet(rootCorrectionMaxM);
        }

        private void UpdateLeanSpring(float targetRad, float frequencyHz, float dampingRatio, float dt)
        {
            // Spring constants
            float omega = 2f * Mathf.PI * frequencyHz; // Natural frequency in rad/s
            float k = omega * omega; // Spring constant
            float c = 2f * dampingRatio * omega; // Damping coefficient
            
            // Semi-implicit Euler integration
            float acceleration = k * (targetRad - _currentLeanRollRad) - c * _currentLeanVelocity;
            _currentLeanVelocity += acceleration * dt;
            _currentLeanRollRad += _currentLeanVelocity * dt;
        }

        private void ApplyStance(float ridingArmAbductDeg, float ridingElbowDeg, float ridingHipFlexDeg)
        {
            float hipsYaw = config?.StanceHipsYawDeg ?? 80f;
            float chestYaw = config?.StanceChestYawDeg ?? -35f;
            float headYaw = config?.StanceHeadYawDeg ?? -40f;
            float frontFootAngle = config?.FrontFootAngleDeg ?? 60f;
            float rearFootAngle = config?.RearFootAngleDeg ?? 85f;
            float ridingKnee = config?.RidingKneeDeg ?? 25f;

            // Hips yaw (root rotation for stance)
            if (model.Hips != null)
            {
                _offsetDeg[(int)Bone.Hips] += new Vector3(0f, hipsYaw, 0f);
            }

            // Chest yaw relative to hips
            if (model.Chest != null)
            {
                _offsetDeg[(int)Bone.Chest] += new Vector3(0f, chestYaw, 0f);
            }

            // Head yaw relative to chest
            if (model.Head != null)
            {
                _offsetDeg[(int)Bone.Head] += new Vector3(0f, headYaw, 0f);
            }

            // Foot angles (left foot front in regular stance)
            if (model.FootL != null)
            {
                _offsetDeg[(int)Bone.FootL] += new Vector3(0f, frontFootAngle, 0f);
            }
            if (model.FootR != null)
            {
                _offsetDeg[(int)Bone.FootR] += new Vector3(0f, rearFootAngle, 0f);
            }

            // Knee angles for riding stance
            if (model.ShinL != null)
            {
                _offsetDeg[(int)Bone.ShinL] += new Vector3(ridingKnee, 0f, 0f);
            }
            if (model.ShinR != null)
            {
                _offsetDeg[(int)Bone.ShinR] += new Vector3(ridingKnee, 0f, 0f);
            }

            // Riding arm abduct
            if (model.UpperArmL != null)
            {
                _offsetDeg[(int)Bone.UpperArmL] += new Vector3(0f, 0f, ridingArmAbductDeg);
            }
            if (model.UpperArmR != null)
            {
                _offsetDeg[(int)Bone.UpperArmR] += new Vector3(0f, 0f, -ridingArmAbductDeg);
            }

            // Riding elbow flex
            if (model.ForearmL != null)
            {
                _offsetDeg[(int)Bone.ForearmL] += new Vector3(ridingElbowDeg, 0f, 0f);
            }
            if (model.ForearmR != null)
            {
                _offsetDeg[(int)Bone.ForearmR] += new Vector3(ridingElbowDeg, 0f, 0f);
            }

            // Riding hip flex
            if (model.ThighL != null)
            {
                _offsetDeg[(int)Bone.ThighL] += new Vector3(ridingHipFlexDeg, 0f, 0f);
            }
            if (model.ThighR != null)
            {
                _offsetDeg[(int)Bone.ThighR] += new Vector3(ridingHipFlexDeg, 0f, 0f);
            }
        }

        private void ApplyLean(float leanRollRad, float boardRollFactor, float headCounterRoll, 
                              float armCounterbalance, float armCounterMaxDeg, float innerKneeBend, float chestYawIntoTurn)
        {
            float leanRollDeg = leanRollRad * Mathf.Rad2Deg;
            
            // Apply lean to LeanPivot (roll around world Z axis)
            if (model.LeanPivot != null)
            {
                model.LeanPivot.localRotation = Quaternion.Euler(0f, 0f, leanRollDeg);
            }

            // Apply board roll
            if (_boardTransform != null)
            {
                _boardTransform.localRotation = Quaternion.Euler(0f, 0f, leanRollDeg * boardRollFactor);
            }

            // Apply head counter-roll
            if (model.Head != null)
            {
                _offsetDeg[(int)Bone.Head] += new Vector3(0f, 0f, -leanRollDeg * headCounterRoll);
            }

            // Apply arm counterbalance (clamped, not multiplied)
            float armRoll = Mathf.Clamp(leanRollDeg * armCounterbalance, -armCounterMaxDeg, armCounterMaxDeg);
            if (model.UpperArmL != null)
            {
                _offsetDeg[(int)Bone.UpperArmL] += new Vector3(0f, 0f, -armRoll);
            }
            if (model.UpperArmR != null)
            {
                _offsetDeg[(int)Bone.UpperArmR] += new Vector3(0f, 0f, armRoll);
            }

            // Apply inner knee bend (bend knee on inside of turn)
            if (leanRollDeg != 0f)
            {
                float kneeBend = Mathf.Abs(leanRollDeg) * innerKneeBend;
                if (leanRollDeg > 0f) // Leaning right, bend left knee
                {
                    _offsetDeg[(int)Bone.ShinL] += new Vector3(kneeBend, 0f, 0f);
                }
                else // Leaning left, bend right knee
                {
                    _offsetDeg[(int)Bone.ShinR] += new Vector3(kneeBend, 0f, 0f);
                }
            }

            // Apply chest yaw into turn
            if (model.Chest != null && leanRollDeg != 0f)
            {
                float yawIntoTurn = leanRollDeg * chestYawIntoTurn;
                _offsetDeg[(int)Bone.Chest] += new Vector3(0f, yawIntoTurn, 0f);
            }
        }

        private void UpdatePushCycle(SkateboardState state, float intervalMin, float intervalMax, 
                                    float duration, float dt)
        {
            if (state != SkateboardState.Riding || Mathf.Abs(_currentLeanRollRad) > 4f * Mathf.Deg2Rad)
            {
                _pushTimer = 0f;
                _pushActive = false;
                _pushTime = 0f;
                return;
            }

            if (!_pushActive)
            {
                _pushTimer += dt;
                if (_pushTimer >= Random.Range(intervalMin, intervalMax))
                {
                    _pushActive = true;
                    _pushTime = 0f;
                    _pushTimer = 0f;
                }
            }
            else
            {
                _pushTime += dt;
                if (_pushTime >= duration)
                {
                    _pushActive = false;
                    _pushTime = 0f;
                }
                else
                {
                    ApplyPush(_pushTime / duration);
                }
            }
        }

        private void ApplyPush(float pushProgress)
        {
            // Simple push animation: rear leg extends then returns
            float pushAngle = Mathf.Sin(pushProgress * Mathf.PI) * 60f; // 0 to 60 to 0 degrees
            
            // Rear right leg push
            _offsetDeg[(int)Bone.ThighR] += new Vector3(-pushAngle, 0f, 0f);
            _offsetDeg[(int)Bone.ShinR] += new Vector3(pushAngle * 0.5f, 0f, 0f);
        }

        private void ApplyLandingAbsorption(float kneeAngle)
        {
            _offsetDeg[(int)Bone.ShinL] += new Vector3(kneeAngle, 0f, 0f);
            _offsetDeg[(int)Bone.ShinR] += new Vector3(kneeAngle, 0f, 0f);
        }

        private void ApplyThrowAnimation(float throwProgress)
        {
            // 0-0.25s: reach over shoulder
            // 0.25-0.40s: windup
            // 0.45s: release
            // 0.45-0.55s: recovery
            
            if (throwProgress < 0.25f)
            {
                float reachProgress = throwProgress / 0.25f;
                float shoulderAngle = Mathf.Lerp(0f, 150f, reachProgress);
                float elbowAngle = Mathf.Lerp(0f, 120f, reachProgress);
                float clavicleAngle = Mathf.Lerp(0f, 15f, reachProgress);
                
                _offsetDeg[(int)Bone.UpperArmR] += new Vector3(shoulderAngle, 0f, 0f);
                _offsetDeg[(int)Bone.ForearmR] += new Vector3(elbowAngle, 0f, 0f);
                _offsetDeg[(int)Bone.ClavicleR] += new Vector3(clavicleAngle, 0f, 0f);
            }
            else if (throwProgress < 0.45f)
            {
                float releaseProgress = (throwProgress - 0.25f) / 0.20f;
                // Add lateral swing for throw
                float lateralSwing = Mathf.Lerp(0f, 45f, releaseProgress);
                _offsetDeg[(int)Bone.UpperArmR] += new Vector3(0f, lateralSwing, 0f);
            }
            else
            {
                // Return to neutral (already blended out by weight system)
                // Nothing to add here, offsets will be cleared in next frame
            }
        }

        private void UpdatePoseWeights(SkateboardState state, float blendInTime, float blendOutTime, float dt)
        {
            // Update jump weight
            if (state == SkateboardState.Jumping)
            {
                if (_jumpWeight < 1f)
                {
                    _jumpWeight += dt / blendInTime;
                    if (_jumpWeight > 1f) _jumpWeight = 1f;
                }
                
                // Update jump phase for tuck animation
                float jumpDuration = motor != null && motor.JumpDuration > 0f ? motor.JumpDuration : 0.716f;
                _jumpPhase += dt / jumpDuration;
                if (_jumpPhase > 1f) _jumpPhase = 1f;
            }
            else
            {
                if (_jumpWeight > 0f)
                {
                    _jumpWeight -= dt / blendOutTime;
                    if (_jumpWeight < 0f) _jumpWeight = 0f;
                }
                _jumpPhase = 0f;
            }

            // Update crouch weight
            if (state == SkateboardState.Crouching)
            {
                if (_crouchWeight < 1f)
                {
                    _crouchWeight += dt / blendInTime;
                    if (_crouchWeight > 1f) _crouchWeight = 1f;
                }
            }
            else
            {
                if (_crouchWeight > 0f)
                {
                    _crouchWeight -= dt / blendOutTime;
                    if (_crouchWeight < 0f) _crouchWeight = 0f;
                }
            }
        }

        private void ApplyStatePose(SkateboardState state, float jumpHipFlexDeg, float jumpKneeExtraDeg, float jumpArmAbductDeg, float jumpElbowDeg,
                                   float crouchHipFlexDeg, float crouchKneeExtraDeg, float crouchSpineDeg, float crouchChestDeg, float crouchArmForwardDeg)
        {
            if (state == SkateboardState.Jumping && _jumpWeight > 0f)
            {
                // Apply jump pose with weight and tuck modulation
                float tuckScale = Mathf.Sin(_jumpPhase * Mathf.PI);
                float hipFlex = jumpHipFlexDeg * _jumpWeight * tuckScale;
                float kneeExtra = jumpKneeExtraDeg * _jumpWeight * tuckScale;
                float armAbduct = jumpArmAbductDeg * _jumpWeight;
                float elbow = jumpElbowDeg * _jumpWeight;
                
                _offsetDeg[(int)Bone.ThighL] += new Vector3(-hipFlex, 0f, 0f);
                _offsetDeg[(int)Bone.ThighR] += new Vector3(-hipFlex, 0f, 0f);
                _offsetDeg[(int)Bone.ShinL] += new Vector3(kneeExtra, 0f, 0f);
                _offsetDeg[(int)Bone.ShinR] += new Vector3(kneeExtra, 0f, 0f);
                _offsetDeg[(int)Bone.UpperArmL] += new Vector3(0f, 0f, armAbduct);
                _offsetDeg[(int)Bone.UpperArmR] += new Vector3(0f, 0f, -armAbduct);
                _offsetDeg[(int)Bone.ForearmL] += new Vector3(elbow, 0f, 0f);
                _offsetDeg[(int)Bone.ForearmR] += new Vector3(elbow, 0f, 0f);
            }
            else if (state == SkateboardState.Crouching && _crouchWeight > 0f)
            {
                // Apply crouch pose with weight
                float hipFlex = crouchHipFlexDeg * _crouchWeight;
                float kneeExtra = crouchKneeExtraDeg * _crouchWeight;
                float spine = crouchSpineDeg * _crouchWeight;
                float chest = crouchChestDeg * _crouchWeight;
                float armForward = crouchArmForwardDeg * _crouchWeight;
                
                _offsetDeg[(int)Bone.ThighL] += new Vector3(-hipFlex, 0f, 0f);
                _offsetDeg[(int)Bone.ThighR] += new Vector3(-hipFlex, 0f, 0f);
                _offsetDeg[(int)Bone.ShinL] += new Vector3(kneeExtra, 0f, 0f);
                _offsetDeg[(int)Bone.ShinR] += new Vector3(kneeExtra, 0f, 0f);
                _offsetDeg[(int)Bone.Spine] += new Vector3(spine, 0f, 0f);
                _offsetDeg[(int)Bone.Chest] += new Vector3(chest, 0f, 0f);
                _offsetDeg[(int)Bone.UpperArmL] += new Vector3(armForward, 0f, 0f);
                _offsetDeg[(int)Bone.UpperArmR] += new Vector3(armForward, 0f, 0f);
            }
        }

        private void ComposePose(float kneeMaxDeg, float hipFlexMaxDeg, float elbowMaxDeg)
        {
            for (int i = 0; i < (int)Bone.Count; i++)
            {
                if (_bones[i] == null) continue;

                Vector3 clampedOffset = _offsetDeg[i];

                // Apply anatomical clamping
                switch ((Bone)i)
                {
                    case Bone.ShinL:
                    case Bone.ShinR:
                        clampedOffset.x = Mathf.Clamp(clampedOffset.x, 0f, kneeMaxDeg);
                        break;
                    case Bone.ThighL:
                    case Bone.ThighR:
                        clampedOffset.x = Mathf.Clamp(clampedOffset.x, -30f, hipFlexMaxDeg);
                        break;
                    case Bone.ForearmL:
                    case Bone.ForearmR:
                        clampedOffset.x = Mathf.Clamp(clampedOffset.x, 0f, elbowMaxDeg);
                        break;
                }

                // Apply rotation: base * Euler(offset)
                _bones[i].localRotation = _baseRot[i] * Quaternion.Euler(clampedOffset);
            }
        }

        private void PlantFeet(float rootCorrectionMaxM)
        {
            if (model.FootL == null || model.FootR == null || motor == null || model.Root == null)
            {
                return;
            }

            // Calculate applied offset from previous frame
            float appliedOffset = model.Root.localPosition.y - _rootRestLocalPos.y;
            
            // Calculate sole height: during pushing, use only front foot (FootL)
            float soleY;
            if (_pushActive)
            {
                // When pushing, use only front foot
                soleY = model.FootL.position.y - model.SoleDepth;
            }
            else
            {
                // Otherwise use average of both feet
                soleY = (model.FootL.position.y + model.FootR.position.y) * 0.5f - model.SoleDepth;
            }
            
            float boardY = transform.position.y + motor.BoardTopLocalY;

            // Calculate world correction and convert to parent space of Root
            float correctionWorld = boardY - soleY;
            
            // Convert correction to local space of Root's parent
            Transform rootParent = model.Root.parent;
            Vector3 correctionLocalVec = rootParent != null 
                ? rootParent.InverseTransformVector(new Vector3(0f, correctionWorld, 0f))
                : new Vector3(0f, correctionWorld, 0f);
            float correctionLocal = correctionLocalVec.y;

            // Calculate new offset with clamping
            float newOffset = Mathf.Clamp(appliedOffset + correctionLocal, -rootCorrectionMaxM, rootCorrectionMaxM);
            
            // Apply correction to root local position
            Vector3 rootPos = _rootRestLocalPos;
            rootPos.y += newOffset;
            model.Root.localPosition = rootPos;
        }

        /// <summary>
        /// Triggers throw animation on right arm.
        /// </summary>
        public void PlayThrow()
        {
            _throwPlaying = true;
            _throwTime = 0f;
            _throwReleaseConsumed = false;
        }

        /// <summary>
        /// Checks if throw animation is currently playing.
        /// </summary>
        public bool IsThrowPlaying => _throwPlaying;

        /// <summary>
        /// Returns true if we're at the release frame of throw animation.
        /// Based on same flag as ConsumeThrowRelease.
        /// </summary>
        public bool IsThrowReleaseFrame()
        {
            if (!_throwPlaying) return false;
            float throwProgress = _throwTime / (config?.ThrowDuration ?? 0.55f);
            return throwProgress >= 0.45f && !_throwReleaseConsumed;
        }

        /// <summary>
        /// Consumes throw release flag once per throw.
        /// Returns true once when progress ≥ 0.45, false otherwise.
        /// </summary>
        public bool ConsumeThrowRelease()
        {
            if (!_throwPlaying) return false;
            float throwProgress = _throwTime / (config?.ThrowDuration ?? 0.55f);
            if (throwProgress >= 0.45f && !_throwReleaseConsumed)
            {
                _throwReleaseConsumed = true;
                return true;
            }
            return false;
        }
    }
}