using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	/// <summary>Each plus is a wealth level that the neighbours would then be enough for. Until they are, it counts them.</summary>
	internal sealed class WealthEffect : IEffectRule
	{
		const string Name = "Wealth";

		public void OnOthers(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not Building supporter)
				return;
			foreach (var building in city)
				if (WealthRules.Supports(supporter, building) && IsNear(building, candidate.Position))
					Add(building, building, Supporters(building, building.transform.position, city), 1, found);
		}

		public void OnItself(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is Building building)
				Add(null, building, 0, Supporters(building, candidate.Position, city), found);
		}

		static void Add(Building target, Building building, int before, int added, List<BuildingEffect> found)
		{
			var level = building.Wealth.Level;
			if (added == 0 || level == WealthLevel.Wealthy)
				return;
			var highest = WealthRules.HighestWith(before, level);
			if (highest == WealthLevel.Wealthy)
				return;
			int needed = WealthRules.NeedsAfter(highest).Supporters;
			int gained = WealthRules.HighestWith(before + added, level) - highest;
			// Losing a neighbour never costs a level. It only stops the growth, which the count explains.
			found.Add(gained > 0
				? BuildingEffect.Graded(target, EffectKind.Wealth, Name, gained, Count(before, needed))
				: new BuildingEffect(target, EffectKind.Wealth, Count(before + added, needed), true));
		}

		static string Count(int supporters, int needed) => $"{Name} {supporters}/{needed}";

		static int Supporters(Building building, Vector2 position, IReadOnlyList<Building> city)
		{
			int count = 0;
			foreach (var other in city)
				if (other != building && WealthRules.Supports(other, building) && IsNear(other, position) && Neighbourhood.IsActive(other))
					count++;
			return count;
		}

		static bool IsNear(Building building, Vector2 position) =>
			((Vector2)building.transform.position - position).sqrMagnitude <= WealthRules.Range * WealthRules.Range;
	}
}
