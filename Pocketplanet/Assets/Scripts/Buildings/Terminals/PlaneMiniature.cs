using UnityEngine;

namespace Buildings
{
	/// <summary>Flies in front of everything on the surface, with its nose up while it climbs and down while it lands.</summary>
	internal sealed class PlaneMiniature : MiniatureLook
	{
		const int Order = 5;
		const float CruiseSize = .72f;
		const float ShrinkLength = 5f;

		public PlaneMiniature(GameObject body, VesselLook look) : base(body, look, Order) { }

		protected override float SizeAt(float distance) => Mathf.SmoothStep(1f, CruiseSize, distance / ShrinkLength);

		protected override float GearExtension(float distance) =>
			Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(.4f, 2.4f, distance));

		protected override Vector2 Level(Vector2 horizon, Vector2 heading, int facing) => heading * facing;
	}
}
