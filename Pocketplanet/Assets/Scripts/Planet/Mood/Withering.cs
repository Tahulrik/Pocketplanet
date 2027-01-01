using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Everything green dries out long before the worst mood, where the lava takes over and chars what is left.</summary>
    public static class Withering
    {
        const float DoomToWither = 0.4f;
        const float FirstCharring = 0.55f;

        /// <summary>How brown the plants are, from 0 to 1.</summary>
        public static float Dryness(float mood) => Mathf.Clamp01(-mood / DoomToWither);

        /// <summary>How burnt they are on top of that, from 0 to 1.</summary>
        public static float Charring(float mood) => Mathf.Clamp01((-mood - FirstCharring) / (1f - FirstCharring));
    }
}
