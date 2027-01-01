using System.Collections.Generic;
using Citizens;
using UnityEngine;

namespace Buildings
{
	/// <summary>Finds what a building would change at a place, and what would change where it stands now.</summary>
	internal sealed class EffectSurvey
	{
		static readonly IEffectRule[] rules = { new WealthEffect(), new HappinessEffect(), new ShopEffect(), new GoodsEffect(), new CoverEffect() };

		readonly Component building;
		readonly List<Building> city = new();
		readonly List<BuildingEffect> atHome = new();

		public EffectSurvey(Component building) => this.building = building;

		/// <summary>On the other buildings.</summary>
		public List<BuildingEffect> Others { get; } = new();

		/// <summary>On the building itself. They have no target.</summary>
		public List<BuildingEffect> Itself { get; } = new();

		bool Stands => building.gameObject.scene.IsValid();

		public void Look(float arc)
		{
			FindCity();
			Others.Clear();
			Itself.Clear();
			var candidate = new Candidate(building, arc);
			foreach (var rule in rules)
			{
				rule.OnOthers(candidate, city, Others);
				rule.OnItself(candidate, city, Itself);
			}
			if (Stands)
				AddLosses();
		}

		void FindCity()
		{
			city.Clear();
			foreach (var other in Object.FindObjectsByType<Building>())
				if (other != building && other.Ready)
					city.Add(other);
		}

		void AddLosses()
		{
			atHome.Clear();
			var home = new Candidate(building, Reach.ArcOf(building));
			foreach (var rule in rules)
				rule.OnOthers(home, city, atHome);
			foreach (var effect in atHome)
				if (effect.Undone is { } loss && !Others.Exists(other => other.Target == loss.Target && other.Kind == loss.Kind))
					Others.Add(loss);
		}
	}
}
