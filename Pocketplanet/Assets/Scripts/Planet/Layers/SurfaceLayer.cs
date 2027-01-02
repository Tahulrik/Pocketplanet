using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    public enum SurfaceRow
    {
        Back,
        Middle,
        Front
    }

    public static class SurfaceRows
    {
        public static readonly IReadOnlyList<SurfaceRow> FrontToBack = new[] { SurfaceRow.Front, SurfaceRow.Middle, SurfaceRow.Back };

        public static int DepthIndex(SurfaceRow row) => row == SurfaceRow.Front ? 0 : row == SurfaceRow.Middle ? 1 : 2;    }

    public class SurfaceLayer
    {
        readonly Dictionary<SurfaceRow, OccupancyTrack> rows = new Dictionary<SurfaceRow, OccupancyTrack>();
        readonly Dictionary<SurfaceRow, OccupancyTrack> slopes = new Dictionary<SurfaceRow, OccupancyTrack>();
        readonly Dictionary<SurfaceRow, OccupancyTrack> overlays = new Dictionary<SurfaceRow, OccupancyTrack>();
        readonly List<MountainFeature> mountains = new List<MountainFeature>();

        public SurfaceLayer(SurfaceProfile profile)
        {
            Profile = profile;
            Airspace = new OccupancyTrack(profile.Circumference);
            foreach (var row in SurfaceRows.FrontToBack)
            {
                rows[row] = new OccupancyTrack(profile.Circumference);
                slopes[row] = new OccupancyTrack(profile.Circumference);
                overlays[row] = new OccupancyTrack(profile.Circumference);
            }
        }

        public SurfaceProfile Profile { get; }
        public OccupancyTrack Airspace { get; }

        public IReadOnlyList<MountainFeature> Mountains => mountains;

        public OccupancyTrack Row(SurfaceRow row) => rows[row];

        // What stands on the mountains of a row. The mountains themselves occupy the row.
        public OccupancyTrack Slopes(SurfaceRow row) => slopes[row];

        // Visitors that share the ground of a row with its buildings. They never keep anything from being built.
        public OccupancyTrack Overlays(SurfaceRow row) => overlays[row];

        // Whether nothing is seen there, not even an overlapping visitor.
        public bool IsBare(SurfaceRow row, ArcRange range) => rows[row].IsFree(range) && overlays[row].IsFree(range);

        public bool IsBareInAllRows(ArcRange range)
        {
            foreach (var row in SurfaceRows.FrontToBack)
                if (!IsBare(row, range))
                    return false;
            return true;
        }

        public MountainFeature MountainAt(SurfaceRow row, float arc)
        {
            foreach (var mountain in mountains)
                if (mountain.Row == row && mountain.Range.Contains(arc))
                    return mountain;
            return null;
        }

        public bool TryAddMountain(MountainFeature mountain)
        {
            if (!rows[mountain.Row].TryAdd(mountain, mountain.Range))
                return false;
            mountains.Add(mountain);
            return true;
        }

        public bool IsFreeInAllRows(ArcRange range)
        {
            foreach (var track in rows.Values)
                if (!track.IsFree(range))
                    return false;
            return true;
        }
    }
}
