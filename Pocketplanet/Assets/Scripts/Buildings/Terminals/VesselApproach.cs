using UnityEngine;

namespace Buildings
{
	/// <summary>Where the full-size ship or plane is beside its terminal. The other way than out is -1.</summary>
	internal readonly struct VesselPose
	{
		public VesselPose(Vector2 place, float size, int facing)
		{
			Place = place;
			Size = size;
			Facing = facing;
		}

		public Vector2 Place { get; }
		public float Size { get; }
		public int Facing { get; }
	}

	internal abstract class VesselApproach
	{
		/// <summary>Null while the small one is shown.</summary>
		public abstract VesselPose? PoseAt(PairRoute route, Terminal terminal);
	}
}
