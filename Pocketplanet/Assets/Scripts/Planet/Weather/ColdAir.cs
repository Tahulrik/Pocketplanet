using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>How much of what falls from a cloud is snow: all of it over snow, less and less just outside.</summary>
    public sealed class ColdAir
    {
        public const float Reach = 0.5f;
        const string SnowTag = "Cold";

        readonly SurfaceProfile profile;
        readonly float[] coldness;

        public ColdAir(SurfaceProfile profile, BiomeTable biomes)
        {
            this.profile = profile;
            coldness = new float[profile.SampleCount];
            for (int i = 0; i < coldness.Length; i++)
                if (IsSnow(profile.SampleAtIndex(i), biomes))
                    Chill(i);
        }

        public static bool IsSnowy(IPlanet planet, float arc) => IsSnow(planet.Surface.Profile.SampleAt(arc), planet.Biomes);

        static bool IsSnow(SurfaceSample sample, BiomeTable biomes) => biomes[sample.Biome].HasTag(SnowTag);

        /// <summary>1 where only snow falls, 0 where only rain falls.</summary>
        public float At(float arc) => coldness[profile.IndexOf(arc)];

        /// <summary>The same for every sample of the rim, from 0 to 255.</summary>
        public byte[] ToBytes() => System.Array.ConvertAll(coldness, share => (byte)Mathf.RoundToInt(share * 255f));

        void Chill(int center)
        {
            int steps = Mathf.Min(Mathf.CeilToInt(Reach / profile.Spacing), coldness.Length / 2);
            for (int step = -steps; step <= steps; step++)
            {
                int index = (center + step + coldness.Length) % coldness.Length;
                float share = 1f - Mathf.Abs(step) * profile.Spacing / Reach;
                coldness[index] = Mathf.Max(coldness[index], share);
            }
        }
    }
}
