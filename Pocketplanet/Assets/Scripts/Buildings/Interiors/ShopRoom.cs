using System.Collections.Generic;

namespace Buildings
{
	/// <summary>A room of a shop or restaurant, which adds what the player picked for each of its levels.</summary>
	internal sealed class ShopRoom : WorkplaceRoom, IPickRoom
	{
		static readonly RoomPick[] choices = { RoomPick.Stock, RoomPick.Workers, RoomPick.Happiness };

		readonly RoomPick usual;
		internal RoomPicks Picks { get; private set; } = new();

		/// <param name="usual">What upgrades from before the picks have become.</param>
		public ShopRoom(Building shop, int index, WorkplaceArt art, string name, string activity, RoomPick usual, string first, string second)
			: base(shop, index, art, name, activity, RoomBenefit.Visitors, first, 0, second, 0) => this.usual = usual;

		public IReadOnlyList<RoomPick> Choices => choices;
		public int WorthOf(RoomPick pick) => pick == RoomPick.Stock ? ShopStock.PerPick : 1;
		public int Given(RoomPick pick) => Picks.Count(pick) * WorthOf(pick);
		public override int Bonus => Given(RoomPick.Happiness);

		public bool TryUpgrade(GameHandler game, RoomPick pick)
		{
			if (!TryUpgrade(game))
				return false;
			Picks.Plan(pick);
			return true;
		}

		/// <summary>Takes over from the room that was here while the shop sold something else.</summary>
		internal void Replace(ShopRoom before)
		{
			Picks = before.Picks;
			RestoreLevel(before.Level);
		}

		internal override void RestoreLevel(int level)
		{
			base.RestoreLevel(level);
			ApplyUpgrade();
		}

		protected override void ApplyUpgrade() => Picks.Reach(Level, usual);
	}
}
