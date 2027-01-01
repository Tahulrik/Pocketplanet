using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>Picks what somebody does with a little time of their own.</summary>
	internal static class Pastime
	{
		const float SightChance = .65f;

		internal static FreeTime For(CitizenBehaviour person) =>
			Random.value < SightChance && Sights.Near(person) is { } view
				? new Sightseeing(person, view, Random.Range(3f, 6f))
				: new IdleMovement(person, Random.Range(5f, 12f));
	}
}
