using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>A building that sends one ship or plane back and forth to another of its kind.</summary>
	public abstract class Terminal : GrowingLandmark
	{
		static readonly List<Terminal> terminals = new();
		internal static IReadOnlyList<Terminal> All => terminals;

		[SerializeField] Sprite miniature;

		// It keeps running without power, and while it burns, so the crew sent to save it can still arrive.
		internal bool Open => Ready;
		public override bool IsOperational => Ready;

		/// <summary>What it adds to the ship or plane it shares with another.</summary>
		internal int ExtraSeats => LevelRules.SeatsPerLevel * (Level - 1);
		internal override string NextBenefit => $"{Vehicle} +{LevelRules.SeatsPerLevel} seats";

		internal Sprite Miniature => miniature;
		internal abstract string Vehicle { get; }
		internal abstract string NoPartner { get; }
		/// <summary>In front of the planet's map, or in front of everything on the surface.</summary>
		internal abstract int MiniatureOrder { get; }

		internal PairRoute Route => PlanetDistricts.Current != null ? PlanetDistricts.Current.Transit.RouteOf(this) : null;

		internal ArcRange ReservedRange(IPlanet planet) => ArcRange.Centered(
			planet.Frame.ToCoord(transform.position).Arc, PlanetFootprint.For(gameObject).Width, planet.Frame.Circumference);

		void OnEnable() => terminals.Add(this);
		void OnDisable() => terminals.Remove(this);
	}
}
