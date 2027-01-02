using System;
using System.Collections.Generic;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>One party on a train, ship or plane: somebody on an errand, and whoever they bring along.</summary>
	internal sealed class SubwayRide : IRide
	{
		readonly List<SubwayRider> riders = new();
		readonly CitizenAction errand;
		readonly Func<TransitTrip, Vector2> placeOf;
		TransitTrip trip;
		bool isLeaving;

		SubwayRide(CitizenBehaviour lead, Func<TransitTrip, Vector2> placeOf)
		{
			this.placeOf = placeOf;
			Lead = lead;
			errand = lead.CurrentAction;
			riders.Add(new SubwayRider(lead));
			if (PassengerOf(lead) is { } passenger)
				riders.Add(new SubwayRider(passenger));
		}

		internal IReadOnlyList<SubwayRider> Riders => riders;
		internal CitizenBehaviour Lead { get; }
		internal TransitTrip Trip => trip;
		internal bool IsOver => trip.Stage == TripStage.Done;
		public float ExitArc => trip.Exit.Street;

		internal static int PartySize(CitizenBehaviour lead) => PassengerOf(lead) == null ? 1 : 2;

		static CitizenBehaviour PassengerOf(CitizenBehaviour lead) =>
			lead.CurrentAction is PublicServantAction { Passenger: { } passenger } && passenger != null ? passenger : null;

		/// <summary>Null when the trip can't be made any more.</summary>
		internal static SubwayRide Begin(TransitNetwork network, CitizenBehaviour lead, TravelPlan plan,
			Func<TransitTrip, Vector2> placeOf)
		{
			var ride = new SubwayRide(lead, placeOf);
			ride.trip = network.Begin(ride, ride.riders.Count, plan.Board, plan.Exit);
			if (ride.trip == null)
				return null;
			ride.trip.Finished += ride.Surface;
			foreach (var rider in ride.riders)
				rider.Board(ride);
			ride.Move();
			return ride;
		}

		internal void Check(bool mayRide)
		{
			if (IsOver)
				return;
			if (riders.RemoveAll(rider => !rider.Exists) > 0)
			{
				if (riders.Count == 0)
				{
					trip.Cancel();
					return;
				}
				trip.Resize(riders.Count);
			}
			if (isLeaving || trip.IsGoingUp || mayRide && Lead != null && Lead.CurrentAction == errand)
				return;
			isLeaving = true;
			trip.LeaveEarly();
		}

		internal void Move()
		{
			if (IsOver)
				return;
			var position = placeOf(trip);
			foreach (var rider in riders)
				if (rider.Exists)
					rider.MoveTo(position);
		}

		void Surface(TransitTrip finished)
		{
			float arc = Reach.Frame.ToCoord(placeOf(finished)).Arc;
			var street = Reach.Frame.ToWorld(new PlanetCoord(Reach.Land.Shore(arc), 0f));
			foreach (var rider in riders)
				if (rider.Exists)
					rider.Surface(street);
		}
	}
}
