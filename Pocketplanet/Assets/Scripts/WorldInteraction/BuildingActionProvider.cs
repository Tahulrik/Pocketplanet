using Citizens.Jobs;
using System.Collections.Generic;
using System.Linq;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

public class BuildingActionProvider : IContextActionProvider
{

	public bool Handles(GameObject target) => target.GetComponent<Building>() != null;

	public IEnumerable<ContextAction> ActionsFor(GameObject target)
	{
		var building = target.GetComponent<Building>();
		if (building.IsAbandoned)
		{
			yield return new ContextAction("Info", menu => menu.ShowInfo(
				$"Abandoned\nNearby happiness −{AbandonedLots.Penalty}\nDemolish to clear the plot"),
				closesMenu: false, icon: ActionIcons.Info);
			yield return MoveActions.For(building);
			yield return Demolish(building);
			yield break;
		}
		if (building.NeedsRepair)
			yield return Repair(building);
		var house = building as Building_Normal_Residence;
		if (CityInterior.HasInside(target))
			yield return InsideAction.For(target);
		if (house != null && house.buildingSize == BuildingSize.Small)
			yield return Upgrade(house, GameHandler.Instance.MediumHouses, UpgradePrice.SecondLevel);
		else if (house != null && house.buildingSize == BuildingSize.Medium)
			yield return Upgrade(house, GameHandler.Instance.LargeHouses, UpgradePrice.ThirdLevel);

		if (building is Building_Normal_Service_Store shop && shop.Branch.Choices.Count > 0)
			yield return ShopChoices(shop);
		if (building is Bridge bridge)
			yield return BridgeActions.Upgrade(bridge);
		if (building is Resort { Level: { Next: not null } } resort)
			yield return ResortActions.Upgrade(resort);
		if (building is Factory factory)
			yield return FactoryActions.ChooseProduct(factory);
		if (building is EmergencyStation station && (!station.IsUpgraded || station.Fleet.HasRoom))
			yield return StationActions.Upgrade(station);
		if (building is Building_PublicService_MissileSilo silo)
			foreach (var action in SiloActions(silo))
				yield return action;
		yield return new ContextAction("Info", menu => menu.ShowInfo(Describe(building), building),
			closesMenu: false, icon: ActionIcons.Info);
		if (building is Building_Normal_Service_Bank)
			yield return new ContextAction("Rooms", menu =>
			{
				if (HouseInterior.Open(building))
					menu.Close();
				else
					menu.ShowInfo("Bank unavailable");
			}, closesMenu: false, icon: ActionIcons.Inside);
		yield return MoveActions.For(building);
		yield return Demolish(building);
	}

	static ContextAction Repair(Building building) =>
		new ContextAction("Repair", _ => building.TryRepair(GameHandler.Instance),
			$"{BuildingRepair.PriceOf(building)} pt", closesMenu: false, icon: ActionIcons.Repair,
			availableWhen: () => building != null && building.NeedsRepair && !building.IsOnFire
				&& GameHandler.Instance.gamePoints >= BuildingRepair.PriceOf(building));

	static ContextAction Demolish(Building building) =>
		new ContextAction("Demolish", new[]
		{
			new ContextAction("Cancel", _ => { }, closesMenu: false),
			new ContextAction("Confirm", _ => building.Kill())
		}, ActionIcons.Demolish);

	static ContextAction ShopChoices(Building_Normal_Service_Store shop)
	{
		var branch = shop.Branch;
		var choices = new List<ContextAction>();
		foreach (var next in branch.Choices)
		{
			if (!shop.Offers(next))
				continue;
			string benefit = next.Products switch
			{
				Goods.Construction => "Construction",
				Goods.Haircuts => "Haircuts",
				Goods.Electronics => "Devices",
				Goods.Food => $"Food · {next.Price(Goods.Food, shop.SalesBonus):0.##}",
				Goods.Cars => $"Cars · {next.Price(Goods.Cars, shop.SalesBonus):0.##}",
				_ => $"Food {next.Price(Goods.Food, shop.SalesBonus):0.##} + cars"
			};
			choices.Add(new ContextAction(next.Name, menu =>
			{
				if (shop != null && shop.TryUpgrade(next, GameHandler.Instance))
					menu.Close();
				else
					menu.ShowInfo("Upgrade unavailable");
			}, detail: DetailOf(next, benefit), closesMenu: false, availableWhen: () => GameHandler.Instance.gamePoints >= next.Cost,
				icon: BuildingSign.Art(next.IsTrade ? ShopFront.Artwork(next).name : next.Name))
				.AskFirst($"{next.Name}\n{benefit}\n{WorkTimes.Describe(next.WorkSeconds)} of work, for good"));
		}
		return new ContextAction("Upgrade", choices, ActionIcons.Upgrade, PriceOfChoices(shop),
			() => shop != null && shop.Open && !shop.IsUnderWork && shop.Branch == branch && choices.Any(choice => choice.IsAvailable));
	}

