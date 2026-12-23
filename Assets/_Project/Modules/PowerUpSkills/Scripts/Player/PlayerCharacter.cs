using UnityEngine.Serialization;
using UnityEngine;

// Assembles visual player character: hides original capsule, builds human skeleton
// (CharacterBuilder) and attaches run animation (RunnerAnimation).
// The rest of the game (PlayerMovement, lives, stones) continues to work on the same
// "Player" object - the character is only a visual layer.
public class PlayerCharacter : MonoBehaviour
{
    [FormerlySerializedAs("ukryjKapsule")] public bool hideCapsule = true;

    private CharacterModel model;
    private RunnerAnimation animation;

    void Start()
    {
        Renderer[] oldRenderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in oldRenderers)
        {
            if (renderer.transform == transform)
            {
                renderer.enabled = !hideCapsule;
            }
        }

        model = CharacterBuilder.Build(transform);

        animation = gameObject.AddComponent<RunnerAnimation>();
        animation.SetModel(model);
    }

    // Access for future, more complex behaviors (jump, turn...)
    public CharacterModel GetModel()
    {
        return model;
    }

    public RunnerAnimation GetAnimation()
    {
        return animation;
    }
}