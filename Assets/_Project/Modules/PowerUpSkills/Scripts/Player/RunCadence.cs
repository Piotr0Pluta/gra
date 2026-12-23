using UnityEngine;

// Pure run rhythm math: from cycle phase (0..1) come joint angles,
// torso leans and hip lifts. No MonoBehaviour and no scene object
// references, so every function can be unit tested
// in Assets/Tests. New, more complex movement patterns
// (jump, turn, lean) are appended as additional functions in this file.
public static class RunCadence
{
    public const float DefaultFrequency = 1.6f;   // full cycles per second
    public const float DefaultThighAmplitude = 50f;     // degrees
    public const float DefaultArmAmplitude = 35f;  // degrees
    public const float HalfCycleOffset = 0.5f;    // left/right body sides

    public static float NormalizePhase(float phase)
    {
        return phase - Mathf.Floor(phase);
    }

    // Positive angle = forward foot step. Left and right sides work
    // with offset by half cycle (see HalfCycleOffset).
    public static float ThighAngle(float phase, float amplitudeDegrees)
    {
        float amplitude = Mathf.Clamp(amplitudeDegrees, 5f, 70f);
        float f = NormalizePhase(phase);
        return amplitude * Mathf.Sin(2f * Mathf.PI * f);
    }

    // Knee bends only in one direction (backward), never forward.
    public static float KneeAngle(float phase)
    {
        float f = NormalizePhase(phase);
        float straightToBend = Mathf.Max(0f, -Mathf.Sin(2f * Mathf.PI * f));
        return 15f + 65f * straightToBend;
    }

    // Arm on same side works in counter-phase to its thigh.
    public static float ArmAngle(float phase, float amplitudeDegrees)
    {
        float amplitude = Mathf.Clamp(amplitudeDegrees, 5f, 60f);
        return -ThighAngle(phase, amplitude);
    }

    // Running forearm is always at least slightly bent.
    public static float ForearmAngle(float phase)
    {
        float f = NormalizePhase(phase);
        return 60f + 30f * Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * f));
    }

    // Subtle side-to-side torso lean, two leans per cycle.
    public static float TorsoLean(float phase)
    {
        float f = NormalizePhase(phase);
        return 5f * Mathf.Sin(4f * Mathf.PI * f);
    }

    // Vertical "hip bob" (meters), also twice per cycle.
    public static float HipLift(float phase)
    {
        float f = NormalizePhase(phase);
        return 0.05f * Mathf.Cos(4f * Mathf.PI * f);
    }
}
