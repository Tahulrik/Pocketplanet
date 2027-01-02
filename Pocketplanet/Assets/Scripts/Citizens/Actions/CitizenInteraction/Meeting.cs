using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A special guest stops somebody on the street and makes their day.</summary>
	internal sealed class Meeting : TalkAction
	{
		const float Shortest = 5f, Longest = 8f;
		const float FarthestWalk = 12f;

		readonly Citizen_Guest guest;

		internal Meeting(Citizen_Guest guest, CitizenBehaviour person) : base(guest, person, Random.Range(Shortest, Longest)) =>
			this.guest = guest;

		/// <summary>The nearest person with time who hasn't met this guest yet, or null.</summary>
		internal static CitizenBehaviour FindPerson(Citizen_Guest guest)
		{
			if (Reach.Land == null)
				return null;
			float from = Reach.ArcOf(guest);
			CitizenBehaviour nearest = null;
			float shortest = FarthestWalk;
			foreach (var person in WorldObjects.People)
			{
				if (person == null || guest.Stay.HasMet(person) || !TalkPartner.IsFree(person))
					continue;
				float walk = Reach.Land.Walk(from, Reach.ArcOf(person));
				if (walk >= shortest)
					continue;
				shortest = walk;
				nearest = person;
			}
			return nearest;
		}

		protected override CitizenBehaviour FindOther() => FindPerson(guest);
		protected override void Conclude(CitizenBehaviour person) => guest.Meet(person);
	}
}
