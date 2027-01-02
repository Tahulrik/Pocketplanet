using UnityEngine;

namespace Buildings
{
	/// <summary>One model in one paint.</summary>
	internal readonly struct VesselLook
	{
		readonly VesselParts model;

		VesselLook(VesselParts model, Sprite hull)
		{
			this.model = model;
			Hull = hull;
		}

		public Sprite Hull { get; }
		public Sprite Cabin => model.cabin;
		public Sprite Gear => model.gear;
		public Vector2[] Seats => model.seats;

		/// <summary>The same number always gives the same look.</summary>
		public static VesselLook Pick(VesselParts[] fleet, int number)
		{
			var model = fleet[number % fleet.Length];
			return new VesselLook(model, model.hulls[number / fleet.Length % model.hulls.Length]);
		}
	}
}
