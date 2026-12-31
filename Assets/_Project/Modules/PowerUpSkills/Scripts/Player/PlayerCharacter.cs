using UnityEngine;
using UnityEngine.Serialization;
using Game.Player;
using Game.Bonuses;
using Game.Data;
using Game.Progression;
using Game.Appearance;

// Assembles visual player character: hides original capsule, binds skinned mesh skeleton
// from PF_SkaterBody prefab to CharacterModel.
// The rest of the game (PlayerMovement, lives, stones) continues to work on the same
// "Player" object - the character is only a visual layer.
public class PlayerCharacter : MonoBehaviour
{
    [FormerlySerializedAs("ukryjKapsule")] public bool hideCapsule = true;

    [SerializeField]
    private GameObject skaterBodyPrefab;

    [SerializeField]
    private GameObject backpackPrefab;

    [SerializeField]
    private HatProjectile hatProjectilePrefab;

    [SerializeField]
    private HatThrowConfig hatThrowConfig;

    [SerializeField]
    private SkaterAnimationConfig skaterAnimationConfig;

    [SerializeField]
    private SkaterLoadoutView loadoutView;

    [SerializeField]
    private MeshFilter boardFilter;

    [SerializeField]
    private MeshRenderer boardRenderer;

    private CharacterModel model;
    private SkaterAnimation animation;
    private BackpackView backpack;
    private HatThrower hatThrower;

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

        // Cache SkateboardMotor before using it
        SkateboardMotor motor = GetComponent<SkateboardMotor>();

        GameObject bodyInstance = null;

        // Create skater body from prefab
        if (skaterBodyPrefab != null)
        {
            bodyInstance = Instantiate(skaterBodyPrefab, transform);
            if (motor != null)
            {
                bodyInstance.transform.localPosition = new Vector3(0f, motor.BoardTopLocalY, 0f);
            }
            else
            {
                bodyInstance.transform.localPosition = Vector3.zero;
                Debug.LogError("PlayerCharacter: SkateboardMotor not found. Using fallback position.");
            }
            bodyInstance.transform.localRotation = Quaternion.identity;
            
            // Bind bones to model
            bool allBonesFound;
            model = CharacterBuilder.Bind(bodyInstance.transform, out allBonesFound);
            
            if (!allBonesFound || model == null)
            {
                Debug.LogError("PlayerCharacter: Failed to bind skater body bones. Animation may not work correctly.");
            }

            // Try to get SkaterLoadoutView from instantiated body if not assigned
            if (loadoutView == null)
            {
                loadoutView = bodyInstance.GetComponentInChildren<SkaterLoadoutView>(true);
            }
        }
        else
        {
            Debug.LogError("PlayerCharacter: Missing skaterBodyPrefab reference.");
            model = new CharacterModel(); // Fallback empty model
        }

        animation = gameObject.AddComponent<SkaterAnimation>();
        animation.Initialize(GetComponent<SkateboardMotor>(), model, skaterAnimationConfig);

        // Attach backpack to Chest (new bone) or fallback to Torso
        Transform backpackParent = model.Chest != null ? model.Chest : model.Torso;
        if (backpackPrefab != null && backpackParent != null)
        {
            if (bodyInstance != null)
            {
                backpack = bodyInstance.GetComponentInChildren<BackpackView>(true);
                if (backpack == null)
                {
                    // Fallback: instantiate manually with correct pose
                    GameObject backpackGO = Instantiate(backpackPrefab, backpackParent, false);
                    backpackGO.transform.localPosition = new Vector3(0f, -0.20f, -0.148f);
                    backpackGO.transform.localRotation = Quaternion.identity;
                    backpack = backpackGO.GetComponent<BackpackView>();
                }
            }
            else
            {
                // Fallback when bodyInstance is null
                GameObject backpackGO = Instantiate(backpackPrefab, backpackParent, false);
                backpackGO.transform.localPosition = new Vector3(0f, -0.20f, -0.148f);
                backpackGO.transform.localRotation = Quaternion.identity;
                backpack = backpackGO.GetComponent<BackpackView>();
            }
        }

        // Add HatThrower component and configure it
        hatThrower = gameObject.AddComponent<HatThrower>();
        hatThrower.Initialize(hatProjectilePrefab, backpack, animation, hatThrowConfig);

        // Apply loadout (called once at start)
        ApplyLoadout();
    }

    /// <summary>
    /// Resolves and applies equipment loadout to character appearance and movement.
    /// Called once at game start.
    /// </summary>
    private void ApplyLoadout()
    {
        // Resolve loadout selection
        LoadoutSelection selection = new LoadoutSelection();
        LoadoutResolver.Resolve(PlayerProfile.Data, PlayerProfile.Catalog, ref selection);

        // Apply visual appearance
        if (loadoutView != null)
        {
            if (boardFilter != null && boardRenderer != null)
            {
                loadoutView.SetBoardTarget(boardFilter, boardRenderer);
            }

            loadoutView.Apply(in selection);
        }

        // Apply modifiers to movement (PlayerMovement combines with PlayerStats)
        PlayerMovement playerMovement = GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            LoadoutModifiers modifiers = LoadoutResolver.ComputeModifiers(in selection);
            playerMovement.ApplyLoadoutModifiers(in modifiers);

            // Debug log for verification
            Debug.Log($"[PlayerCharacter] Loadout applied: Speed={modifiers.Speed:F3}, Jump={modifiers.Jump:F3}, Crouch={modifiers.CrouchDuration:F3}, Steer={modifiers.Steer:F3}");
        }
    }

    // Access for future, more complex behaviors (jump, turn...)
    public CharacterModel GetModel()
    {
        return model;
    }

    public SkaterAnimation GetAnimation()
    {
        return animation;
    }

    public BackpackView GetBackpack()
    {
        return backpack;
    }

    public HatThrower GetHatThrower()
    {
        return hatThrower;
    }

    public SkaterLoadoutView GetLoadoutView()
    {
        return loadoutView;
    }
}
