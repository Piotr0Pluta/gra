using UnityEngine;

// Builder of human visual character from rounded capsules:
// limbs with capsules, hands and head with spheres, torso as capsule,
// foot as capsule laid along foot length.
// Each bone has its own hinge (joint) object at rotation point,
// and the body is shifted by half of the segment length, so
// the joint rotation looks like a real limb movement.
// Colors match clothing: shirt, shorts, boots, skin tone, hair.
public static class CharacterBuilder
{
    // Character clothing palette
    private static readonly Color ColorShirt = new Color(0.16f, 0.50f, 0.90f);
    private static readonly Color ColorShorts = new Color(0.95f, 0.55f, 0.12f);
    private static readonly Color ColorBoots = new Color(0.13f, 0.13f, 0.16f);
    private static readonly Color ColorSkin = new Color(0.87f, 0.67f, 0.52f);
    private static readonly Color ColorHair = new Color(0.20f, 0.14f, 0.10f);

    public static CharacterModel Build(Transform parent)
    {
        Material shirt = CreateMaterial("MatShirt", ColorShirt);
        Material shorts = CreateMaterial("MatShorts", ColorShorts);
        Material boots = CreateMaterial("MatBoots", ColorBoots);
        Material skin = CreateMaterial("MatSkin", ColorSkin);
        Material hair = CreateMaterial("MatHair", ColorHair);

        // Character root: pelvis about 15cm below character center,
        // so the foot reaches the road surface.
        Transform root = Joint("Root", parent, new Vector3(0f, -0.15f, 0f));

        // Torso: rounded pelvis (shorts) + chest capsule
        Capsule(root, "Pelvis", new Vector3(0f, -0.02f, 0f), 0.16f, 0.20f, shorts);
        Transform torso = Joint("Torso", root, new Vector3(0f, 0.08f, 0f));
        Capsule(torso, "Chest", new Vector3(0f, 0.24f, 0.01f), 0.17f, 0.46f, shirt);

        // Head on neck: sphere with hair cap
        Transform head = Joint("Head", torso, new Vector3(0f, 0.52f, 0f));
        Sphere(head, "Skull", new Vector3(0f, 0.10f, 0.01f), 0.115f, skin);
        Sphere(head, "Hair", new Vector3(0f, 0.175f, -0.015f), 0.105f, hair);
        Capsule(head, "Neck", new Vector3(0f, -0.02f, 0f), 0.05f, 0.08f, skin);

        CharacterModel model = new CharacterModel();
        model.Root = root;
        model.Torso = torso;
        model.Head = head;

        model.ThighL = CreateLeg(root, "L", 0.11f, shorts, skin, boots, out model.ShinL, out model.FootL);
        model.ThighR = CreateLeg(root, "R", -0.11f, shorts, skin, boots, out model.ShinR, out model.FootR);

        model.UpperArmL = CreateArm(torso, "L", 0.23f, shirt, skin, out model.ForearmL);
        model.UpperArmR = CreateArm(torso, "R", -0.23f, shirt, skin, out model.ForearmR);

        return model;
    }

    private static Transform CreateLeg(
        Transform root,
        string side,
        float offsetX,
        Material shorts,
        Material skin,
        Material boot,
        out Transform shin,
        out Transform foot)
    {
        // Thigh in shorts at top, transitions to skin-colored shin
        Transform hipJoint = Joint("Thigh" + side, root, new Vector3(offsetX, -0.10f, 0f));
        Capsule(hipJoint, "ThighBody" + side, new Vector3(0f, -0.22f, 0f), 0.075f, 0.44f, shorts);
        Capsule(hipJoint, "ThighSkin" + side, new Vector3(0f, -0.40f, 0f), 0.068f, 0.14f, skin);

        Transform kneeJoint = Joint("Shin" + side, hipJoint, new Vector3(0f, -0.44f, 0f));
        Capsule(kneeJoint, "ShinBody" + side, new Vector3(0f, -0.21f, 0f), 0.062f, 0.42f, skin);

        Transform footJoint = Joint("Foot" + side, kneeJoint, new Vector3(0f, -0.42f, 0f));
        CapsuleAlongZ(footJoint, "BootBody" + side, new Vector3(0f, -0.045f, 0.055f), 0.062f, 0.27f, boot);

        shin = kneeJoint;
        foot = footJoint;
        return hipJoint;
    }

    private static Transform CreateArm(
        Transform torso,
        string side,
        float offsetX,
        Material sleeve,
        Material skin,
        out Transform forearm)
    {
        // Arm in shirt sleeve, forearm and hand in skin tone
        Transform shoulderJoint = Joint("UpperArm" + side, torso, new Vector3(offsetX, 0.46f, 0f));
        Capsule(shoulderJoint, "UpperArmBody" + side, new Vector3(0f, -0.16f, 0f), 0.058f, 0.32f, sleeve);

        Transform elbowJoint = Joint("Forearm" + side, shoulderJoint, new Vector3(0f, -0.32f, 0f));
        Capsule(elbowJoint, "ForearmBody" + side, new Vector3(0f, -0.15f, 0f), 0.050f, 0.30f, skin);
        Sphere(elbowJoint, "Hand" + side, new Vector3(0f, -0.32f, 0f), 0.055f, skin);

        forearm = elbowJoint;
        return shoulderJoint;
    }

    private static Transform Joint(string name, Transform parent, Vector3 localPosition)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        return go.transform;
    }

    // Capsule vertical: radius r, segment length L (including caps),
    // center at given point relative to joint.
    private static void Capsule(Transform joint, string name, Vector3 center, float radius, float length, Material material)
    {
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = name;
        Destruction.DestroyObject(body.GetComponent<Collider>());
        body.transform.SetParent(joint, false);
        body.transform.localPosition = center;
        body.transform.localRotation = Quaternion.identity;
        body.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);
        body.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    // Capsule laid along Z axis (foot/forefoot)
    private static void CapsuleAlongZ(Transform joint, string name, Vector3 center, float radius, float length, Material material)
    {
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = name;
        Destruction.DestroyObject(body.GetComponent<Collider>());
        body.transform.SetParent(joint, false);
        body.transform.localPosition = center;
        body.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        body.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);
        body.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static void Sphere(Transform joint, string name, Vector3 center, float radius, Material material)
    {
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.name = name;
        Destruction.DestroyObject(body.GetComponent<Collider>());
        body.transform.SetParent(joint, false);
        body.transform.localPosition = center;
        body.transform.localRotation = Quaternion.identity;
        body.transform.localScale = Vector3.one * (radius * 2f);
        body.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static Material CreateMaterial(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material material = new Material(shader);
        material.name = name;
        material.SetColor("_BaseColor", color);
        material.SetColor("_Color", color);
        return material;
    }
}
