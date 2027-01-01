using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>How much of what falls from a cloud is snow: all of it over snow, less and less just outside.</summary>
    public sealed class ColdAir
    {
        public const float Reach = 1.5f;
        const string SnowTag = "Cold";

        readonly SurfaceProfile profile;
        readonly float[] coldness;

        public ColdAir(SurfaceProfile profile, BiomeTable biomes)
        {
            this.profile = profile;
            coldness = new float[profile.SampleCount];
            for (int i = 0; i < coldness.Length; i++)
                if (biomes[profile.SampleAtIndex(i).Biome].HasTag(SnowTag))
                    Chill(i);
        }

        /// <summary>1 where only snow falls, 0 where only rain falls.</summary>
        public float At(float arc) => coldness[profile.IndexOf(arc)];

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
