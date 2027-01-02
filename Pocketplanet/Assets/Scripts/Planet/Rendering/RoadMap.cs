using System;
using UnityEngine;

namespace PocketPlanet.Planet
{
    internal sealed class RoadMap : IDisposable
    {
        // How far the road of a bridge runs on where it comes ashore.
        const float Landing = 0.45f;
        readonly SurfaceLayer surface;
        readonly byte[] pavement;
        bool dirty = true;

        public RoadMap(SurfaceLayer surface)
        {
            this.surface = surface;
            pavement = new byte[surface.Profile.SampleCount];
            foreach (var row in SurfaceRows.FrontToBack)
                surface.Row(row).Changed += Invalidate;
        }

        public void Dispose()
        {
            foreach (var row in SurfaceRows.FrontToBack)
                surface.Row(row).Changed -= Invalidate;
        }

        void Invalidate() => dirty = true;

        public bool Refresh(out byte[] samples)
        {
            samples = pavement;
            if (!dirty)
                return false;

            Array.Clear(pavement, 0, pavement.Length);
            foreach (var row in SurfaceRows.FrontToBack)
                MarkFrontages(surface.Row(row));
            ConnectNeighbours();
            dirty = false;
            return true;
        }

        void MarkFrontages(OccupancyTrack track)
        {
            var profile = surface.Profile;
            var ring = new ArcRange(0, profile.Circumference, profile.Circumference);
            foreach (var (occupant, range) in track.OccupantsIn(ring))
            {
                if (occupant.Kind != OccupantKind.Building && occupant.Kind != OccupantKind.ConstructionSite)
                    continue;

                if (profile.SampleAt(range.Center).Terrain == TerrainKind.Water)
                {
                    MarkLanding(range.Start, -1);
                    MarkLanding(range.End, 1);
                    continue;
                }

                int first = profile.IndexOf(range.Start);
                int center = profile.IndexOf(range.Center);
                int count = Mathf.CeilToInt(range.Length / profile.Spacing) + 1;
                for (int step = 0; step < count; step++)
                {
                    int index = (first + step) % pavement.Length;
                    if (profile.SampleAtIndex(index).Terrain == TerrainKind.Water)
                        continue;
                    if (range.Contains((index + 0.5f) * profile.Spacing) || index == center)
                        pavement[index] = 255;
                }
            }
        }

        void MarkLanding(float shore, int direction)
        {
            var profile = surface.Profile;
            for (float step = 0; step <= Landing; step += profile.Spacing)
            {
                int index = profile.IndexOf(shore + direction * step);
                if (profile.SampleAtIndex(index).Terrain == TerrainKind.Land)
                    pavement[index] = 255;
            }
        }

        // Cars drive between all buildings and bridges on the same land. The far side of a planet without sea stays wild.
        void ConnectNeighbours()
        {
            int start = Array.IndexOf(pavement, (byte)255);
            if (start < 0)
                return;

            // Walk one full turn from a frontage so a gap across arc zero is treated like any other.
            int previous = start;
            for (int i = start + 1; i <= start + pavement.Length; i++)
            {
                int index = i % pavement.Length;
                if (surface.Profile.SampleAtIndex(index).Terrain == TerrainKind.Water)
                    previous = -1;
                if (pavement[index] == 0)
                    continue;
                if (previous >= 0 && i - previous - 1 <= pavement.Length / 2)
                    for (int gap = previous + 1; gap < i; gap++)
                        pavement[gap % pavement.Length] = 255;
                previous = i;
            }
        }
    }
}
