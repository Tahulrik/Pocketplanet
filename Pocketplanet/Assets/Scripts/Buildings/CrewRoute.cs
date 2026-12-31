using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>How a crew gets from its station to a call, and how long that takes.</summary>
	internal readonly struct CrewRoute
	{
		const float FootSpeed = 1.33f;

		static readonly CrewRoute None = new(null, float.PositiveInfinity);

		CrewRoute(Vehicle vehicle, float seconds)
		{
			Vehicle = vehicle;
			Seconds = seconds;
		}

		public Vehicle Vehicle { get; }
		public float Seconds { get; }
		public bool Exists => !float.IsInfinity(Seconds);

		/// <summary>By car if one is free, else on foot, by helicopter, or by train, ship and plane.</summary>
		public static CrewRoute Find(EmergencyStation station, StationFleet fleet, Component target)
		{
			if (Reach.Land == null)
				return new CrewRoute(null, 0f);
			if (fleet.Free(flies: false) is { } car && Reach.IsWithinDrive(station, target, StationFleet.DriveRange))
				return By(car, station, target);
			if (Reach.IsWithinWalk(station, target, station.ServiceRange))
				return new CrewRoute(null, Reach.Land.Walk(Reach.ArcOf(station), Reach.ArcOf(target)) / FootSpeed);
			if (fleet.Free(flies: true) is { } helicopter)
				return By(helicopter, station, target);
			return Reach.JoinedByRide(station, target)
				? new CrewRoute(null, Reach.Transit.Seconds(Reach.ArcOf(station), Reach.ArcOf(target)))
				: None;
		}

		/// <summary>Whether a crew that is already out may take this one too, with what it has.</summary>
		public static bool Allows(EmergencyStation station, CitizenBehaviour crew, Component target)
		{
			if (crew.Travel.Vehicle is not { } vehicle)
				return Reach.IsWithinWalk(station, target, station.ServiceRange) || Reach.JoinedByRide(station, target);
			return vehicle.Model.Flies || Reach.IsWithinDrive(station, target, StationFleet.DriveRange);
		}

		static CrewRoute By(Vehicle vehicle, Component station, Component target) =>
			new(vehicle, vehicle.Model.Distance(Reach.ArcOf(station), Reach.ArcOf(target)) / vehicle.Model.Speed);
	}
}
