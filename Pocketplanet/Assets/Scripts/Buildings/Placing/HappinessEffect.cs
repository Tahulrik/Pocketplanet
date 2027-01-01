using System.Collections.Generic;

namespace Buildings
{
	/// <summary>Factories and plants, which bother the people who live nearby, and everything that would change the mood in a new home.</summary>
	internal sealed class HappinessEffect : IEffectRule
	{
		public void OnOthers(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not IBadNeighbour neighbour)
				return;
			foreach (var building in city)
				if (building is Building_Normal_Residence)
					Add(building, -NeighbourNuisance.ExtraAt(Citizens.Reach.ArcOf(building), neighbour, candidate.Arc), found);
		}

		public void OnItself(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not Building_Normal_Residence)
				return;
			int abandoned = GameHandler.Instance != null ? GameHandler.Instance.AbandonedLots.Unhappiness(candidate.Position) : 0;
			Add(null, ShopAppeal.Bonus(ShopAppeal.KindsAt(candidate.Arc)) - NeighbourNuisance.At(candidate.Arc) - abandoned, found);
		}

		static void Add(Building target, int change, List<BuildingEffect> found)
		{
			if (change != 0)
				found.Add(Change(target, change));
		}

		// People keep what they have felt, so nothing is undone when the building goes away again.
		internal static BuildingEffect Change(Building target, int change) =>
			new(target, EffectKind.Happiness, Signed(change), change > 0);

		static string Signed(int change) => $"{(change > 0 ? "+" : "−")}{System.Math.Abs(change)}";
	}
}
