using UnityEngine;

namespace PocketPlanet.Planet
{
    public readonly struct CloudLook
    {
        static readonly CloudLook Gloomy = new CloudLook(new Color(0.33f, 0.31f, 0.36f), new Color(0.24f, 0.23f, 0.28f), 0f, 10, 0.4f);
        static readonly CloudLook Normal = new CloudLook(Color.white, new Color(0.58f, 0.6f, 0.66f), 0.25f, 0, 1f);
        static readonly CloudLook Happy = new CloudLook(new Color(1f, 0.97f, 0.9f), new Color(0.9f, 0.9f, 0.9f), 0.5f, 0, 1f);

        CloudLook(Color dry, Color raining, float rainbowChance, int extraFormations, float spawnDelay)
        {
            Dry = dry;
            Raining = raining;
            RainbowChance = rainbowChance;
            ExtraFormations = extraFormations;
            SpawnDelay = spawnDelay;
        }

        public Color Dry { get; }
        public Color Raining { get; }
        /// <summary>That a rain cloud gets a rainbow, each time RainbowSky tries.</summary>
        public float RainbowChance { get; }
        public int ExtraFormations { get; }
        public float SpawnDelay { get; }

        public static CloudLook For(SkyState state) =>
            state == SkyState.Gloomy ? Gloomy : state == SkyState.Happy ? Happy : Normal;
    }
}
