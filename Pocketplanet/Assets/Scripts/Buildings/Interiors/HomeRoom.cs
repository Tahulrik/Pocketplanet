using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	public enum RoomKind { Bedroom, Study, LivingRoom, Kitchen }

	/// <summary>What the player can let one upgrade of a home room add.</summary>
	public enum RoomPick { People = 1, Happiness = 2 }

	/// <summary>A room that adds what the player picked for each of its levels, as far as the people living there are wealthy enough.</summary>
	public sealed class HomeRoom : InteriorRoom
	{
		public const int PeoplePerPick = 1;
		public const int HappinessPerPick = 2;

		readonly List<RoomPick> picks = new();
		RoomPick? next;

		public RoomKind Kind { get; }
		internal Building_Normal_Residence Home { private get; set; }

		internal HomeRoom(int index, RoomKind kind, string name, string activity, string first, string second)
			: base(index, name, activity, RoomBenefit.Happiness, first, 0, second, 0) => Kind = kind;

		/// <summary>One for each level above the first.</summary>
		public IReadOnlyList<RoomPick> Picks => picks;
		public int Places => Counting(RoomPick.People) * PeoplePerPick;
		/// <summary>The happiness that everybody gets from a visit, once.</summary>
		public override int Bonus => Counting(RoomPick.Happiness) * HappinessPerPick;

		public override string UpgradeLock => Complete || Home == null || Level < HighestFor(WealthStanding.HomeLimit(Home) ?? 0)
			? null : Level == 1 ? "Needs a level 2 job" : "Needs a level 3 job";

		RoomPick UsualPick => Kind == RoomKind.Bedroom ? RoomPick.People : RoomPick.Happiness;

		static int HighestFor(int wealth) => Mathf.Clamp(wealth, 1, MaxLevel);

		int Counting(RoomPick kind)
		{
			int count = 0;
			foreach (var pick in picks)
				if (pick == kind)
					count++;
			return count;
		}

		public bool TryUpgrade(GameHandler game, RoomPick pick)
		{
			if (!TryUpgrade(game))
				return false;
			next = pick;
			return true;
		}

		/// <summary>People who got poorer lose what their level doesn't allow any more, for good.</summary>
		internal void Drop(int wealth)
		{
			int highest = HighestFor(wealth);
			if (IsUnderConstruction && Level >= highest)
			{
				StopWork();
				next = null;
				PayBack(GameHandler.Instance);
			}
			if (Level <= highest)
				return;
			Level = highest;
			picks.RemoveRange(Level - 1, picks.Count - (Level - 1));
		}

		// Loading repeats the upgrades, whose picks are known then. A save from before the picks gets what suits the room.
		protected override void ApplyUpgrade()
		{
			if (picks.Count >= Level - 1)
				return;
			var pick = next ?? UsualPick;
			next = null;
			picks.Add(pick);
			if (pick == RoomPick.People && Home != null)
				Home.Welcome();
		}

		// It was theirs already, so it comes back even when the vaults are full.
		static void PayBack(GameHandler game)
		{
			if (!game.UnlimitedFunds)
				game.AddGamePoints(Price);
		}

		internal IEnumerable<int> Write()
		{
			for (int i = 0; i < MaxLevel - 1; i++)
				yield return i < picks.Count ? (int)picks[i] : 0;
			yield return next.HasValue ? (int)next.Value : 0;
		}

		internal const int WrittenValues = MaxLevel;

		internal void Read(System.ReadOnlySpan<int> written)
		{
			picks.Clear();
			for (int i = 0; i < MaxLevel - 1 && written[i] > 0; i++)
				picks.Add((RoomPick)written[i]);
			next = written[MaxLevel - 1] > 0 ? (RoomPick)written[MaxLevel - 1] : null;
		}
	}
}
