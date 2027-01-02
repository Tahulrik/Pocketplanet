using System.Collections.Generic;
using UnityEngine;

namespace Citizens
{
	/// <summary>One person on the way: hidden and out of reach until they are back on the street.</summary>
	internal sealed class SubwayRider
	{
		readonly List<Collider2D> hidden = new();

		internal SubwayRider(CitizenBehaviour person) => Person = person;

		internal CitizenBehaviour Person { get; }
		internal bool Exists => Person != null;

		internal void Board(IRide ride)
		{
			Person.Travel.Ride = ride;
			Person.inBuilding = true;
			foreach (var collider in Person.GetComponentsInChildren<Collider2D>())
			{
				if (!collider.enabled)
					continue;
				collider.enabled = false;
				hidden.Add(collider);
			}
			Person.SetPersonActive(false);
		}

		internal void MoveTo(Vector2 position)
		{
			var body = Person.transform;
			body.position = new Vector3(position.x, position.y, body.position.z);
			if (Person.Travel.Riding)
				Person.SetPersonActive(false);
			if (IsFainted)
				Person.stats.StayAsleep();
		}

		internal void Surface(Vector2 position)
		{
			MoveTo(position);
			Person.Travel.Ride = null;
			Person.inBuilding = false;
			Person.SetPersonActive(true);
			foreach (var collider in hidden)
				if (collider != null)
					collider.enabled = true;
			if (IsFainted && Person.anim.isInitialized)
				Person.anim.SetBool("Stunned", true);
		}

		bool IsFainted => Person.stats.CurrentStatus == Status.Incapacitated;
	}
}
