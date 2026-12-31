using PocketPlanet.Planet;

namespace Buildings
{
	// The lawn around a hotel on ordinary land.
	public sealed class Garden : SunTerrace
	{
		private protected override GroundColors Colors => GroundColors.Lawn;

		private protected override BeachShape ShapeGround(IPlanet planet) =>
			new BeachShape(Width, 1, planet.Frame.Radius, hasSea: false);
	}
}
