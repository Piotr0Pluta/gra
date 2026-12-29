using UnityEngine;
using Game.Progression;

// Current player bonus state: pistol ammunition and remaining time
// for life protection and track slowdown. Contains all effects
// from collected bonuses, which are read by shooting, stone spawner
// and HUD icons.
public class BonusState : MonoBehaviour
{
    public int Ammo { get; private set; }
    public float RemainingProtectionTime { get; private set; }
    public float RemainingSlowdownTime { get; private set; }
    public float MaxProtectionTime { get; private set; }
    public float MaxSlowdownTime { get; private set; }

    public bool ProtectionActive
    {
        get { return BonusLogic.IsActive(RemainingProtectionTime); }
    }

    public bool SlowdownActive
    {
        get { return BonusLogic.IsActive(RemainingSlowdownTime); }
    }

    public bool PistolActive
    {
        get { return Ammo > 0; }
    }

    void Start()
    {
        ResetState();
    }

    public void ResetState()
    {
        Ammo = 0;
        RemainingProtectionTime = 0f;
        RemainingSlowdownTime = 0f;
        MaxProtectionTime = 0f;
        MaxSlowdownTime = 0f;
    }

    public void PickUpBonus(BonusType type)
    {
        switch (type)
        {
            case BonusType.Pistol:
                Ammo = BonusLogic.AddAmmo(Ammo);
                break;

            case BonusType.LifeProtection:
                float protectionTime = BonusLogic.LifeProtectionTime;
                if (RemainingProtectionTime > 0f)
                {
                    RemainingProtectionTime += protectionTime;
                    MaxProtectionTime += protectionTime;
                }
                else
                {
                    RemainingProtectionTime = protectionTime;
                    MaxProtectionTime = protectionTime;
                }
                break;

            case BonusType.Slowdown:
                float slowdownTime = BonusLogic.TrackSlowdownTime;
                if (RemainingSlowdownTime > 0f)
                {
                    RemainingSlowdownTime += slowdownTime;
                    MaxSlowdownTime += slowdownTime;
                }
                else
                {
                    RemainingSlowdownTime = slowdownTime;
                    MaxSlowdownTime = slowdownTime;
                }
                break;
        }
    }

    public bool TryDispenseRound()
    {
        if (!PistolActive)
        {
            return false;
        }

        Ammo = BonusLogic.ConsumeRound(Ammo);
        return true;
    }

    public float TrackSpeedMultiplier(bool slowdownActive)
    {
        float baseMult = slowdownActive ? BonusLogic.SlowdownMultiplier : 1f;
        return baseMult * PlayerProfile.Stats.SpeedMultiplier;
    }

    void Update()
    {
        RemainingProtectionTime = BonusLogic.ReduceTime(RemainingProtectionTime, Time.deltaTime);
        RemainingSlowdownTime = BonusLogic.ReduceTime(RemainingSlowdownTime, Time.deltaTime);
    }
}
