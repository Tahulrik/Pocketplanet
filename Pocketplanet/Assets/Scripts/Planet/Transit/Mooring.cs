using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Where a ship lies beside its harbor, and how far it can sail on from there along the rim.</summary>
    public readonly struct Mooring
    {
        Mooring(float arc, int seaward, float room)
        {
            Arc = arc;
            Seaward = seaward;
            Room = room;
        }

        public float Arc { get; }
        /// <summary>1 when arcs grow towards the open sea, otherwise -1.</summary>
        public int Seaward { get; }
        public float Room { get; }

        /// <summary>The berth is measured from the middle of the quay. Null without a sea beside it.</summary>
        public static Mooring? Beside(SurfaceProfile profile, ArcRange quay, float berth, float halfShip)
        {
            var seaward = Beaches.SeaSide(profile, quay);
            if (seaward == 0)
                return null;
            var first = profile.IndexOf(quay.Center + seaward * (quay.Length + profile.Spacing) / 2f);
            var room = quay.Length / 2f + WaterFrom(profile, first, seaward) - berth - halfShip;
            return new Mooring(ArcRange.Wrap(quay.Center + seaward * berth, profile.Circumference), seaward, Mathf.Max(0f, room));
        }

        static float WaterFrom(SurfaceProfile profile, int first, int direction)
        {
            var count = profile.SampleCount;
            var steps = 0;
            while (steps < count && profile.SampleAtIndex(((first + direction * steps) % count + count) % count).Terrain == TerrainKind.Water)
                steps++;
            return steps * profile.Spacing;
        }
    }
}
