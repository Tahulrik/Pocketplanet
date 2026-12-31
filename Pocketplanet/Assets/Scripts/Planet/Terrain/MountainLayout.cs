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
            var snow = Stretches(profile, biomes, SnowTag);
            var green = Stretches(profile, biomes, GreenTag);
            // Rounded up, so even a little snow gets its mountain when one fits.
            Add(Mathf.CeilToInt(TotalLength(snow) * settings.MountainsPerLandUnit), snow, isSnowy: true);
            Add(Mathf.RoundToInt(TotalLength(green) * settings.MountainsPerLandUnit), green, isSnowy: false);
            return mountains;

            void Add(int amount, List<ArcRange> land, bool isSnowy)
            {
                var target = mountains.Count + amount;
                for (int attempt = 0; attempt < amount * AttemptsPerMountain && mountains.Count < target; attempt++)
                {
                    var place = PlaceOn(land, Range(rng, settings.MountainWidth), rng) ?? PlaceOn(land, settings.MountainWidth.x, rng);
                    if (place is not { } range)
                        return;
                    var row = SurfaceRows.FrontToBack[rng.Next(SurfaceRows.FrontToBack.Count)];
                    if (!OverlapsInRow(mountains, range, row))
                        mountains.Add(new MountainFeature(mountains.Count, range, row, Range(rng, settings.MountainHeight), PeakShare,
                            rng.Next(3), isSnowy));
                }
            }
        }

        // Unbroken land of one climate, which may span several biomes.
        static List<ArcRange> Stretches(SurfaceProfile profile, BiomeTable biomes, string tag)
        {
            var stretches = new List<ArcRange>();
            var segments = profile.Segments;
            var first = 0;
            while (first < segments.Count && biomes[segments[first].Biome].HasTag(tag))
                first++;
            if (first == segments.Count)
                return new List<ArcRange> { new ArcRange(0f, profile.Circumference, profile.Circumference) };

            var length = 0f;
            for (int step = 1; step <= segments.Count; step++)
            {
                var segment = segments[(first + step) % segments.Count];
                if (biomes[segment.Biome].HasTag(tag))
                {
                    length += segment.Range.Length;
                    continue;
                }
                if (length > 0f)
                    stretches.Add(new ArcRange(segment.Range.Start - length, length, profile.Circumference));
                length = 0f;
            }
            return stretches;
        }

        // Every spot where the width fits is equally likely. Null when it fits nowhere.
        static ArcRange? PlaceOn(List<ArcRange> land, float width, System.Random rng)
        {
            var room = 0f;
            foreach (var stretch in land)
                room += Mathf.Max(0f, stretch.Length - width);
            if (room <= 0f)
                return null;

            var spot = (float)rng.NextDouble() * room;
            ArcRange? place = null;
            foreach (var stretch in land)
            {
                var spare = stretch.Length - width;
                if (spare <= 0f)
                    continue;
                place = new ArcRange(stretch.Start + Mathf.Min(spot, spare), width, stretch.Circumference);
                if (spot <= spare)
                    break;
                spot -= spare;
            }
            return place;
        }

        static bool OverlapsInRow(List<MountainFeature> mountains, ArcRange range, SurfaceRow row)
        {
            foreach (var mountain in mountains)
                if (mountain.Row == row && mountain.Range.Overlaps(range))
                    return true;
            return false;
        }

        static float TotalLength(List<ArcRange> stretches)
        {
            var total = 0f;
            foreach (var stretch in stretches)
                total += stretch.Length;
            return total;
        }

        static float Range(System.Random rng, Vector2 range) => Mathf.Lerp(range.x, range.y, (float)rng.NextDouble());
    }
}
