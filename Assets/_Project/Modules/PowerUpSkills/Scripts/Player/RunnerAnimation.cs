using UnityEngine;
using UnityEngine.Serialization;

// Applies pose to character skeleton based on run rhythm.
// Each frame advances the cycle phase and sets local joint rotations,
// so left/right body sides work in counter-phase, arms in counter-phase
// to legs, and torso/head stabilize the silhouette.
public class RunnerAnimation : MonoBehaviour
{
    [FormerlySerializedAs("czestotliwosc")] public float frequency = RunCadence.DefaultFrequency;
    [FormerlySerializedAs("amplitudaUda")] public float thighAmplitude = RunCadence.DefaultThighAmplitude;
    [FormerlySerializedAs("amplitudaRamion")] public float armAmplitude = RunCadence.DefaultArmAmplitude;
    [FormerlySerializedAs("pochylenieTuluvia")]
    public float torsoLean = 8f;

    private CharacterModel model;
    private float phase;
    private float baseHipLift;

    public void SetModel(CharacterModel characterModel)
    {
        model = characterModel;
        if (model != null && model.Root != null)
        {
            baseHipLift = model.Root.localPosition.y;
        }
    }

    void Update()
    {
        if (model == null)
        {
            return;
        }

        phase += Time.deltaTime * frequency;

        float phaseR = phase;
        float phaseL = phase + RunCadence.HalfCycleOffset;

        // Legs: thigh bends forward and backward, knee only backward
        SetAngleX(model.ThighR, RunCadence.ThighAngle(phaseR, thighAmplitude));
        SetAngleX(model.ShinR, -RunCadence.KneeAngle(phaseR));
        SetAngleX(model.FootR, Mathf.Clamp(RunCadence.KneeAngle(phaseR) * 0.25f, 0f, 25f));

        SetAngleX(model.ThighL, RunCadence.ThighAngle(phaseL, thighAmplitude));
        SetAngleX(model.ShinL, -RunCadence.KneeAngle(phaseL));
        SetAngleX(model.FootL, Mathf.Clamp(RunCadence.KneeAngle(phaseL) * 0.25f, 0f, 25f));

        // Arms in counter-phase to legs on same side
        SetAngleX(model.UpperArmR, RunCadence.ArmAngle(phaseR, armAmplitude));
        SetAngleX(model.ForearmR, RunCadence.ForearmAngle(phaseR));

        SetAngleX(model.UpperArmL, RunCadence.ArmAngle(phaseL, armAmplitude));
        SetAngleX(model.ForearmL, RunCadence.ForearmAngle(phaseL));

        // Torso tilted forward, with subtle side-to-side sway;
        // head slightly compensates to keep vision stable
        model.Torso.localRotation = Quaternion.Euler(
            torsoLean,
            0f,
            RunCadence.TorsoLean(phase));
        model.Head.localRotation = Quaternion.Euler(
            -torsoLean * 0.6f,
            0f,
            -RunCadence.TorsoLean(phase) * 0.5f);

        // Vertical hip rhythm (bob)
        model.Root.localPosition = new Vector3(
            model.Root.localPosition.x,
            baseHipLift + RunCadence.HipLift(phase),
            model.Root.localPosition.z);
    }

    private static void SetAngleX(Transform joint, float angleDegrees)
    {
        if (joint == null)
        {
            return;
        }

        joint.localRotation = Quaternion.Euler(angleDegrees, 0f, 0f);
    }
}