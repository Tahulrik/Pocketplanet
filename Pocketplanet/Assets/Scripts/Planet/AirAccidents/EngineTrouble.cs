namespace PocketPlanet.Planet
{
    /// <summary>A damaged plane limps to its airport, lets everyone off and is repaired before it leaves again.</summary>
    public sealed class EngineTrouble
    {
        public const float LimpingPace = .6f;
        public const float SecondsToGetOff = 1.5f;
        public const float RepairSeconds = 15f;

        float standing;

        public bool IsRepaired => standing >= SecondsToGetOff + RepairSeconds;

        /// <summary>How fast time goes for the plane: its timer stands still during the repair.</summary>
        public float Pace(bool isInTheAir)
        {
            if (isInTheAir)
                return LimpingPace;
            return standing < SecondsToGetOff || IsRepaired ? 1f : 0f;
        }

        public void Tick(bool isInTheAir, float seconds)
        {
            if (!isInTheAir)
                standing += seconds;
        }
    }
}
