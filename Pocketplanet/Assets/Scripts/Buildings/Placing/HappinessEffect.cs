using System.Collections.Generic;

namespace Buildings
{
	/// <summary>Smoke from factories, which bothers the people who live nearby, and everything that would change the mood in a new home.</summary>
	internal sealed class HappinessEffect : IEffectRule
	{
		const string Name = "Happiness";

		public void OnOthers(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not Factory factory)
				return;
			foreach (var building in city)
				if (building is Building_Normal_Residence)
					Add(building, -factory.ExtraSmokeAt(Citizens.Reach.ArcOf(building), candidate.Arc), found);
		}

		public void OnItself(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not Building_Normal_Residence)
				return;
			int abandoned = GameHandler.Instance != null ? GameHandler.Instance.AbandonedLots.Unhappiness(candidate.Position) : 0;
			Add(null, ShopAppeal.Bonus(ShopAppeal.KindsAt(candidate.Arc)) - Factory.SmokeAt(candidate.Arc) - abandoned, found);
		}

		static void Add(Building target, int change, List<BuildingEffect> found)
		{
			if (change != 0)
				found.Add(Change(target, change));
		}

		internal static BuildingEffect Change(Building target, int change) =>
			new(target, EffectKind.Happiness, Label(change), change > 0, Label(-change));

		static string Label(int change) => $"{Name} {(change > 0 ? "+" : "−")}{System.Math.Abs(change)}";
	}
}
