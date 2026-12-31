using UnityEngine.Serialization;
using UnityEngine;

// References to character "bones". CharacterBuilder fills these fields,
// and RunnerAnimation uses them to apply poses each frame.
// This is the extension point: new elements (e.g., hands, hood) are added
// here and in the builder, without changes to animation logic.
public class CharacterModel
{
    [FormerlySerializedAs("Korzen")] public Transform Root; // character pelvis (vertical movement - bob)

    [FormerlySerializedAs("Tors")] public Transform Torso;   // chest
    [FormerlySerializedAs("Glowa")] public Transform Head;    // neck/head

    [FormerlySerializedAs("UdoL")] public Transform ThighL;
    [FormerlySerializedAs("UdoP")] public Transform ThighR;
    [FormerlySerializedAs("PodudzieL")] public Transform ShinL;
    [FormerlySerializedAs("PodudzieP")] public Transform ShinR;
    [FormerlySerializedAs("StopaL")] public Transform FootL;
    [FormerlySerializedAs("StopaP")] public Transform FootR;

    [FormerlySerializedAs("RamieL")] public Transform UpperArmL;
    [FormerlySerializedAs("RamieP")] public Transform UpperArmR;
    [FormerlySerializedAs("PrzedramieL")] public Transform ForearmL;
    [FormerlySerializedAs("PrzedramieP")] public Transform ForearmR;

    public Transform LeanPivot;
    public Transform Hips;
    public Transform Spine;
    public Transform Chest;
    public Transform Neck;
    public Transform ClavicleL;
    public Transform ClavicleR;
    public Transform HandL;
    public Transform HandR;
    public Transform ToeL;
    public Transform ToeR;
    public float SoleDepth = 0.085f;

    public static readonly string[] BoneNames = new string[]
    {
        "LeanPivot",
        "Root",
        "Hips",
        "Spine",
        "Chest",
        "Neck",
        "Head",
        "ClavicleL",
        "UpperArmL",
        "ForearmL",
        "HandL",
        "ToeL",
        "ThighL",
        "ShinL",
        "FootL",
        "ClavicleR",
        "UpperArmR",
        "ForearmR",
        "HandR",
        "ToeR",
        "ThighR",
        "ShinR",
        "FootR"
    };
}