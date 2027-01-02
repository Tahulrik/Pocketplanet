using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>Which full waiting rooms somebody has met on this trip, and the door they stand at when all are full.</summary>
	internal sealed class Doorway
	{
		readonly List<TransitStop> refused = new();
		readonly List<TransitStop> others = new();
		TransitStop current;

		/// <summary>Whether every way there leads past a full room.</summary>
		internal bool IsShut { get; private set; }

		internal TravelPlan Plan(Transit transit, CitizenBehaviour person, float from, float to, float unitsPerSecond)
		{
			IsShut = false;
			var plan = transit.Plan(person, from, to, unitsPerSecond);
			if (refused.Count == 0 || !plan.Possible)
				return plan;
			var detour = transit.Plan(person, from, to, unitsPerSecond, refused);
			if (detour.Possible)
				return detour;
			IsShut = true;
			if (others.Count == 0)
				return plan;
			var again = transit.Plan(person, from, to, unitsPerSecond, others);
			return again.Possible ? again : plan;
		}

		internal bool Admits(CitizenBehaviour person, TransitStop stop)
		{
			if (stop.Room.Admits(person, SubwayRide.PartySize(person), Time.time))
				return true;
			if (current != stop)
				Refuse(stop);
			return false;
		}

		internal void Wait(CitizenBehaviour person) => current?.Room.LineUp(person, Time.time);

		/// <summary>Inside at last. The other full rooms stay in mind for the rest of the trip.</summary>
		internal void Enter(CitizenBehaviour person, TransitStop stop)
		{
			current?.Room.StepOut(person);
			refused.Remove(stop);
			others.Clear();
			current = null;
			IsShut = false;
		}

		/// <summary>For a new trip, which starts without a grudge.</summary>
		internal void Forget(CitizenBehaviour person)
		{
			current?.Room.StepOut(person);
			refused.Clear();
			others.Clear();
			current = null;
			IsShut = false;
		}

		void Refuse(TransitStop stop)
		{
			if (!refused.Contains(stop))
				refused.Add(stop);
			current = stop;
			others.Clear();
			foreach (var one in refused)
				if (one != stop)
					others.Add(one);
		}
	}
}
