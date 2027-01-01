using System.Collections.Generic;
using System.Linq;
using Saving;

namespace Buildings
{
	public partial class InteriorRoom
	{
		internal static void Save(IReadOnlyList<InteriorRoom> rooms, SavedValues to)
		{
			to.Set("rooms", rooms.Select(room => room.Level));
			to.Set("roomWork", rooms.Select(room => room.IsUnderConstruction && room.rebuilding == null ? room.Progress : -1f));
		}

		internal static void Load(IReadOnlyList<InteriorRoom> rooms, SavedValues from, GameHandler game)
		{
			var levels = from.Wholes("rooms");
			var work = from.Numbers("roomWork");
			for (int i = 0; i < rooms.Count && i < levels.Length; i++)
			{
				rooms[i].RaiseTo(levels[i]);
				if (i < work.Length && work[i] >= 0f)
					rooms[i].Resume(game, work[i]);
			}
		}

		// Repeats the upgrades, so each benefit is given by the code that always gives it.
		void RaiseTo(int level)
		{
			while (Level < level && !Complete)
			{
				Level++;
				ApplyUpgrade();
			}
		}

		void Resume(GameHandler game, float progress)
		{
			if (Complete || IsUnderConstruction)
				return;
			IsUnderConstruction = true;
			worked = progress * WorkNeeded;
			RoomWorks.Begin(game, this);
		}
	}
}
