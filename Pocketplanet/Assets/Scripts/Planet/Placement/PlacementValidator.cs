using System.Collections.Generic;
using System.Linq;

namespace PocketPlanet.Planet
{
    public class PlacementValidator
    {
        static readonly SurfaceRow[] FrontOnly = { SurfaceRow.Front };
        static readonly SurfaceRow[] MiddleOnly = { SurfaceRow.Middle };
        static readonly SurfaceRow[] BackOnly = { SurfaceRow.Back };
        static readonly SurfaceRow[] AnyRow = SurfaceRows.FrontToBack.ToArray();

        readonly SurfaceLayer surface;
        readonly BiomeTable biomes;

        readonly OccupancyTrack foundations;

        public PlacementValidator(SurfaceLayer surface, BiomeTable biomes, UndergroundLayer underground = null)
        {
            if (underground != null && underground.Bands.Count > 0)
                foundations = underground.Track(0);
            this.surface = surface;
            this.biomes = biomes;
        }

        SurfaceProfile Profile => surface.Profile;

        public ArcRange RangeFor(Footprint footprint, float arc) =>
            ArcRange.Centered(arc, footprint.Width, Profile.Circumference);

        public PlacementResult Check(Footprint footprint, float arc) =>
            Check(footprint, arc, RowArrayFor(footprint.Row));

        public PlacementResult Check(Footprint footprint, float arc, SurfaceRow row)
        {
            if (!Allows(footprint.Row, row))
                return new PlacementResult(PlacementReason.RowNotAllowed, row, RangeFor(footprint, arc));
            return Check(footprint, arc, new[] { row });
        }

        /// <summary>A free mountain under the pointer wins, whichever row it stands in. Anything else goes in the preferred row.</summary>
        public PlacementResult CheckPointedAt(Footprint footprint, float arc, SurfaceRow preferred)
        {
            var here = Check(footprint, arc, preferred);
            if (!footprint.OnMountain || here.OnMountain)
                return here;
            foreach (var row in RowsFor(footprint.Row))
            {
                var mountain = CheckMountain(footprint, arc, new[] { row });
                if (mountain.IsValid)
                    return mountain;
            }
            return here;
        }

        public PlacementResult? FindNearestValid(Footprint footprint, float arc, float maxNudge, SurfaceRow? row = null,
            System.Func<float, bool> allowed = null)
        {
            var steps = (int)(maxNudge / Profile.Spacing);
            for (int step = 0; step <= steps; step++)
            {
                var forward = CheckIn(footprint, arc + step * Profile.Spacing, row);
                if (forward.IsValid && IsAllowed(forward, allowed))
                    return forward;
                var backward = CheckIn(footprint, arc - step * Profile.Spacing, row);
                if (backward.IsValid && IsAllowed(backward, allowed))
                    return backward;
            }
            return null;
        }

        public PlacementResult? FindAnywhere(Footprint footprint, float startArc, System.Func<float, bool> allowed = null) =>
            FindNearestValid(footprint, startArc, Profile.Circumference / 2f, null, allowed);

        static bool IsAllowed(PlacementResult result, System.Func<float, bool> allowed) =>
            allowed == null || allowed(result.Range.Center);

        public static IReadOnlyList<SurfaceRow> RowsFor(RowPreference preference) => RowArrayFor(preference);

        public static bool Allows(RowPreference preference, SurfaceRow row) => RowArrayFor(preference).Contains(row);

        PlacementResult CheckIn(Footprint footprint, float arc, SurfaceRow? row) =>
            row.HasValue ? Check(footprint, arc, row.Value) : Check(footprint, arc);

        PlacementResult Check(Footprint footprint, float arc, IReadOnlyList<SurfaceRow> rows)
        {
            if (footprint.AcrossSea)
                return CheckSea(footprint, arc, rows);
            if (footprint.OnMountain)
            {
                var mountain = CheckMountain(footprint, arc, rows);
                return footprint.OnBeach && mountain.Reason == PlacementReason.NoMountain
                    ? CheckBeach(footprint, arc, rows) : mountain;
            }
            if (footprint.OnBeach)
                return CheckBeach(footprint, arc, rows);
            return CheckRange(footprint, RangeFor(footprint, arc), rows);
        }

