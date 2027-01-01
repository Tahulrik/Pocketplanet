using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;

namespace Buildings
{
	/// <summary>The way down to every bunker in reach. It needs no power or water.</summary>
	public sealed class BunkerEntrance : Building, ILandmark, ICoversBuildings
	{
		/// <summary>How far away people still run to it when danger comes.</summary>
		internal const float AlarmRange = 3.5f;
		static readonly List<BunkerEntrance> entrances = new();
		internal static IReadOnlyList<BunkerEntrance> All => entrances;

		// Nobody runs into a fire, but people below may still leave through one.
		internal bool Open => Ready && !IsOnFire;
		public override bool IsOperational => Ready;

		internal override PlacementReason ObjectionTo(PlacementResult plot) =>
			plot.IsValid && PlanetDistricts.Current is { } districts && districts.Entrances.LeadsFrom(plot.Range.Center).Count == 0
				? PlacementReason.NoBunker : plot.Reason;

		string ICoversBuildings.Cover => "Shelter";
		bool ICoversBuildings.Covers(Building building) => BuildingNeeds.UsesUtilities(building);
		ArcRange IHasRange.ReachedFrom(float arc) => Reach.Land.Within(arc, AlarmRange);

		void OnEnable() => entrances.Add(this);
		void OnDisable() => entrances.Remove(this);
	}
}
