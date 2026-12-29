namespace Game.Progression
{
    public readonly struct PlayerStats
    {
        public readonly float SpeedMultiplier;
        public readonly float StrengthMultiplier;
        public readonly float JumpMultiplier;

        public PlayerStats(float speedMult, float strengthMult, float jumpMult)
        {
            SpeedMultiplier = speedMult;
            StrengthMultiplier = strengthMult;
            JumpMultiplier = jumpMult;
        }
    }
}
