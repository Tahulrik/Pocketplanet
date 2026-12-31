using PocketPlanet.Planet;

namespace Buildings
{
	/// <summary>One stretch of sea that a bridge opens on a map, and closes again on that same map.</summary>
	internal sealed class Crossing
	{
		readonly ArcRange sea;
		LandMap openedOn;

		public Crossing(ArcRange sea) => this.sea = sea;

		public bool IsOpen => openedOn != null;

		public void Set(LandMap map, bool open)
		{
			if (open == IsOpen || open && map == null)
				return;
			if (open)
				map.AddCrossing(sea);
			else
				openedOn.RemoveCrossing(sea);
			openedOn = open ? map : null;
		}
	}
}
