using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>Finds somebody outside who has time for a chat.</summary>
	internal static class TalkPartner
	{
		/// <summary>Anyone free nearby, else the nearest free person on the same land, or null.</summary>
		internal static CitizenBehaviour Find(CitizenBehaviour speaker)
		{
			if (Reach.Land == null)
				return null;
			float from = Reach.ArcOf(speaker);
			CitizenBehaviour neighbour = null;
			CitizenBehaviour nearest = null;
			float shortest = float.PositiveInfinity;
			int neighbours = 0;
			foreach (var person in WorldObjects.People)
			{
				if (person == null || person == speaker || !IsFree(person))
					continue;
				float walk = Reach.Land.Walk(from, Reach.ArcOf(person));
				if (walk < TalkAction.HaltDistance && Random.Range(0, ++neighbours) == 0)
					neighbour = person;
				if (walk >= shortest)
					continue;
				shortest = walk;
				nearest = person;
			}
			return neighbour != null ? neighbour : nearest;
		}

		internal static bool IsFree(CitizenBehaviour person) =>
			person is Citizen_Civilian { IsInvited: false, Sickness: null, CurrentState: ActionState.Idle } &&
			person.CurrentAction is null or FreeTime { actionPaused: false } &&
			!person.inBuilding && !person.Travel.Riding && CitizenVoices.CanSpeak(person);
	}
}
