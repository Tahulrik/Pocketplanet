using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Sends one visitor outdoors whenever a seat is free and there is time left to use it.
	internal sealed class Outings
	{
		readonly IReadOnlyList<BeachDay> days;
		readonly OutdoorSeats seats;
		readonly CitizenBehaviour person;
		BeachDay day;
		int seat;

		public GameObject Visitor { get; }
		public float Time { get; private set; }
		public bool IsOut => day != null;
		public int Seat => seat;
		public float Progress => IsOut ? Time / day.Duration : 0f;
		public (Vector2 Position, bool FacingLeft, BeachMove Move) Now => day.At(Time);

		public Outings(GameObject visitor, IReadOnlyList<BeachDay> days, OutdoorSeats seats)
		{
			this.days = days;
			this.seats = seats;
			Visitor = visitor;
			person = visitor.GetComponent<CitizenBehaviour>();
		}

		public void Advance(float seconds)
		{
			if (!IsOut && !TryGoOut())
				return;
			Time += seconds;
			if (Time >= day.Duration)
				GoIn();
		}

		public void GoIn()
		{
			if (!IsOut)
				return;
			seats.Release(seat);
			day = null;
		}

		bool TryGoOut()
		{
			if (person.CurrentAction is not ResortVisit visit || !seats.TryTake(out seat))
				return false;
			if (visit.Remaining < days[seat].Duration)
			{
				seats.Release(seat);
				return false;
			}
			day = days[seat];
			Time = 0f;
			return true;
		}
	}
}
