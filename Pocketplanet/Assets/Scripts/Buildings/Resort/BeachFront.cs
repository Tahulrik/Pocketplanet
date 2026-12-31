using PocketPlanet.Planet;

namespace Buildings
{
	// The sand between a resort and the sea.
	public sealed class BeachFront : SunTerrace
	{
		private protected override GroundColors Colors => GroundColors.Sand;

		private protected override BeachShape ShapeGround(IPlanet planet)
		{
			var profile = planet.Surface.Profile;
			var range = ArcRange.Centered(planet.Frame.ToCoord(Owner.transform.position).Arc, Width, profile.Circumference);
			// Arcs grow counter-clockwise, which is to the left for someone standing on the planet.
			int seaSide = -Beaches.SeaSide(profile, range);
			return seaSide == 0 ? null : new BeachShape(range.Length, seaSide, planet.Frame.Radius);
		}
	}
}
