using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	/// <summary>Moves one person towards a goal, on foot, by train, ship or plane, without ever leading them into the sea.</summary>
	internal sealed class Traveller
	{
		const float Close = .2f;
		const float ShortWalk = .8f;
		const float PlanInterval = .5f;
		const float LocalSeconds = 20f;

		readonly CitizenBehaviour person;
		readonly Doorway doorway = new();
		readonly CarTrip trip = new();
		Transform goal;
		CitizenBehaviour goalPerson;
		TravelPlan plan;
		float nextPlan;
		float nextTry;
		float localUntil;

		internal Traveller(CitizenBehaviour person) => this.person = person;

		/// <summary>1 or -1 along the rim, or 0 while standing still.</summary>
		internal float Heading { get; private set; }
		internal IRide Ride { get; set; }
		/// <summary>Their own way to get around, or null on foot.</summary>
		internal Vehicle Vehicle { get; set; }
		internal bool Riding => Ride != null;
		/// <summary>Whether they stand outside, with every waiting room on their way full.</summary>
		internal bool IsTurnedAway => doorway.IsShut && !Riding;
		internal bool StaysLocal => Time.time < localUntil;

		/// <summary>One frame of travel.</summary>
		internal TravelResult Step(Transform target, float degrees)
		{
			var land = Reach.Land;
			if (land == null)
				return TravelResult.Unreachable;
			if (Riding || degrees <= 0f)
				return TravelResult.OnTheWay;
			Follow(target);
			float from = Reach.ArcOf(person);
			float to = goalPerson != null ? Reach.ArcOf(goalPerson) : Reach.ArcOf(goal);
			if (land.IsSea(to) && land.Walk(from, to) < Close)
				return TravelResult.Unreachable;
			if (Vehicle != null)
			{
				float distance = Vehicle.Model.Distance(from, to);
				if (float.IsInfinity(distance))
					return TravelResult.Unreachable;
				if (distance > ShortWalk || !land.SameLand(from, to))
				{
					Vehicle.Carry(person, goal, goalPerson);
					return TravelResult.OnTheWay;
				}
			}
			if (land.IsSea(from))
			{
				Walk(from, to, degrees);
				return TravelResult.OnTheWay;
			}
			var car = PrivateCar.Of(person);
			ChooseWay(car, from, to, Distance(degrees) / Time.deltaTime);
			if (trip.IsFetching)
			{
				to = car.Arc;
				if (land.Walk(from, to) <= Close)
				{
					trip.SetOff(car, person, goal);
					nextPlan = 0f;
					return TravelResult.OnTheWay;
				}
			}
			if (!plan.Possible)
				return TravelResult.Unreachable;
			if (!plan.Rides)
				Walk(from, to, degrees);
			else if (land.Walk(from, plan.Board.Street) > Close)
				Walk(from, plan.Board.Street, degrees);
			else
				return GoInside();
			return TravelResult.OnTheWay;
		}

		void ChooseWay(PrivateCar car, float from, float to, float unitsPerSecond)
		{
			bool wasFetching = trip.IsFetching;
			trip.Follow(person.CurrentAction);
			trip.Check(car, from, to);
			if (!trip.IsFetching)
			{
				if (wasFetching || Time.time >= nextPlan)
					Plan(from, to, unitsPerSecond);
				bool shunsRides = StaysLocal && !Reach.Land.SameLand(from, to);
				trip.Decide(car, from, to, shunsRides ? float.PositiveInfinity : plan.Seconds, unitsPerSecond);
				if (trip.IsFetching)
					nextPlan = 0f;
			}
			if (trip.IsFetching && Time.time >= nextPlan)
				Plan(from, car.Arc, unitsPerSecond);
		}

		TravelResult GoInside()
		{
			if (Time.time >= nextTry)
			{
				nextTry = Time.time + PlanInterval;
				if (doorway.Admits(person, plan.Board))
				{
					if (Reach.Transit.Board(person, plan))
						doorway.Enter(person, plan.Board);
					nextPlan = nextTry = 0f;
					return TravelResult.OnTheWay;
				}
				if (!doorway.IsShut)
					nextPlan = nextTry = 0f;
			}
			if (!doorway.IsShut)
				return TravelResult.OnTheWay;
			Heading = 0f;
			doorway.Wait(person);
			return TravelResult.TurnedAway;
		}

		/// <summary>Gives up on travelling for a while, so they find something to do where they are.</summary>
		internal void StayLocal()
		{
			localUntil = Time.time + LocalSeconds;
			doorway.Forget(person);
			goal = null;
		}

		/// <summary>One frame in a fixed direction. False at the shore, where they stay put.</summary>
		internal bool Stroll(float direction, float degrees)
		{
			var land = Reach.Land;
			if (land != null)
			{
				float from = Reach.ArcOf(person);
				if (land.IsSea(from + direction * Distance(degrees)) && !land.IsSea(from))
					return false;
			}
			Turn(direction * degrees);
			return true;
		}

		void Follow(Transform target)
		{
			if (target == goal)
				return;
			goal = target;
			goalPerson = target.GetComponentInParent<CitizenBehaviour>(true);
			nextPlan = nextTry = 0f;
			doorway.Forget(person);
		}

		void Plan(float from, float to, float unitsPerSecond)
		{
			var transit = Reach.Transit;
			plan = transit != null
				? doorway.Plan(transit, person, from, to, unitsPerSecond)
				: TravelPlan.Walk(Reach.Land.Walk(from, to) / unitsPerSecond);
			nextPlan = plan.Possible ? Time.time + PlanInterval : 0f;
		}

		void Walk(float from, float to, float degrees)
		{
			var land = Reach.Land;
			Heading = land.Heading(from, to);
			float left = land.SameLand(from, to) ? land.Walk(from, to) : float.PositiveInfinity;
			float share = Mathf.Min(1f, left / Mathf.Max(1e-6f, Distance(degrees)));
			Turn(Heading * degrees * share);
		}

		static float Distance(float degrees) => degrees * Mathf.Deg2Rad * Reach.Frame.Radius;

		void Turn(float degrees) =>
			person.transform.RotateAround(Planet.PlanetObject.transform.position, Vector3.forward, degrees);
	}
}
