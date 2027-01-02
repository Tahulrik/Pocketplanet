using System;
using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>Everyone who travels on one network.</summary>
	internal sealed class RideList
	{
		readonly TransitNetwork network;
		readonly Predicate<CitizenBehaviour> mayRide;
		readonly Func<TransitTrip, Vector2> placeOf;
		readonly List<SubwayRide> rides = new();

		internal RideList(TransitNetwork network, Predicate<CitizenBehaviour> mayRide, Func<TransitTrip, Vector2> placeOf)
		{
			this.network = network;
			this.mayRide = mayRide;
			this.placeOf = placeOf;
		}

		internal IReadOnlyList<SubwayRide> All => rides;

		internal bool Board(CitizenBehaviour person, TravelPlan plan)
		{
			var ride = SubwayRide.Begin(network, person, plan, placeOf);
			if (ride == null)
				return false;
			rides.Add(ride);
			return true;
		}

		internal void Advance(float seconds)
		{
			foreach (var ride in rides)
				ride.Check(mayRide(ride.Lead));
			network.Advance(seconds);
			foreach (var ride in rides)
				ride.Move();
			rides.RemoveAll(ride => ride.IsOver);
		}
	}
}
