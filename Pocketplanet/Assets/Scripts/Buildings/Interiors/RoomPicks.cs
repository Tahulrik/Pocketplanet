using System;
using System.Collections.Generic;

namespace Buildings
{
	/// <summary>What the player can let one upgrade of a room add. The numbers are saved.</summary>
	public enum RoomPick { People = 1, Happiness = 2, Stock = 3, Workers = 4 }

	/// <summary>A room whose upgrades add what the player picks.</summary>
	public interface IPickRoom
	{
		IReadOnlyList<RoomPick> Choices { get; }
		/// <summary>How much one pick of this adds.</summary>
		int WorthOf(RoomPick pick);
		/// <summary>How much this room adds of it with all its picks.</summary>
		int Given(RoomPick pick);
		bool TryUpgrade(GameHandler game, RoomPick pick);
	}

	/// <summary>The picks of one room: one for each level above the first, and one for the work under way.</summary>
	internal sealed class RoomPicks
	{
		const int Levels = InteriorRoom.MaxLevel - 1;
		public const int WrittenValues = Levels + 1;

		readonly List<RoomPick> made = new();
		RoomPick? next;

		public int Count(RoomPick kind)
		{
			int count = 0;
			foreach (var pick in made)
				if (pick == kind)
					count++;
			return count;
		}

		public void Plan(RoomPick pick) => next = pick;
		public void DropPlan() => next = null;

		/// <summary>Makes the pick for a new level, and returns it. Loading repeats the upgrades, whose picks are known then.</summary>
		public RoomPick? Reach(int level, RoomPick usual)
		{
			if (made.Count >= level - 1)
				return null;
			var pick = next ?? usual;
			next = null;
			while (made.Count < level - 1)
				made.Add(pick);
			return pick;
		}

		/// <summary>Takes away the picks of the levels above this one.</summary>
		public void FallTo(int level)
		{
			if (made.Count > level - 1)
				made.RemoveRange(level - 1, made.Count - (level - 1));
		}

		public IEnumerable<int> Write()
		{
			for (int i = 0; i < Levels; i++)
				yield return i < made.Count ? (int)made[i] : 0;
			yield return next.HasValue ? (int)next.Value : 0;
		}

		/// <summary>Reads the picks of one of several rooms that were written one after the other.</summary>
		public void Read(int[] written, int room)
		{
			int start = room * WrittenValues;
			if (start + WrittenValues > written.Length)
				return;
			made.Clear();
			for (int i = 0; i < Levels && Parse(written[start + i]) is { } pick; i++)
				made.Add(pick);
			next = Parse(written[start + Levels]);
		}

		static RoomPick? Parse(int number) => Enum.IsDefined(typeof(RoomPick), number) ? (RoomPick)number : null;
	}
}
