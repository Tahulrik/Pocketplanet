using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Two pluses for a building that nobody of the kind looks after yet, one where it joins another.</summary>
	internal sealed class CoverEffect : IEffectRule
	{
		readonly List<ArcRange> covered = new();

		public void OnOthers(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not ICoversBuildings cover || cover.ObstacleAt(candidate.Arc) != null)
				return;
			FindOthersLike(candidate.Building);
			var range = cover.ReachedFrom(candidate.Arc);
			foreach (var building in city)
			{
				float arc = Reach.ArcOf(building);
				if (cover.Covers(building) && range.Contains(arc))
					found.Add(BuildingEffect.Graded(building, EffectKind.Cover, cover.Cover, IsCovered(arc) ? 1 : 2));
			}
		}

		public void OnItself(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is ICoversBuildings cover && cover.ObstacleAt(candidate.Arc) is { } obstacle)
				found.Add(new BuildingEffect(null, EffectKind.Cover, obstacle, false));
		}

		void FindOthersLike(Component building)
		{
			covered.Clear();
			foreach (var other in Object.FindObjectsByType(building.GetType()))
				if (other != building && other is Damageable { Health: > 0f } standing)
					AddRange((ICoversBuildings)other, Reach.Frame.ToCoord(Buried.PositionOf(standing.gameObject)).Arc);
		}

		void AddRange(ICoversBuildings cover, float arc)
		{
			if (cover.ObstacleAt(arc) == null)
				covered.Add(cover.ReachedFrom(arc));
		}

		bool IsCovered(float arc)
		{
			foreach (var range in covered)
				if (range.Contains(arc))
					return true;
			return false;
		}
	}
}
