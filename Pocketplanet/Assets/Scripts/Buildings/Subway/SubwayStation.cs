using System.Collections.Generic;
using PocketPlanet.Planet;

namespace Buildings
{
	public sealed class SubwayStation : Building, ILandmark, IDeepFoundation
	{
		static readonly List<SubwayStation> stations = new();
		internal static IReadOnlyList<SubwayStation> All => stations;

		// Trains keep running without power, and while it burns, so the crew sent to save it can still arrive.
		internal bool Open => Ready;
		public override bool IsOperational => Ready;

		void OnEnable() => stations.Add(this);
		void OnDisable() => stations.Remove(this);
	}
}
