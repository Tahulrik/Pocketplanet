using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	public sealed class Airport : Terminal
	{
		internal override string Vehicle => "Plane";
		internal override string NoPartner => "Needs a second airport further away";
		protected override TransitSettings Timetable => Flights.Timetable;
		internal override MiniatureLook CreateMiniature(GameObject body, VesselLook look) => new PlaneMiniature(body, look);
	}
}
