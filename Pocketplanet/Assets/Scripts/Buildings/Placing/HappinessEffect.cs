using System.Collections.Generic;

namespace Buildings
{
	/// <summary>Smoke from factories and the sight of abandoned plots, which bother the people who live nearby.</summary>
	internal sealed class HappinessEffect : IEffectRule
	{
		const string Name = "Happiness";

		public void OnOthers(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not Factory factory)
				return;
			foreach (var building in city)
				if (building is Building_Normal_Residence)
					Add(building, factory.ExtraSmokeAt(Citizens.Reach.ArcOf(building), candidate.Arc), found);
		}

		public void OnItself(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not Building_Normal_Residence)
				return;
			int abandoned = GameHandler.Instance != null ? GameHandler.Instance.AbandonedLots.Unhappiness(candidate.Position) : 0;
			Add(null, Factory.SmokeAt(candidate.Arc) + abandoned, found);
		}

		static void Add(Building target, int lost, List<BuildingEffect> found)
		{
			if (lost > 0)
				found.Add(new BuildingEffect(target, EffectKind.Happiness, $"{Name} −{lost}", false, $"{Name} +{lost}"));
		}
	}
}
