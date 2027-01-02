using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Which continent every place on the rim belongs to, and which way leads there on foot.</summary>
    public class LandMap
    {
        const float Tolerance = 1e-3f;

        readonly SurfaceProfile profile;
        readonly bool[] water;
        readonly bool[] sea;
        readonly int[] nearestLand;
        readonly int[] continents;
        readonly List<ArcRange> lands = new List<ArcRange>();
        readonly List<ArcRange> crossings = new List<ArcRange>();

        public LandMap(SurfaceProfile profile, float puddle = 1f)
        {
            this.profile = profile;
            water = FindSea(puddle);
            sea = new bool[profile.SampleCount];
            nearestLand = new int[profile.SampleCount];
            Refresh();
            continents = (int[])nearestLand.Clone();
        }

        /// <summary>Opens a stretch of sea, so the lands on both sides become one until it is removed.</summary>
        public void AddCrossing(ArcRange crossing)
        {
            crossings.Add(crossing);
            Refresh();
        }

        public void RemoveCrossing(ArcRange crossing)
        {
            if (crossings.Remove(crossing))
                Refresh();
        }

        void Refresh()
        {
            for (int i = 0; i < sea.Length; i++)
                sea[i] = water[i] && !IsCrossed((i + 0.5f) * profile.Spacing);
            lands.Clear();
            FindLands();
            for (int i = 0; i < nearestLand.Length; i++)
                nearestLand[i] = NearestLand((i + 0.5f) * profile.Spacing);
        }

        bool IsCrossed(float arc)
        {
            foreach (var crossing in crossings)
                if (crossing.Contains(arc))
                    return true;
            return false;
        }

        float Circumference => profile.Circumference;
        bool IsUnbroken => lands.Count == 0 || lands[0].Length >= Circumference - Tolerance;

        public int LandAt(float arc) => nearestLand[profile.IndexOf(arc)];

        /// <summary>The land as nature made it, whatever crosses the sea.</summary>
        public int ContinentAt(float arc) => continents[profile.IndexOf(arc)];

        /// <summary>The place itself, or the nearest one on land when it lies in the sea.</summary>
        public float Shore(float arc)
        {
            if (!IsSea(arc))
                return arc;
            var land = lands[LandAt(arc)];
            var edge = (land.Length - profile.Spacing) / 2f;
            return ArcRange.Wrap(land.Center + Direction(FromCentre(arc)) * edge, Circumference);
        }

        /// <summary>The place itself, or the nearest one on natural ground when it lies in the sea or on a bridge.</summary>
        public float Ashore(float arc)
        {
            if (!water[profile.IndexOf(arc)])
                return arc;
            for (float away = profile.Spacing; away <= Circumference / 2f; away += profile.Spacing)
                for (int side = -1; side <= 1; side += 2)
                {
                    float place = ArcRange.Wrap(arc + side * away, Circumference);
                    if (!water[profile.IndexOf(place)])
                        return place;
                }
            return arc;
        }

        public bool SameLand(float a, float b) => LandAt(a) == LandAt(b);

        /// <summary>Water that blocks the way. A planet without any land has none.</summary>
        public bool IsSea(float arc) => lands.Count > 0 && sea[profile.IndexOf(arc)];

        public bool HasCrossings => crossings.Count > 0;

        public bool IsCrossing(float arc)
        {
            int index = profile.IndexOf(arc);
            return water[index] && !sea[index];
        }

        /// <summary>1 or -1, or 0 when they are there or can't walk there. From the sea it leads ashore first.</summary>
        public float Heading(float from, float to)
        {
            if (IsSea(from))
                return Direction(-FromCentre(from));
            return SameLand(from, to) ? Direction(Offset(from, Shore(to))) : 0f;
        }

        public float Walk(float from, float to) =>
            SameLand(from, to) ? Mathf.Abs(Offset(from, Shore(to))) : float.PositiveInfinity;

        /// <summary>The ground within walking distance on both sides. It ends at the shore.</summary>
        public ArcRange Within(float arc, float distance)
        {
            if (IsUnbroken)
                return ArcRange.Centered(arc, Mathf.Min(2f * distance, Circumference), Circumference);
            var land = lands[LandAt(arc)];
            var position = FromCentre(Shore(arc));
            var start = Mathf.Max(position - distance, -land.Length / 2f);
            var end = Mathf.Min(position + distance, land.Length / 2f);
            return new ArcRange(land.Center + start, end - start, Circumference);
        }

        float Offset(float from, float to) => IsUnbroken
            ? ArcRange.SignedDelta(from, to, Circumference)
            : FromCentre(to) - FromCentre(from);

        float FromCentre(float arc) => ArcRange.SignedDelta(lands[LandAt(arc)].Center, arc, Circumference);

        static float Direction(float offset) => offset > 0f ? 1f : offset < 0f ? -1f : 0f;

        bool[] FindSea(float puddle)
        {
            var result = new bool[profile.SampleCount];
            foreach (var (start, count) in Runs(i => profile.SampleAtIndex(i).Terrain == TerrainKind.Water))
                if (count * profile.Spacing >= puddle - Tolerance)
                    for (int step = 0; step < count; step++)
                        result[(start + step) % result.Length] = true;
            return result;
        }

        void FindLands()
        {
            foreach (var (start, count) in Runs(i => !sea[i]))
                lands.Add(new ArcRange(start * profile.Spacing, count * profile.Spacing, Circumference));
        }

        int NearestLand(float arc)
        {
            var nearest = -1;
            var best = float.PositiveInfinity;
            for (int i = 0; i < lands.Count; i++)
            {
                var distance = ArcRange.Distance(lands[i].Center, arc, Circumference) - lands[i].Length / 2f;
                if (distance >= best)
                    continue;
                best = distance;
                nearest = i;
            }
            return nearest;
        }

        /// <summary>Unbroken stretches of matching samples around the circle, also across arc zero.</summary>
        IEnumerable<(int start, int count)> Runs(System.Func<int, bool> matches)
        {
            var total = profile.SampleCount;
            var anchor = 0;
            while (anchor < total && matches(anchor))
                anchor++;
            if (anchor == total)
            {
                yield return (0, total);
                yield break;
            }

            var count = 0;
            for (int step = 1; step <= total; step++)
            {
                var index = (anchor + step) % total;
                if (matches(index))
                {
                    count++;
                    continue;
                }
                if (count > 0)
                    yield return ((index - count + total) % total, count);
                count = 0;
            }
        }
    }
}
