using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    // Snow and green land each get their own mountains, and none stands across the edge between them.
    public static class MountainLayout
    {
        // Matches the flat top of the mountain sprites.
        public const float PeakShare = 0.3f;
        const int AttemptsPerMountain = 30;
        const string SnowTag = "Cold";
        const string GreenTag = "Fertile";

        public static List<MountainFeature> Generate(SurfaceProfile profile, BiomeTable biomes, PlanetSettings settings, int seed)
        {
            var rng = new System.Random(seed);
            var mountains = new List<MountainFeature>();
            // Rounded up, so even a little snow gets its mountain when one fits.
            Add(Mathf.CeilToInt(LandLength(profile, biomes, SnowTag) * settings.MountainsPerLandUnit), SnowTag);
            Add(Mathf.RoundToInt(LandLength(profile, biomes, GreenTag) * settings.MountainsPerLandUnit), GreenTag);
            return mountains;

            void Add(int amount, string tag)
            {
                var target = mountains.Count + amount;
                for (int attempt = 0; attempt < amount * AttemptsPerMountain && mountains.Count < target; attempt++)
                {
                    var places = PlacesFor(Range(rng, settings.MountainWidth), tag, profile, biomes);
                    if (places.Count == 0)
                        places = PlacesFor(settings.MountainWidth.x, tag, profile, biomes);
                    if (places.Count == 0)
                        return;
                    var range = places[rng.Next(places.Count)];
                    var row = SurfaceRows.FrontToBack[rng.Next(SurfaceRows.FrontToBack.Count)];
                    if (!OverlapsInRow(mountains, range, row))
                        mountains.Add(new MountainFeature(mountains.Count, range, row, Range(rng, settings.MountainHeight), PeakShare,
                            rng.Next(3), isSnowy: tag == SnowTag));
                }
            }
        }

        static List<ArcRange> PlacesFor(float width, string tag, SurfaceProfile profile, BiomeTable biomes)
        {
            var places = new List<ArcRange>();
            for (int i = 0; i < profile.SampleCount; i++)
            {
                var range = ArcRange.Centered((i + 0.5f) * profile.Spacing, width, profile.Circumference);
                if (profile.IsAll(range, s => biomes[s.Biome].HasTag(tag)))
                    places.Add(range);
            }
            return places;
        }

        static bool OverlapsInRow(List<MountainFeature> mountains, ArcRange range, SurfaceRow row)
        {
            foreach (var mountain in mountains)
                if (mountain.Row == row && mountain.Range.Overlaps(range))
                    return true;
            return false;
        }

        static float LandLength(SurfaceProfile profile, BiomeTable biomes, string tag)
        {
            var total = 0f;
            foreach (var segment in profile.Segments)
                if (biomes[segment.Biome].HasTag(tag))
                    total += segment.Range.Length;
            return total;
        }

        static float Range(System.Random rng, Vector2 range) => Mathf.Lerp(range.x, range.y, (float)rng.NextDouble());
    }
}
