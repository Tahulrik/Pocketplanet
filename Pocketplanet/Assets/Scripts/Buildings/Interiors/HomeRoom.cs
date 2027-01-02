using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	public enum RoomKind { Bedroom, Study, LivingRoom, Kitchen }

	/// <summary>A room that adds what the player picked for each of its levels.</summary>
	public sealed class HomeRoom : InteriorRoom, IPickRoom
	{
		static readonly RoomPick[] choices = { RoomPick.People, RoomPick.Happiness };

		public RoomKind Kind { get; }
		internal Building_Normal_Residence Home { private get; set; }
		internal RoomPicks Picks { get; } = new();

		internal HomeRoom(int index, RoomKind kind, string name, string activity, string first, string second)
			: base(index, name, activity, RoomBenefit.Happiness, first, 0, second, 0) => Kind = kind;

		public IReadOnlyList<RoomPick> Choices => choices;
		public int WorthOf(RoomPick pick) => pick == RoomPick.People ? 1 : 2;
		public int Given(RoomPick pick) => Picks.Count(pick) * WorthOf(pick);
		public int Places => Given(RoomPick.People);
		/// <summary>The happiness that everybody gets from a visit, once.</summary>
		public override int Bonus => Given(RoomPick.Happiness);

		public override string UpgradeLock => GodMode.Enabled || Complete || Home == null || Level < HighestFor(WealthStanding.HomeLimit(Home) ?? 0)
			? null : Level == 1 ? "Needs a level 2 job" : "Needs a level 3 job";

		RoomPick UsualPick => Kind == RoomKind.Bedroom ? RoomPick.People : RoomPick.Happiness;

		static int HighestFor(int wealth) => Mathf.Clamp(wealth, 1, MaxLevel);

		public bool TryUpgrade(GameHandler game, RoomPick pick)
		{
			if (!TryUpgrade(game))
				return false;
			Picks.Plan(pick);
			return true;
		}

		// A save from before the picks gets what suits the room.
		protected override void ApplyUpgrade()
		{
			if (Picks.Reach(Level, UsualPick) == RoomPick.People && Home != null)
				Home.Welcome();
		}
	}
}
