using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Animates character model for skateboard states: stance, jump (tuck), crouch.
    /// Reads SkateboardMotor.State and applies poses to CharacterModel bones.
    /// Zero GC Alloc: no allocations in Update.
    /// </summary>
    public class SkaterAnimation : MonoBehaviour
    {
        [SerializeField]
        private SkateboardMotor motor;

        [SerializeField]
        private CharacterModel model;

        // Distance from the foot joint to the boot sole (CharacterBuilder)
        private const float SoleDepth = 0.107f;

        // Called right after AddComponent: references are not available yet in Awake.
        public void Initialize(SkateboardMotor skateboardMotor, CharacterModel characterModel)
        {
            motor = skateboardMotor;
            model = characterModel;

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

        }

        public void Update()
        {
            if (model == null || motor == null || model.Root == null)
            {
                return;
            }

            SkateboardState state = motor.State;

            if (state == SkateboardState.Riding)
            {
                ApplyPose(1f, 8f, 0f, 0f);
            }
            else if (state == SkateboardState.Jumping)
            {
                ApplyPose(1f, 30f, -60f, 90f);
            }
            else
            {
                ApplyPose(0.6f, 25f, -80f, 110f);
            }

            PlantFeet();
        }

        private void ApplyPose(float scaleY, float lean, float thigh, float shin)
        {
            model.Root.localScale = new Vector3(1f, scaleY, 1f);

            Rotate(model.Torso, lean);
            Rotate(model.Head, -lean * 0.5f);
            Rotate(model.ThighL, thigh);
            Rotate(model.ThighR, thigh);
            Rotate(model.ShinL, shin);
            Rotate(model.ShinR, shin);
            // Keep boots flat
            Rotate(model.FootL, -(thigh + shin));
            Rotate(model.FootR, -(thigh + shin));
        }

        private static void Rotate(Transform bone, float angleX)
        {
            if (bone != null)
            {
                bone.localRotation = Quaternion.Euler(angleX, 0f, 0f);
            }
        }

        private void PlantFeet()
        {
            if (model.FootL == null || model.FootR == null)
            {
                return;
            }

            float soleY = Mathf.Min(model.FootL.position.y, model.FootR.position.y)
                - SoleDepth * model.Root.localScale.y;
            float boardY = transform.position.y + motor.BoardTopLocalY;

            Vector3 position = model.Root.position;
            position.y += boardY - soleY;
            model.Root.position = position;
        }
    }
}