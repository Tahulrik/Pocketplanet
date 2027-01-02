using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    public static class MountainLayout
    {
        // Matches the flat top of the mountain sprites.
        public const float PeakShare = 0.3f;
        const int AttemptsPerMountain = 30;
        const string SnowTag = "Cold";
        const string GreenTag = "Fertile";

        public static List<MountainFeature> Generate(SurfaceProfile profile, BiomeTable biomes, PlanetSettings settings, int seed,
            IReadOnlyList<ArcRange> city = null)
        {
            var rng = new System.Random(seed);
            var mountains = new List<MountainFeature>();
            var closed = ClosedLand(profile, settings, city);
            var regions = new List<(MountainKind Climate, List<ArcRange> Land)>();
            float length = 0f;
            Add(SnowTag, MountainKind.Snow);
            Add(GreenTag, MountainKind.Woodland);
            Add("Arid", MountainKind.Desert);
            int count = Mathf.CeilToInt(length * settings.MountainsPerLandUnit);
            while (mountains.Count < count && regions.Count != 0)
            {
                // Pick the climate first so narrow desert valleys compete fairly with large forests.
                int index = rng.Next(regions.Count);
                var (climate, land) = regions[index];
                var range = TakeSite(land, settings.MountainWidth, profile.Spacing, rng);
                var row = SurfaceRows.FrontToBack[rng.Next(SurfaceRows.FrontToBack.Count)];
                mountains.Add(new MountainFeature(mountains.Count, range, row, Range(rng, settings.MountainHeight), PeakShare, rng.Next(3), climate));
                if (land.Count == 0)
                    regions.RemoveAt(index);
            }
            return mountains;

            void Add(string tag, MountainKind climate)
            {
                var land = Without(Stretches(profile, biomes, tag), closed);
                length += TotalLength(land);
                land.RemoveAll(part => !Fits(part.Length, settings.MountainWidth.x));
                if (land.Count != 0)
                    regions.Add((climate, land));
            }
        }

        static bool Fits(float length, float minimum) => length >= minimum || Mathf.Approximately(length, minimum);

        // Reserve the whole silhouette, including across rows, so a nearer peak never hides a resort.
        static ArcRange TakeSite(List<ArcRange> land, Vector2 widths, float gap, System.Random rng)
        {
            int index = rng.Next(land.Count);
            var stretch = land[index];
            land.RemoveAt(index);
            float width = Mathf.Min(stretch.Length, Mathf.Lerp(widths.x, Mathf.Min(stretch.Length, widths.y), (float)rng.NextDouble()));
            float offset = (stretch.Length - width) * (float)rng.NextDouble();
            if (Fits(offset - gap, widths.x))
                land.Add(new ArcRange(stretch.Start, offset - gap, stretch.Circumference));
            float rest = stretch.Length - offset - width - gap;
            if (Fits(rest, widths.x))
                land.Add(new ArcRange(stretch.Start + offset + width + gap, rest, stretch.Circumference));
            return new ArcRange(stretch.Start + offset, width, stretch.Circumference);
        }

        // Old saves only recorded building arcs. Reproduce their original random draws and mountain rows.
        internal static List<MountainFeature> Legacy(SurfaceProfile profile, BiomeTable biomes, PlanetSettings settings, int seed,
            IReadOnlyList<ArcRange> city)
        {
            var rng = new System.Random(seed);
            var mountains = new List<MountainFeature>();
            var closed = ClosedLand(profile, settings, city);
            Add(SnowTag, isSnowy: true);
            Add(GreenTag, isSnowy: false);
            return mountains;

            void Add(string climate, bool isSnowy)
            {
                var land = Without(Stretches(profile, biomes, climate), closed);
                // Rounded up, so even a little land gets its mountain when one fits.
                var amount = Mathf.CeilToInt(TotalLength(land) * settings.MountainsPerLandUnit);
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

        // Too close to the water or to the city.
        static List<ArcRange> ClosedLand(SurfaceProfile profile, PlanetSettings settings, IReadOnlyList<ArcRange> city)
        {
            var closed = new List<ArcRange>();
            foreach (var segment in profile.Segments)
                if (segment.Terrain == TerrainKind.Water)
                    closed.Add(Widened(segment.Range, settings.MountainToCoast));
            if (city != null)
                foreach (var building in city)
                    closed.Add(Widened(building, settings.MountainToCity));
            return closed;
        }

        static ArcRange Widened(ArcRange range, float margin) =>
            new ArcRange(range.Start - margin, range.Length + 2f * margin, range.Circumference);

        static List<ArcRange> Without(List<ArcRange> land, List<ArcRange> closed)
        {
            foreach (var hole in closed)
            {
                var rest = new List<ArcRange>();
                foreach (var stretch in land)
                {
                    var from = ArcRange.Wrap(hole.Start - stretch.Start, hole.Circumference);
                    var to = from + hole.Length;
                    // A hole that began before the stretch reaches into it from behind.
                    AddPart(rest, stretch, Mathf.Max(0f, to - hole.Circumference), Mathf.Min(from, stretch.Length));
                    AddPart(rest, stretch, to, stretch.Length);
                }
                land = rest;
            }
            return land;
        }

        static void AddPart(List<ArcRange> parts, ArcRange stretch, float from, float to)
        {
            if (to > from)
                parts.Add(new ArcRange(stretch.Start + from, to - from, stretch.Circumference));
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
