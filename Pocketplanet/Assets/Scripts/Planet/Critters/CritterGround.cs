namespace PocketPlanet.Planet
{
    public interface ICritterGround
    {
        float Circumference { get; }
        bool IsWater(float arc);
        /// <summary>Without a row it is about the pavement in front of all layers.</summary>
        bool Suits(CritterKind kind, SurfaceRow? row, float arc);
    }

    // Critters keep to free ground of their own layer, or to the pavement. They never occupy it, so anything can be built where they stand.
    public sealed class CritterGround : ICritterGround
    {
        const float Clearance = 0.2f;
        const float ShoreWidth = 1.5f;
        // The blocky coast is drawn a little off the line that decides what is land.
        const float WaterEdge = 0.35f;

        readonly SurfaceLayer surface;
        readonly CritterHome[] homes;

        public CritterGround(SurfaceLayer surface, BiomeTable biomes)
        {
            this.surface = surface;
            homes = new CritterHome[surface.Profile.SampleCount];
            for (int i = 0; i < homes.Length; i++)
                homes[i] = HomeAt(surface.Profile, biomes, i);
        }

        public float Circumference => surface.Profile.Circumference;

        public bool IsWater(float arc) => surface.Profile.TerrainAt(arc) == TerrainKind.Water;

        public bool Suits(CritterKind kind, SurfaceRow? row, float arc) =>
            (kind.Home & homes[surface.Profile.IndexOf(arc)]) != 0 && HasRoom(row, arc);

        // A bridge or harbor crosses all layers, whichever one it belongs to.
        bool HasRoom(SurfaceRow? row, float arc)
        {
            var spot = ArcRange.Centered(arc, Clearance, Circumference);
            if (IsWater(arc))
                return row.HasValue && surface.IsFreeInAllRows(spot);
            return !row.HasValue || surface.Row(row.Value).IsFree(spot);
        }

        static CritterHome HomeAt(SurfaceProfile profile, BiomeTable biomes, int index)
        {
            if (profile.SampleAtIndex(index).Terrain == TerrainKind.Water)
                return CritterHome.Water;
            var biome = biomes[profile.SampleAtIndex(index).Biome];
            var home = biome.HasTag("Fertile") ? CritterHome.Meadow
                : biome.HasTag("Cold") ? CritterHome.Snow
                : biome.HasTag("Arid") ? CritterHome.Desert
                : 0;
            return HasWaterWithin(profile, index, WaterEdge) ? CritterHome.Shore
                : HasWaterWithin(profile, index, ShoreWidth) ? home | CritterHome.Shore
                : home;
        }

        static bool HasWaterWithin(SurfaceProfile profile, int index, float distance)
        {
            var shore = ArcRange.Centered((index + 0.5f) * profile.Spacing, 2f * distance, profile.Circumference);
            return !profile.IsAll(shore, sample => sample.Terrain == TerrainKind.Land);
        }
    }
}
