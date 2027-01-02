using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	internal static class WaitingPeople
	{
		/// <summary>Fills the list with everyone who holds a place in this stop's waiting room.</summary>
		internal static void Collect(IReadOnlyList<SubwayRide> rides, TransitStop stop, List<GameObject> found)
		{
			found.Clear();
			foreach (var ride in rides)
				if (ride.Trip.From == stop && !ride.Trip.IsGoingUp && ride.Trip.Stage is TripStage.Stairs or TripStage.Waiting)
					foreach (var rider in ride.Riders)
						if (rider.Exists)
							found.Add(rider.Person.gameObject);
		}
	}
}
