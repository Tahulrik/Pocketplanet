using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>The way down to every bunker in reach. It may stand before there is one, and needs no power or water.</summary>
	public sealed partial class BunkerEntrance : Building, ILandmark, ICoversBuildings, IGrows
	{
		const float FirstFrontHeight = 620f;
		static readonly List<BunkerEntrance> entrances = new();
		internal static IReadOnlyList<BunkerEntrance> All => entrances;

		BuildingGrowth growth;
		internal BuildingGrowth Growth => growth ??= new BuildingGrowth(this);
		BuildingGrowth IGrows.Growth => Growth;
		internal override IWorkInProgress Work => Growth.Work ?? base.Work;
		internal override IWorkCover RaiseCover(ScaffoldPurpose purpose) =>
			purpose == ScaffoldPurpose.Upgrade ? Growth.RaiseScaffold() : base.RaiseCover(purpose);

		string IGrows.NextBenefit => "People from further away run to it\nLeads to bunkers further away";
		float IGrows.RoomFrontHeight => FirstFrontHeight;
		Sprite IGrows.FrontAt(int level) => StationFront.Raised("BunkerEntrance", level);
		int IGrows.PriceOf(int level) => BuriedRules.PriceOf(level);
		ArcRange? IGrows.NextReach(float arc) => AlarmedFrom(arc, Growth.Level + 1);
		void IGrows.Grow() => Growth.Raise();

		/// <summary>How far away people still run to it when danger comes.</summary>
		internal float AlarmRange => LevelRules.At(BuriedRules.AlarmRange, Growth.Level);
		internal float CorridorSpan => LevelRules.At(BuriedRules.CorridorSpan, Growth.Level);

		// Nobody runs into a fire, but people below may still leave through one.
		internal bool Open => Ready && !IsOnFire;
		public override bool IsOperational => Ready;

		string ICoversBuildings.Cover => "Shelter";
		bool ICoversBuildings.Covers(Building building) => BuildingNeeds.UsesUtilities(building);
		string ICoversBuildings.ObstacleAt(float arc) => PlanetDistricts.Current is { } city && city.Entrances.LeadsWithin(arc, CorridorSpan).Count == 0 ? "No bunker yet" : null;
		ArcRange IHasRange.ReachedFrom(float arc) => AlarmedFrom(arc, Growth.Level);
		static ArcRange AlarmedFrom(float arc, int level) => Reach.Land.Within(arc, LevelRules.At(BuriedRules.AlarmRange, level));

		void OnEnable() => entrances.Add(this);
		void OnDisable() => entrances.Remove(this);
	}
}
