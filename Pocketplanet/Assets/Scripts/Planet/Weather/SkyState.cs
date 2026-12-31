namespace PocketPlanet.Planet
{
    public enum SkyState
    {
        Gloomy,
        Normal,
        Happy
    }

    public static class SkyStates
    {
        public const float EnterMood = 0.3f;
        public const float LeaveMood = 0.2f;

        // Leaving a state takes more than entering it, so one hungry resident can't flip the sky back and forth.
        public static SkyState Next(SkyState current, float mood)
        {
            if (mood >= (current == SkyState.Happy ? LeaveMood : EnterMood))
                return SkyState.Happy;
            if (mood <= -(current == SkyState.Gloomy ? LeaveMood : EnterMood))
                return SkyState.Gloomy;
            return SkyState.Normal;
        }
    }
}
