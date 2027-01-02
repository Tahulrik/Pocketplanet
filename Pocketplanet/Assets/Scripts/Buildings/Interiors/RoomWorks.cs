using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	// Carries on the work in every room that is being upgraded, whether or not anyone is looking inside.
	internal sealed class RoomWorks : MonoBehaviour
	{
		readonly List<InteriorRoom> rooms = new();

		public static void Begin(GameHandler game, InteriorRoom room)
		{
			if (!game.TryGetComponent<RoomWorks>(out var works))
				works = game.gameObject.AddComponent<RoomWorks>();
			works.rooms.Add(room);
		}

		void Update()
		{
			for (int i = rooms.Count - 1; i >= 0; i--)
			{
				rooms[i].Work(Time.deltaTime);
				if (!rooms[i].IsUnderConstruction)
					rooms.RemoveAt(i);
			}
		}
	}
}
