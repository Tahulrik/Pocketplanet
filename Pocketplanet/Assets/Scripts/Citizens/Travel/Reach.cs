using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>The one place that knows whether somebody can get somewhere.</summary>
	internal static class Reach
	{
		const float Overseas = 1e5f;
		const float SamePlace = .01f;
		static IPlanet planet;
		static LandMap land;
		static LandMap roads;

		internal static LandMap Land
		{
			get
			{
				Refresh();
				return land;
			}
		}

		/// <summary>The same for vehicles, which cross every bridge.</summary>
		internal static LandMap Roads
		{
			get
			{
				Refresh();
				return roads;
			}
		}

		static void Refresh()
		{
			var current = PlanetHost.Active != null ? PlanetHost.Active.Planet : null;
			if (current == planet)
				return;
			planet = current;
			land = planet == null ? null : new LandMap(planet.Surface.Profile);
			roads = planet == null ? null : new LandMap(planet.Surface.Profile);
		}

		internal static PlanetFrame Frame => Land == null ? null : planet.Frame;
		internal static Transit Transit => PlanetDistricts.Current != null ? PlanetDistricts.Current.Transit : null;

		/// <summary>Where they are, or where they will get off while they ride.</summary>
		internal static float ArcOf(Component thing)
		{
			if (thing.TryGetComponent<CitizenBehaviour>(out var person) && person.Travel.Ride is { } ride)
				return ride.ExitArc;
			return Frame.ToCoord(thing.transform.position).Arc;
		}

		/// <summary>Whether it is still where something was set up for it.</summary>
		internal static bool StandsAt(Component thing, float arc) =>
			Mathf.Abs(ArcRange.SignedDelta(arc, ArcOf(thing), Frame.Circumference)) < SamePlace;

		internal static bool SameLand(Component a, Component b) => Land == null || Land.SameLand(ArcOf(a), ArcOf(b));

		/// <summary>The same for a vehicle, which crosses every bridge.</summary>
		internal static bool IsWithinDrive(Component from, Component target, float distance) =>
			Roads == null || Roads.Walk(ArcOf(from), ArcOf(target)) <= distance;

		/// <summary>Whether no sea lies between them, not even one with a bridge.</summary>
		internal static bool SameContinent(Component a, Component b) =>
			Land == null || Land.ContinentAt(ArcOf(a)) == Land.ContinentAt(ArcOf(b));

		/// <summary>Whether trains, ships or planes join their continents.</summary>
		internal static bool JoinedByRide(Component a, Component b) =>
			!SameContinent(a, b) && Transit is { } transit && transit.Joins(ArcOf(a), ArcOf(b));

		/// <summary>Whether it lies on the same land, no further away than this on foot.</summary>
		internal static bool IsWithinWalk(Component from, Component target, float distance) =>
			Land == null || Land.Walk(ArcOf(from), ArcOf(target)) <= distance;

		internal static bool CanReach(CitizenBehaviour person, Component target) =>
			HasRoute(person, target, respectRefusal: true);

		// A full waiting room postpones the commute. An alarm can cut it off altogether.
		internal static bool CanCommute(CitizenBehaviour person, Component target) =>
			HasRoute(person, target, respectRefusal: false);

		static bool HasRoute(CitizenBehaviour person, Component target, bool respectRefusal)
		{
			if (target == null)
				return false;
			if (person.Travel.Vehicle is { } vehicle)
				return !float.IsInfinity(vehicle.Model.Distance(ArcOf(person), ArcOf(target)));
			if (SameLand(person, target) || ByCar(person, target))
				return true;
			return (!respectRefusal || !person.Travel.StaysLocal) && Transit is { } transit
				&& transit.MayRide(person) && ByRide(transit, person, target);
		}

		/// <summary>Whether they can walk to their own car and drive there.</summary>
		internal static bool ByCar(Component person, Component target) =>
			PrivateCar.Of(person) is { } car && car.CanDrive(ArcOf(person), ArcOf(target));

		/// <summary>Whether a ride leads there, or to their own car, which does.</summary>
		static bool ByRide(Transit transit, Component from, Component target) =>
			transit.Connects(ArcOf(from), ArcOf(target))
				|| PrivateCar.Of(from) is { } car && car.CanDriveAfterRide(ArcOf(from), ArcOf(target));

		/// <summary>Whether a way exists, even when an alarm keeps people from using it right now.</summary>
		internal static bool Connected(Component from, Component target) =>
			target != null && (SameLand(from, target) || ByCar(from, target) || Transit is { } transit && ByRide(transit, from, target));

		/// <summary>For comparing targets only: a ride takes longer than any walk on the same land, and a slow one longer than a quick one.</summary>
		internal static float Remoteness(Component from, Component target)
		{
			if (from is CitizenBehaviour { Travel: { Vehicle: { } vehicle } })
				return vehicle.Model.Distance(ArcOf(from), ArcOf(target));
			if (SameLand(from, target))
				return (from.transform.position - target.transform.position).sqrMagnitude;
			return Overseas + (Transit?.Seconds(ArcOf(from), ArcOf(target)) ?? 0f);
		}
	}
}
