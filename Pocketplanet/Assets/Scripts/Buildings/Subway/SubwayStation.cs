using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	public sealed class SubwayStation : GrowingLandmark, IDeepFoundation
	{
		static readonly List<SubwayStation> stations = new();
		internal static IReadOnlyList<SubwayStation> All => stations;

		// Trains keep running without power, and while it burns, so the crew sent to save it can still arrive.
		internal bool Open => Ready;
		public override bool IsOperational => Ready;

		internal int ExtraCarriages => Level - 1;
		internal float StairSeconds => LevelRules.At(LevelRules.StairSeconds, Level);

		internal override string NextBenefit
		{
			get
			{
				string stairs = $"Stairs {(1f - LevelRules.At(LevelRules.StairSeconds, Level + 1) / StairSeconds) * 100f:0}% faster";
				bool canLengthen = PlanetDistricts.Current is not { } city || city.Subway.ExtraCarriages < LevelRules.MostExtraCarriages;
				return stairs + (canLengthen ? "\nTrains 1 carriage longer" : "\nTrains are at their longest");
			}
		}

		readonly List<GameObject> waiting = new();
		static Subway Line => PlanetDistricts.Current != null ? PlanetDistricts.Current.Subway : null;
		internal TransitStop Stop => Line?.StopOf(this);
		internal override WaitingRoom WaitingRoom => Stop?.Room;

		internal override IReadOnlyList<GameObject> Occupants
		{
			get
			{
				waiting.Clear();
				if (Stop is { } stop)
					WaitingPeople.Collect(Line.Rides, stop, waiting);
				return waiting;
			}
		}

		void OnEnable() => stations.Add(this);
		void OnDisable() => stations.Remove(this);
	}
}
