using System;
using System.Collections.Generic;
using System.Linq;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

sealed class BunkerActionProvider : IContextActionProvider
{
	const int ImprovementCost = 1;

	public bool Handles(GameObject target) => target.TryGetComponent<Bunker>(out _);

	public IEnumerable<ContextAction> ActionsFor(GameObject target)
	{
		var bunker = target.GetComponent<Bunker>();
		var city = PlanetDistricts.Current;
		if (city == null)
			yield break;
		if (bunker.Health < bunker.MaxHealth)
			yield return BuriedActions.Repair(bunker, Bunker.Price);
		if (bunker.Standing)
		{
			if (CanImprove(bunker) || bunker.Level < LevelRules.Highest)
				yield return Upgrade(bunker);
			var links = Links(city.Network, bunker).ToList();
			if (links.Count > 0)
				yield return new ContextAction("Link", links, DistrictArt.Tile(9));
			yield return Alarm(city, bunker);
		}
		yield return BuriedActions.Info(bunker, () => Describe(bunker, city));
		yield return BuriedActions.Demolish(() => city.Network.Remove(bunker));
	}

	static bool CanImprove(Bunker bunker) => bunker.CanImprove(false) || bunker.CanImprove(true);

	static ContextAction Upgrade(Bunker bunker)
	{
		var choices = new List<ContextAction>();
		if (bunker.CanImprove(false))
			choices.Add(BuriedActions.Buy("Beds", $"{UpgradePrice.Label(ImprovementCost)} · +2 beds", ImprovementCost, DistrictArt.Tile(3), () => bunker != null && bunker.Improve(false), () => bunker != null && bunker.CanImprove(false)));
		if (bunker.CanImprove(true))
			choices.Add(BuriedActions.Buy("Food stores", $"{UpgradePrice.Label(ImprovementCost)} · +12 s", ImprovementCost, DistrictArt.Tile(1), () => bunker != null && bunker.Improve(true), () => bunker != null && bunker.CanImprove(true)));
		if (bunker.Level < LevelRules.Highest)
			choices.Add(BuriedActions.Grow(bunker, $"Level {bunker.Level + 1}"));
		return new ContextAction("Upgrade", choices, ActionIcons.Upgrade, available: () => choices.Any(choice => choice.IsAvailable));
	}

	// The planet turns upright under the camera, so a rising arc runs to the left.
	static IEnumerable<ContextAction> Links(ShelterNetwork network, Bunker bunker)
	{
		foreach (bool left in new[] { true, false })
		{
			var neighbour = network.Linkable(bunker, left);
			if (neighbour != null)
				yield return new ContextAction(left ? "Left" : "Right", menu =>
				{
					if (network.Link(bunker, neighbour))
						menu.Close();
					else
						menu.ShowInfo("The ground between is taken");
				}, closesMenu: false, icon: DistrictArt.Tile(9));
		}
	}

	static ContextAction Alarm(PlanetDistricts city, Bunker bunker) => city.Emergency.CanClear
		? new ContextAction(city.Emergency.Outbreak ? "End drill" : "All clear", _ => city.Emergency.AllClear(), closesMenu: false, icon: DistrictArt.Tile(12))
		: new ContextAction("Shelter", _ => city.Emergency.CallDrill(bunker), city.Entrances.HasEntrance(bunker) ? null : "No entrance",
			closesMenu: false, icon: DistrictArt.Tile(12), availableWhen: () => city.Entrances.HasEntrance(bunker));

	static string Describe(Bunker bunker, PlanetDistricts city)
	{
		if (!bunker.Standing)
			return "Collapsed\nRebuild it to shelter people again";
		int tunnels = city.Network.Passages.Count(passage => passage.Other(bunker) != null);
		return $"Health {Mathf.CeilToInt(bunker.Health)} / {bunker.MaxHealth:0}\n" +
			$"Beds {bunker.Beds.Count} / {bunker.Capacity} · Food for {12 * (1 + bunker.Stores)} s\n" +
			(city.Entrances.HasEntrance(bunker) ? "" : "No entrance · Build one on the surface nearby\n") +
			$"Tunnels {tunnels} · Sheltered in the city {city.Emergency.Count}";
	}
}