	static string DetailOf(ShopUpgrade next, string benefit)
	{
		string price = GameHandler.Instance.PriceTag(next.Cost);
		return GameHandler.Instance.Treasury.VaultsMissingFor(next.Cost) > 0 ? price : $"{price} · {benefit}";
	}

	static string PriceOfChoices(Building_Normal_Service_Store shop)
	{
		var costs = shop.Branch.Choices.Where(shop.Offers).Select(next => next.Cost).DefaultIfEmpty().ToArray();
		return (costs.Min() < costs.Max() ? "From " : "") + GameHandler.Instance.PriceTag(costs.Min());
	}

	static IEnumerable<ContextAction> SiloActions(Building_PublicService_MissileSilo silo)
	{
		if (silo.Slots.HasRoom || !silo.Slots.IsExpanded || silo.Rockets.HasFreePad)
			yield return SiloChoices(silo);
		if (silo.Rockets.HasFreePad)
			yield return new ContextAction("Rocket", menu =>
			{
				if (silo != null && silo.TryBuildRocket(GameHandler.Instance))
					menu.Close();
				else
					menu.ShowInfo("Rocket unavailable");
			}, $"{Building_PublicService_MissileSilo.RocketCost} pt", closesMenu: false, icon: SiloParts.RocketArt(),
				availableWhen: () => silo != null && silo.CanBuildRocket
					&& GameHandler.Instance.gamePoints >= Building_PublicService_MissileSilo.RocketCost);
		if (silo.Rockets.HasFinished || PlanetDistricts.Current?.Orbit.Station.Exists == true)
			yield return LaunchChoices(silo);
	}

	static ContextAction LaunchChoices(Building_PublicService_MissileSilo silo)
	{
		var part = PlanetDistricts.Current?.Orbit.Station.NextPart ?? StationPart.Core;
		var choices = new List<ContextAction>
		{
			LaunchChoice("Satellite", "+3 happiness", DistrictArt.Tile(11), orbit => orbit.Launch(silo), orbit => orbit.CanLaunch(silo)),
			LaunchChoice(part.ToString(), LoadDetail(part), StationArt.Icon(part),
				orbit => orbit.LaunchPart(silo, part) && ShowStation(), orbit => orbit.CanLaunchPart(silo, part))
		};
		if (PlanetDistricts.Current?.Orbit.Station.Exists == true)
			choices.Add(new ContextAction("Find station", _ => ShowStation(), icon: ActionIcons.Follow));
		return new ContextAction("Launch", choices, SiloParts.RocketArt("Launch"),
			available: () => choices.Any(choice => choice.IsAvailable));
	}

	static string LoadDetail(StationPart part) => part == StationPart.Core ? "+3 happiness"
		: PlanetDistricts.Current.Orbit.HasSpaceport ? $"{Spaceport.Seats} visitors" : "No plane yet";

	static bool ShowStation()
	{
		PlanetDistricts.Current.FaceStation();
		return true;
	}

	static string OrbitState()
	{
		if (PlanetDistricts.Current?.Orbit is not { } orbit)
			return "";
		string state = $"\nSatellites {orbit.Count} / {OrbitFleet.Limit}{(orbit.Full ? " · Full" : "")}";
		if (orbit.Station.Exists)
			state += $" · Wings {orbit.Station.Wings} / {StationPlan.Places - 1}";
		return orbit.LastLoss != null ? $"{state}\n{orbit.LastLoss} lost to a meteor" : state;
	}

	static ContextAction LaunchChoice(string label, string detail, Sprite icon,
		System.Func<OrbitFleet, bool> launch, System.Func<OrbitFleet, bool> canLaunch) =>
		new ContextAction(label, menu =>
		{
			if (PlanetDistricts.Current?.Orbit is { } orbit && launch(orbit))
				menu.Close();
			else
				menu.ShowInfo("Launch unavailable");
		}, detail, closesMenu: false, icon: icon,
			availableWhen: () => PlanetDistricts.Current?.Orbit is { } orbit && canLaunch(orbit));

