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

		readonly CitizenBehaviour person;
		Transform goal;
		CitizenBehaviour goalPerson;
		TravelPlan plan;
		float nextPlan;

		internal Traveller(CitizenBehaviour person) => this.person = person;

		/// <summary>1 or -1 along the rim, or 0 while standing still.</summary>
		internal float Heading { get; private set; }
		internal IRide Ride { get; set; }
		/// <summary>Their own way to get around, or null on foot.</summary>
		internal Vehicle Vehicle { get; set; }
		internal bool Riding => Ride != null;

		/// <summary>One frame of travel. False when there is no way to the target.</summary>
		internal bool Step(Transform target, float degrees)
		{
			var land = Reach.Land;
			if (land == null)
				return false;
			if (Riding || degrees <= 0f)
				return true;
			Follow(target);
			float from = Reach.ArcOf(person);
			float to = goalPerson != null ? Reach.ArcOf(goalPerson) : Reach.ArcOf(goal);
			if (land.IsSea(to) && land.Walk(from, to) < Close)
				return false;
			if (Vehicle != null)
			{
				float distance = Vehicle.Model.Distance(from, to);
				if (float.IsInfinity(distance))
					return false;
				if (distance > ShortWalk || !land.SameLand(from, to))
				{
					Vehicle.Carry(person, goal, goalPerson);
					return true;
				}
			}
			if (land.IsSea(from))
			{
				Walk(from, to, degrees);
				return true;
			}
			if (Time.time >= nextPlan)
				Plan(from, to, Distance(degrees) / Time.deltaTime);
			if (!plan.Possible)
				return false;
			if (!plan.Rides)
				Walk(from, to, degrees);
			else if (land.Walk(from, plan.Board.Street) > Close)
				Walk(from, plan.Board.Street, degrees);
			else if (!Reach.Transit.Board(person, plan))
				nextPlan = 0f;
			return true;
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
			nextPlan = 0f;
		}

		void Plan(float from, float to, float unitsPerSecond)
		{
			var transit = Reach.Transit;
			plan = transit != null
				? transit.Plan(person, from, to, unitsPerSecond)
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
