using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Actions;
using UnityEngine;

internal sealed class ParkVisitors
{
	readonly List<CitizenPortrait> guests = new();
	readonly Transform parent;
	readonly ParkBuilding park;

	internal ParkVisitors(Transform parent, ParkBuilding park)
	{
		this.parent = parent;
		this.park = park;
	}

	internal int Count => guests.Count;

	internal void Refresh()
	{
		for (int i = Count - 1; i >= 0; i--)
		{
			var person = guests[i].Person;
			if (person && person.CurrentAction is AttractionTrip && park.PeopleInside.Contains(person.gameObject))
				continue;
			Object.Destroy(guests[i].Root.gameObject);
			guests.RemoveAt(i);
		}
		foreach (var visitor in park.PeopleInside)
		{
			if (!visitor || !visitor.TryGetComponent<CitizenBehaviour>(out var person)
				|| person.CurrentAction is not AttractionTrip || Present(person))
				continue;
			guests.Add(new CitizenPortrait(parent, person, null));
		}
	}

	bool Present(CitizenBehaviour person)
	{
		foreach (var guest in guests)
			if (guest.Person == person)
				return true;
		return false;
	}

	internal void Walk()
	{
		for (int i = 0; i < Count; i++)
		{
			var body = guests[i].Root;
			float distance = (Time.time * 64 + i * 307) % 1520;
			float side = i % 2 == 0 ? 1 : -1;
			float y = 195 - i / 2 % (park.Plan.Count / 2) * 380;
			float walk = Mathf.Min(365, Mathf.PingPong(distance, 760));
			body.anchoredPosition = new Vector2(side * (walk + 14), y + Mathf.Abs(Mathf.Sin(distance * .11f)) * (walk < 365 ? 5 : 0));
			body.localScale = new Vector3(side * (distance < 760 ? 1 : -1), 1, 1) * .37f;
		}
	}
}
