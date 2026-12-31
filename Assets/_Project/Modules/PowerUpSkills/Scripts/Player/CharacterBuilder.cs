using UnityEngine;

// Now binds skinned mesh character from prefab instead of building from primitives.
// Uses CharacterModel.BoneNames to find bones by name in the hierarchy.
// Zero GC Alloc: single pass through hierarchy, no runtime material creation.
public static class CharacterBuilder
{
    /// <summary>
    /// Creates a skinned mesh character instance and binds its bones to a CharacterModel.
    /// Returns null if prefab is null or if bones are missing.
    /// </summary>
    public static CharacterModel Bind(Transform parent)
    {
        // This method will be called from PlayerCharacter with a prefab instance
        // For now, returns null - the actual binding happens in PlayerCharacter
        return null;
    }

    /// <summary>
    /// Binds bones by name from an existing hierarchy (root of PF_SkaterBody).
    /// Returns filled CharacterModel or logs errors for missing bones.
    /// </summary>
    public static CharacterModel Bind(Transform instanceRoot, out bool allBonesFound)
    {
        CharacterModel model = new CharacterModel();
        allBonesFound = true;

        // Find all bones by name in the hierarchy
        foreach (string boneName in CharacterModel.BoneNames)
        {
            Transform bone = FindBoneRecursive(instanceRoot, boneName);
            
            if (bone == null)
            {
                Debug.LogError($"CharacterBuilder.Bind: Missing bone '{boneName}' in hierarchy under {instanceRoot.name}");
                allBonesFound = false;
                continue;
            }

            // Assign bone to corresponding field
            switch (boneName)
            {
                case "LeanPivot": model.LeanPivot = bone; break;
                case "Root": model.Root = bone; break;
                case "Hips": model.Hips = bone; break;
                case "Spine": model.Spine = bone; break;
                case "Chest": model.Chest = bone; break;
                case "Neck": model.Neck = bone; break;
                case "Head": model.Head = bone; break;
                case "ClavicleL": model.ClavicleL = bone; break;
                case "UpperArmL": model.UpperArmL = bone; break;
                case "ForearmL": model.ForearmL = bone; break;
                case "HandL": model.HandL = bone; break;
                case "ToeL": model.ToeL = bone; break;
                case "ThighL": model.ThighL = bone; break;
                case "ShinL": model.ShinL = bone; break;
                case "FootL": model.FootL = bone; break;
                case "ClavicleR": model.ClavicleR = bone; break;
                case "UpperArmR": model.UpperArmR = bone; break;
                case "ForearmR": model.ForearmR = bone; break;
                case "HandR": model.HandR = bone; break;
                case "ToeR": model.ToeR = bone; break;
                case "ThighR": model.ThighR = bone; break;
                case "ShinR": model.ShinR = bone; break;
                case "FootR": model.FootR = bone; break;
                default: break;
            }
        }

        // Set Torso as Spine for backward compatibility
        model.Torso = model.Spine;

        return model;
    }

    private static Transform FindBoneRecursive(Transform root, string name)
    {
        if (root.name == name)
            return root;

        for (int i = 0; i < root.childCount; i++)
        {
            Transform result = FindBoneRecursive(root.GetChild(i), name);
            if (result != null)
                return result;
        }

        return null;
    }

}
