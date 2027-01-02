using UnityEngine;

namespace Buildings
{
	/// <summary>
	/// A ship follows the rim beside its harbor. It comes closer as it reaches the rim: the small one
	/// on the map grows until this one takes over, and this one grows until it has its own size.
	/// </summary>
	internal sealed class ShipApproach : VesselApproach
	{
		internal const float HalfLength = .55f;
		const float SmallestSize = .65f;
		const float SizeAtRim = .75f;
		const float GrowthOnRim = 1.2f;
		const float GrowthOnMap = 1.5f;

		readonly Vector2 berth;

		public ShipApproach(Vector2 berth) => this.berth = berth;

		public static float SizeOnMap(float fromRim) => Mathf.SmoothStep(SizeAtRim, SmallestSize, fromRim / GrowthOnMap);

		public override VesselPose? PoseAt(PairRoute route, Terminal terminal)
		{
			float distance = route.DistanceTo(terminal);
			float approach = route.ApproachTo(terminal);
			if (distance > approach || (route.Course.StaysOnRim && distance == approach && terminal == route.Second))
				return null;
			return new VesselPose(berth + Vector2.right * distance, SizeAt(distance, approach),
				route.IsHeadingFor(terminal) ? -1 : 1);
		}

		static float SizeAt(float distance, float approach)
		{
			float growth = Mathf.Min(GrowthOnRim, approach);
			return growth <= 0f ? 1f : Mathf.SmoothStep(SizeAtRim, 1f, (approach - distance) / growth);
		}
	}
}
