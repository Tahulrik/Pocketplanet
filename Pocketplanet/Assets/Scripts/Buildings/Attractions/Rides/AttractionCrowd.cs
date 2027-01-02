using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Shows the people who are inside an attraction on its rides, one turn after the other while their visit lasts.</summary>
	internal sealed class AttractionCrowd : MonoBehaviour
	{
		readonly List<MiniRider> riders = new();
		Building attraction;
		Ride[] rides;
		bool anyActive;

		void Awake()
		{
			attraction = GetComponent<Building>();
			rides = GetComponentsInChildren<Ride>(true);
			RefreshRides();
		}

		internal void RefreshRides()
		{
			anyActive = false;
			foreach (var ride in rides)
				anyActive |= ride.isActiveAndEnabled;
		}

		// After the rides have moved.
		void LateUpdate()
		{
			for (int i = riders.Count - 1; i >= 0; i--)
				if (riders[i].IsOver)
				{
					riders[i].Remove();
					riders.RemoveAt(i);
				}
				else
					riders[i].Advance(Time.deltaTime);
			if (!anyActive)
				return;
			foreach (var visitor in attraction.PeopleInside)
				if (visitor != null && !IsRiding(visitor))
					Board(visitor);
		}

		void Board(GameObject visitor)
		{
			if (!visitor.TryGetComponent(out CitizenBehaviour person) || person.CurrentAction is not AttractionTrip trip)
				return;
			int first = Random.Range(0, rides.Length);
			for (int i = 0; i < rides.Length; i++)
			{
				var ride = rides[(first + i) % rides.Length];
				if (!ride.isActiveAndEnabled || trip.Remaining < ride.Seconds || FreeSeat(ride) is not { } seat)
					continue;
				riders.Add(new MiniRider(visitor, attraction, ride, seat, attraction.GetComponent<RowDepthStyle>()));
				return;
			}
		}

		int? FreeSeat(Ride ride)
		{
			int first = Random.Range(0, ride.Seats);
			for (int i = 0; i < ride.Seats; i++)
			{
				int seat = (first + i) % ride.Seats;
				if (ride.CanBoard(seat) && !IsTaken(ride, seat))
					return seat;
			}
			return null;
		}

		bool IsRiding(GameObject visitor)
		{
			foreach (var rider in riders)
				if (rider.Is(visitor))
					return true;
			return false;
		}

		internal bool HasRider(Ride ride)
		{
			for (int seat = 0; seat < ride.Seats; seat++)
				if (IsTaken(ride, seat))
					return true;
			return false;
		}

		bool IsTaken(Ride ride, int seat)
		{
			foreach (var rider in riders)
				if (rider.Takes(ride, seat))
					return true;
			return false;
		}
	}
}
