namespace PocketPlanet.Planet
{
    public interface IShoreOccupant
    {
        bool HasHarbor { get; }
    }

    internal static class Shoreline
    {
        public static bool HasBridge(SurfaceLayer surface, ArcRange beach)
        {
            var profile = surface.Profile;
            int side = Beaches.SeaSide(profile, beach);
            if (side == 0)
                return false;
            float water = beach.Center + side * (beach.Length + profile.Spacing) / 2f;
            return Seas.Near(profile, water) is { } sea && !surface.IsFreeInAllRows(Seas.ClearOfShores(profile, sea));
        }

        public static bool HasFrontHarbor(SurfaceLayer surface, ArcRange sea)
        {
            var profile = surface.Profile;
            var landings = ArcRange.Centered(sea.Center, sea.Length + profile.Spacing, sea.Circumference);
            foreach (var (occupant, plot) in surface.Row(SurfaceRow.Front).OccupantsIn(landings))
            {
                if (occupant is not IShoreOccupant { HasHarbor: true })
                    continue;
                int side = Beaches.SeaSide(profile, plot);
                if (sea.Contains(plot.Center + side * (plot.Length + profile.Spacing) / 2f))
                    return true;
            }
            return false;
        }
    }
}
