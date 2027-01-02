using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	public sealed class Harbor : Terminal, IHarborSite
	{
		bool IHarborSite.IsHarbor => true;
		internal override string Vehicle => "Ship";
		internal override string NoPartner => "Needs a second harbor that a ship can reach";
		protected override TransitSettings Timetable => Shipping.Timetable;
		internal override MiniatureLook CreateMiniature(GameObject body, VesselLook look) => new ShipMiniature(body, look);
	}
}