	static ContextAction SiloChoices(Building_PublicService_MissileSilo silo)
	{
		var choices = new List<ContextAction>();
		if (silo.Slots.HasRoom)
		{
			choices.Add(SiloChoice(silo, SiloPart.Missiles, "+4 in the air"));
			choices.Add(SiloChoice(silo, SiloPart.RocketPad, silo.HasPad ? "One more rocket" : "For rockets"));
		}
		if (!silo.Slots.IsExpanded)
			choices.Add(CoreUpgrade(silo));
		if (silo.Rockets.HasFreePad)
			choices.Add(SpaceplaneUpgrade(silo));
		int cost = silo.Slots.HasRoom ? Building_PublicService_MissileSilo.PartCost
			: silo.Rockets.HasFreePad ? Building_PublicService_MissileSilo.SpaceplaneCost : Building_PublicService_MissileSilo.CoreUpgradeCost;
		return new ContextAction("Upgrade", choices, ActionIcons.Upgrade, GameHandler.Instance.PriceTag(cost),
			() => choices.Any(choice => choice.IsAvailable));
	}

	static ContextAction CoreUpgrade(Building_PublicService_MissileSilo silo) =>
		new ContextAction("Core upgrade", menu =>
		{
			if (silo != null && silo.TryUpgradeCore(GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, $"{GameHandler.Instance.PriceTag(Building_PublicService_MissileSilo.CoreUpgradeCost)} · Second bay", closesMenu: false, icon: ActionIcons.Upgrade,
			availableWhen: () => silo != null && silo.CanUpgradeCore
				&& GameHandler.Instance.gamePoints >= Building_PublicService_MissileSilo.CoreUpgradeCost)
			.AskFirst("Second bay\nRoom for more missiles or another rocket pad");

	static ContextAction SpaceplaneUpgrade(Building_PublicService_MissileSilo silo) =>
		new ContextAction("Spaceplane", menu =>
		{
			if (silo != null && silo.TryFitSpaceplane(GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, $"{Building_PublicService_MissileSilo.SpaceplaneCost} pt", closesMenu: false, icon: SiloParts.Icon(SiloPart.SpaceplanePad),
			availableWhen: () => silo != null && silo.CanFitSpaceplane
				&& GameHandler.Instance.gamePoints >= Building_PublicService_MissileSilo.SpaceplaneCost)
			.AskFirst("Spaceplane\nReplaces a rocket pad\nTakes citizens to a habitation wing");

	static ContextAction SiloChoice(Building_PublicService_MissileSilo silo, SiloPart part, string detail) =>
		new ContextAction(PartName(part), menu =>
		{
			if (silo != null && silo.TryInstall(part, GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, detail, closesMenu: false, icon: SiloParts.Icon(part),
			availableWhen: () => silo != null && silo.CanInstall
				&& GameHandler.Instance.gamePoints >= Building_PublicService_MissileSilo.PartCost)
			.AskFirst($"{PartName(part)}\n{detail}");

	static string PartName(SiloPart part) => part switch
	{
		SiloPart.Missiles => "Missiles",
		SiloPart.SpaceplanePad => "Spaceplane",
		_ => "Rocket pad"
	};

	static string Contents(SiloSlots slots) => slots.Parts.Count == 0
		? "No missiles or rocket pad yet"
		: string.Join(" + ", slots.Parts.Select(PartName));

	static IEnumerable<string> RocketStates(RocketYard rockets)
	{
		for (int slot = 0; slot < SiloSlots.Capacity; slot++)
			if (rockets.ProgressAt(slot) is float progress)
				yield return RocketState(progress);
	}

	internal static string RocketState(float progress) =>
		progress >= 1f ? "Rocket ready" : $"Rocket {Mathf.FloorToInt(progress * 100f)}%";

	static string Describe(Building building)
	{
		string status = building.IsOnFire && building.IsUnderWork ? "On fire, work is paused" : building.IsOnFire ? "On fire" : building.IsUnderRepair ? "Under repair"
			: building is Building_Normal_Service { Open: true, DoesBusiness: false } ? "No goods" : building.IsOperational ? "Operational" : "Inactive";
		if (building is Building_Normal_Service_Store shop)
		{
			string products = shop.Products == Goods.None ? "General goods" : shop.Products.ToString();
			if (shop.Upcoming is { } next)
				products += $"\nBecoming {next.Name} · {Mathf.FloorToInt(shop.UpgradeProgress * 100)}%";
			return $"{status} · {products}\n{Condition(shop)}\n{WealthGrowth.Describe(shop)}\nInside {shop.PeopleInside.Count} · Till {shop.moneyAmount:0}{StaffReport.Of(shop)}{Delivery(shop)}";
		}
		string occupancy = building is Building_Normal_Residence
			? $"Residents {building.Inhabitants.Count(person => person != null)} / {building.MaxInhabitants}"
			: $"Inside {building.PeopleInside.Count(person => person != null)}";
		if (building is Resort resort)
			occupancy = $"Guests {resort.PeopleInside.Count} / {resort.GuestPlaces}";
		if (building is Building_PublicService_MissileSilo silo)
			occupancy = string.Join("\n", Contents(silo.Slots), string.Join(" + ", RocketStates(silo.Rockets))).TrimEnd() + silo.DescribePlanes() + OrbitState();
		if (building is EmergencyStation station)
			occupancy = StationActions.Describe(station);
		if (building is SubwayStation && PlanetDistricts.Current != null)
			occupancy = SubwayReport.Describe(PlanetDistricts.Current.Subway);
		if (building is Factory factory)
			occupancy = FactoryActions.Describe(factory);
		if (building is Bridge bridge)
			occupancy = BridgeActions.Describe(bridge);
		if (building is Terminal terminal)
			occupancy = TerminalReport.Describe(terminal);
		if (building is BunkerEntrance entrance && PlanetDistricts.Current != null)
			occupancy = WayDown(PlanetDistricts.Current.Entrances, entrance);
		return $"{status}\n{Condition(building)}\n{WealthGrowth.Describe(building)}\n{occupancy}{StaffReport.Of(building)}".Replace("\n\n", "\n");
	}

	static string Delivery(Building_Normal_Service shop) =>
		shop.Stock.BonusAt(Time.time) is var bonus and > 0 ? $"\nFactory goods +{bonus}%" : "";

	static string WayDown(EntranceRoutes entrances, BunkerEntrance entrance)
	{
		if (entrances.AwaitsBunker(entrance))
			return "Its bunker is still being built";
		var reached = entrances.ReachedFrom(entrance);
		return reached.Count == 0
			? "Leads nowhere · Build a bunker nearby"
			: $"Bunkers {reached.Count} · Beds {reached.Sum(bunker => bunker.Beds.Count)} / {reached.Sum(bunker => bunker.Capacity)}";
	}

	static string Condition(Building building) =>
		$"Health {building.Health:0} / {building.MaxHealth:0} · {BuildingDamage.NameOf(BuildingDamage.StageOf(building))}";

	static ContextAction Upgrade(Building_Normal_Residence house, GameObject[] options, int cost)
	{
		var choices = new List<ContextAction>();
		foreach (var prefab in options)
		{
			var sprite = prefab.GetComponentInChildren<SpriteRenderer>()?.sprite;
			var label = sprite != null ? prefab.name : $"Style {choices.Count + 1}";
			choices.Add(new ContextAction(label, menu => Build(menu, house, prefab, cost), closesMenu: false, icon: sprite)
				.AskFirst(HomeQuestion(house, prefab)));
		}
		choices.Add(new ContextAction("Random", menu => Build(menu, house, options[Random.Range(0, options.Length)], cost),
			closesMenu: false).AskFirst($"Bigger home\nThe style is a surprise\n{HomeWork(house, options[0])}"));
		return new ContextAction("Upgrade", choices, ActionIcons.Upgrade, GameHandler.Instance.PriceTag(cost),
			() => house != null && house.CanRenovate && GameHandler.Instance.gamePoints >= cost && options.Length > 0);
	}

	static string HomeQuestion(Building house, GameObject prefab) =>
		$"Bigger home\nRoom for {prefab.GetComponent<Building>().MaxInhabitants} residents\n{HomeWork(house, prefab)}";

	static string HomeWork(Building house, GameObject prefab) =>
		$"{WorkTimes.Describe(WorkTimes.ToRenovate(house.buildingSize, prefab.GetComponent<Building>().buildingSize))} of work";

	static void Build(IContextMenu menu, Building_Normal_Residence house, GameObject prefab, int cost)
	{
		var game = GameHandler.Instance;
		if (game.gamePoints < cost)
		{
			menu.ShowInfo($"Needs {cost} build points");
			return;
		}
		if (!game.ConstructionHandler.UpgradeSelectedBuilding(house, prefab))
		{
			menu.ShowInfo("No room to upgrade");
			return;
		}
		game.SpendGamePoint(cost);
		menu.Close();
	}
}
