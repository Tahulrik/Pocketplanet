using UnityEngine;

namespace Buildings
{
	/// <summary>A plane only stands at its airport, ready to leave. In the air the small one is shown.</summary>
	internal sealed class PlaneApproach : VesselApproach
	{
		readonly Vector2 stand;

		public PlaneApproach(Vector2 stand) => this.stand = stand;

		public override VesselPose? PoseAt(PairRoute route, Terminal terminal)
		{
			if (route.Vehicle.At == null || route.Vehicle.At != route.StopOf(terminal))
				return null;
			return new VesselPose(stand, 1f, Vector2.Dot(route.WayOutOf(terminal), terminal.transform.right) >= 0f ? 1 : -1);
		}
	}
}
