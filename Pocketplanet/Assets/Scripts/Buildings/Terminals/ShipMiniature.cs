using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Stands upright on the planet's map, whichever way it sails.</summary>
	internal sealed class ShipMiniature : MiniatureLook
	{
		public ShipMiniature(GameObject body, VesselLook look) : base(body, look, RowDepth.AcrossLayers) { }

		protected override float SizeAt(float distance) => ShipApproach.SizeOnMap(distance);

		protected override Vector2 Level(Vector2 horizon, Vector2 heading, int facing) => horizon;
	}
}