        PlacementResult CheckRange(Footprint footprint, ArcRange range, IReadOnlyList<SurfaceRow> rows)
        {
            var reason = footprint.Rule.Evaluate(range, Profile, biomes);
            if (reason == PlacementReason.None)
                reason = CheckBiomeTags(footprint, range);
            if (reason != PlacementReason.None)
                return new PlacementResult(reason, rows[0], range);

            if (footprint.DeepFoundation && (foundations == null || !foundations.IsFree(range)))
                return new PlacementResult(PlacementReason.Occupied, rows[0], range);
            var failure = PlacementReason.Occupied;
            foreach (var row in rows)
            {
                if (!surface.Row(row).IsFree(range))
                    continue;
                if (footprint.Harbor && row == SurfaceRow.Front && Shoreline.HasBridge(surface, range))
                {
                    failure = PlacementReason.BridgeAtHarbor;
                    continue;
                }
                return new PlacementResult(PlacementReason.None, row, range, footprint.DeepFoundation);
            }
            return new PlacementResult(failure, rows[0], range);
        }

        // The mountain decides the range, so whatever is built there stands in its middle and has it to itself.
        PlacementResult CheckMountain(Footprint footprint, float arc, IReadOnlyList<SurfaceRow> rows)
        {
            var reason = PlacementReason.NoMountain;
            foreach (var row in rows)
            {
                var mountain = surface.MountainAt(row, arc);
                if (mountain == null)
                    continue;
                if (surface.Slopes(row).IsFree(mountain.Range))
                    return new PlacementResult(PlacementReason.None, row, mountain.Range, onMountain: true);
                reason = PlacementReason.Occupied;
            }
            return new PlacementResult(reason, rows[0], RangeFor(footprint, arc));
        }

        // The waterline decides the range, so a beach always reaches the sea.
        PlacementResult CheckBeach(Footprint footprint, float arc, IReadOnlyList<SurfaceRow> rows)
        {
            var result = new PlacementResult(
                footprint.OnMountain ? PlacementReason.NoMountainOrBeach : PlacementReason.NoBeach, rows[0], RangeFor(footprint, arc));
            foreach (var beach in Beaches.Near(Profile, arc, footprint.Width))
            {
                result = CheckRange(footprint, beach, rows);
                if (result.IsValid)
                    return result;
            }
            return footprint.OrGrassland && result.Reason != PlacementReason.Occupied
                ? CheckGrassland(footprint, RangeFor(footprint, arc), rows) : result;
        }

        PlacementResult CheckGrassland(Footprint footprint, ArcRange range, IReadOnlyList<SurfaceRow> rows) =>
            Profile.SamplesIn(range).All(sample => biomes.IsGrassland(sample.Biome))
                ? CheckRange(footprint, range, rows)
                : new PlacementResult(PlacementReason.NoResortGround, rows[0], range);

        // The shores decide the range. One bridge serves every layer.
        PlacementResult CheckSea(Footprint footprint, float arc, IReadOnlyList<SurfaceRow> rows)
        {
            if (Seas.Near(Profile, arc) is not { } sea)
                return new PlacementResult(PlacementReason.NoSea, rows[0], RangeFor(footprint, arc));
            var room = Seas.ClearOfShores(Profile, sea);
            var reason = !surface.IsFreeInAllRows(room) ? PlacementReason.AlreadyBridged
                : rows[0] != SurfaceRow.Front ? PlacementReason.BridgeNeedsFront
                : Shoreline.HasFrontHarbor(surface, sea) ? PlacementReason.HarborAtLanding : PlacementReason.None;
            return new PlacementResult(reason, SurfaceRow.Front, room);
        }

        PlacementReason CheckBiomeTags(Footprint footprint, ArcRange range)
        {
            foreach (var sample in Profile.SamplesIn(range))
            {
                if (sample.Terrain != TerrainKind.Land)
                    continue;
                var biome = biomes[sample.Biome];
                foreach (var tag in footprint.RequiredTags)
                    if (!biome.HasTag(tag))
                        return PlacementReason.MissingBiomeTag;
                foreach (var tag in footprint.ForbiddenTags)
                    if (biome.HasTag(tag))
                        return PlacementReason.ForbiddenBiomeTag;
            }
            return PlacementReason.None;
        }

        static SurfaceRow[] RowArrayFor(RowPreference preference)
        {
            switch (preference)
            {
                case RowPreference.Back: return BackOnly;
                case RowPreference.Middle: return MiddleOnly;
                case RowPreference.Any: return AnyRow;
                default: return FrontOnly;
            }
        }
    }
}
