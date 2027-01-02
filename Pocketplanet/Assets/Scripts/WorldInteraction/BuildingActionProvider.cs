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
		if (CityInterior.HasInside(target))
			yield return InsideAction.For(target);
		if (building is Building_Normal { Hideout: { Active: true } site })
			yield return new ContextAction(site.IsFamily ? "Clear hideout" : "Clear den", menu =>
			{
				if (!site.Clear())
				{
					menu.ShowInfo("Needs 1 point and a free police crew in range with a level 3 Dispatch room.");
					return;
				}
				menu.Close();
				ArrivalNotice.Show(site.Place, $"{site.Name} cleared", "A sentence can now reform offenders.");
			},
				UpgradePrice.Label(CriminalHideout.OperationPrice), closesMenu: false, icon: BuildingIcons.Load("Police"),
				availableWhen: () => site.Active)
				.AskFirst($"Special operation · {site.Name}\nNeeds a free police crew in range with a level 3 Dispatch room.\nStop recruitment and remove protection?");
		if (building is AlienShip { Hostile: false } ship)
			yield return new ContextAction("Follow UFO", _ => CameraRig.Controller.Follow(ship.Facade.transform),
				icon: ActionIcons.Follow, availableWhen: () => ship != null && ship.Ready);
		if (building is Terminal terminal && terminal.Route != null && terminal.BoardingArea.Journey is { HasVehicle: true } journey)
			yield return new ContextAction(journey.IsShip ? "Follow ship" : "Follow plane",
				_ => CameraRig.Controller.Follow(journey.transform), icon: ActionIcons.Follow,
				availableWhen: () => terminal != null && terminal.Route != null && journey != null && journey.HasVehicle);
		if (building is Building_Normal_Residence home)
			foreach (var action in HomeActions.For(home))
				yield return action;
		if (building is Building_Normal_Service_Store shop)
			foreach (var action in ShopActions.For(shop))
				yield return action;
		if (building is Bridge bridge)
			yield return BridgeActions.Upgrade(bridge);
		if (building is Resort { Level: { Next: not null } } resort)
			yield return ResortActions.Upgrade(resort);
		if (building is TimeMachine machine)
			yield return SendAway(machine);
		if (building is Factory factory)
			yield return FactoryActions.ChooseProduct(factory);
		if (building is IGrows { Growth: { Level: < LevelRules.Highest } } plan and not Building_Normal_Service_Bank { IsSpare: true })
			yield return LandmarkActions.Grow(building, plan);
		if (building is EmergencyStation { HasUpgrades: true } station)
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
		if (building is not (TimeMachine or AlienShip or VillainLair))
			yield return MoveActions.For(building);
		if (building.CanBeDemolished)
			yield return Demolish(building);
	}

	static ContextAction SendAway(TimeMachine machine) =>
		new ContextAction("Send away", _ => machine.SendAway(), icon: ActionIcons.Move, availableWhen: () => machine != null && machine.CanLeave);

	static ContextAction Repair(Building building) =>
		new ContextAction("Repair", _ => building.TryRepair(GameHandler.Instance),
			PointSign.Amount(BuildingRepair.PriceOf(building)), closesMenu: false, icon: ActionIcons.Repair,
			availableWhen: () => building != null && building.NeedsRepair && !building.IsOnFire
				&& GameHandler.Instance.gamePoints >= BuildingRepair.PriceOf(building));

	static ContextAction Demolish(Building building) =>
		new ContextAction("Demolish", new[]
		{
			new ContextAction("Cancel", _ => { }, closesMenu: false),
			new ContextAction("Confirm", _ => building.Kill())
		}, ActionIcons.Demolish);

	static IEnumerable<ContextAction> SiloActions(Building_PublicService_MissileSilo silo)
	{
		if (silo.Missiles.Missing > 0)
			yield return Refill(silo);
		if (silo.Slots.HasRoom || silo.Slots.CanExpand || silo.Rockets.HasFreePad)
			yield return SiloChoices(silo);
		if (silo.Rockets.HasFreePad)
			yield return new ContextAction("Rocket", menu =>
			{
				if (silo != null && silo.TryBuildRocket(GameHandler.Instance))
					menu.Close();
				else
					menu.ShowInfo("Rocket unavailable");
			}, PointSign.Amount(Building_PublicService_MissileSilo.RocketCost), closesMenu: false, icon: SiloParts.RocketArt(),
				availableWhen: () => silo != null && silo.CanBuildRocket
					&& GameHandler.Instance.gamePoints >= Building_PublicService_MissileSilo.RocketCost);
		if (silo.Rockets.HasFinished)
			yield return LaunchChoices(silo);
	}

	static ContextAction Refill(Building_PublicService_MissileSilo silo) =>
		new ContextAction("Refill", menu =>
		{
			if (silo != null && silo.TryRefill(GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Refill unavailable");
		}, PointSign.Amount(silo.Missiles.RefillPrice), closesMenu: false, icon: SiloParts.Icon(SiloPart.Missiles),
			availableWhen: () => silo != null && silo.CanRefill
				&& GameHandler.Instance.gamePoints >= silo.Missiles.RefillPrice);

	static ContextAction LaunchChoices(Building_PublicService_MissileSilo silo)
	{
		var choices = new List<ContextAction>
		{
			LaunchChoice("Satellite", SatelliteDetail, StationArt.Satellite, orbit => orbit.Launch(silo), orbit => orbit.CanLaunch(silo))
		};
		if (PlanetDistricts.Current?.Orbit.Stations is { } stations)
			choices.AddRange(stations.Loads.Select(part => LaunchChoice(StationArt.LabelOf(part), LoadDetail(part), StationArt.Icon(part),
				orbit => orbit.LaunchPart(silo, part) && ShowStation(), orbit => orbit.CanLaunchPart(silo, part))));
		return new ContextAction("Launch", choices, SiloParts.RocketArt("Launch"),
			available: () => choices.Any(choice => choice.IsAvailable));
	}

	static string SatelliteDetail => PlanetDistricts.Current?.Orbit is { Full: true } orbit
		? $"Full · {orbit.Count} / {OrbitFleet.Limit}" : "+3 happiness";

	static string LoadDetail(StationPart part) => part switch
	{
		StationPart.Core when PlanetDistricts.Current.Orbit.Stations is { Full: true } stations => $"Full · {stations.Count} / {SpaceStations.Limit}",
		StationPart.Core => "To visit later",
		StationPart.Shield => "1 hit",
		StationPart.Laser => $"Every {StationLaser.RechargeSeconds:0} s",
		StationPart.Laboratory => $"+{PointRates.PerLaboratory} per day",
		_ when !PlanetDistricts.Current.Orbit.HasSpaceport => "No plane yet",
		StationPart.MedicalBay => $"{MedicalBay.Beds} beds",
		StationPart.Garden => $"+{SpaceStation.GardenBoost} per trip",
		_ => $"{Spaceport.Seats} visitors"
	};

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
		if (orbit.Stations is { Count: > 0 } stations)
			state += $"\nSpace stations {stations.Count} / {SpaceStations.Limit}{(stations.Full ? " · Full" : "")} · Wings {stations.Wings}";
		if (orbit.LastLoss == null)
			return state;
		string cause = orbit.LossCause == null ? "" : $" to {orbit.LossCause}";
		return $"{state}\n{orbit.LastLoss} lost{cause}";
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
			choices.Add(SiloChoice(silo, SiloPart.Missiles, $"+{MissileStock.PerLauncher} in stock"));
			choices.Add(SiloChoice(silo, SiloPart.RocketPad, silo.HasPad ? "One more rocket" : "For rockets"));
		}
		if (silo.Slots.CanExpand)
			choices.Add(CoreUpgrade(silo));
		if (silo.Rockets.HasFreePad)
			choices.Add(SpaceplaneUpgrade(silo));
		int cost = silo.Slots.HasRoom ? Building_PublicService_MissileSilo.PartCost
			: silo.Rockets.HasFreePad ? Building_PublicService_MissileSilo.SpaceplaneCost : silo.CoreUpgradeCost;
		return new ContextAction("Upgrade", choices, ActionIcons.Upgrade, UpgradePrice.Label(cost),
			() => choices.Any(choice => choice.IsAvailable));
	}

	static ContextAction CoreUpgrade(Building_PublicService_MissileSilo silo)
	{
		string bay = silo.Slots.IsExpanded ? "Third bay" : "Second bay";
		return new ContextAction("Core upgrade", menu =>
		{
			if (silo != null && silo.TryUpgradeCore(GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, $"{UpgradePrice.Label(silo.CoreUpgradeCost)} · {bay}", closesMenu: false, icon: ActionIcons.Upgrade,
			availableWhen: () => silo != null && silo.CanUpgradeCore && UpgradePrice.CanPay(GameHandler.Instance, silo.CoreUpgradeCost))
			.AskFirst($"{bay}\nRoom for more missiles or another rocket pad\n{WorkOn(silo.NextBay)}");
	}

	static ContextAction SpaceplaneUpgrade(Building_PublicService_MissileSilo silo) =>
		new ContextAction("Spaceplane", menu =>
		{
			if (silo != null && silo.TryFitSpaceplane(GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, UpgradePrice.Label(Building_PublicService_MissileSilo.SpaceplaneCost), closesMenu: false, icon: SiloParts.Icon(SiloPart.SpaceplanePad),
			availableWhen: () => silo != null && silo.CanFitSpaceplane
				&& UpgradePrice.CanPay(GameHandler.Instance, Building_PublicService_MissileSilo.SpaceplaneCost))
			.AskFirst($"Spaceplane\nReplaces a rocket pad\nTakes citizens to a habitation wing\n{WorkOn(SiloUpgrade.Spaceplane)}");

	static ContextAction SiloChoice(Building_PublicService_MissileSilo silo, SiloPart part, string detail) =>
		new ContextAction(PartName(part), menu =>
		{
			if (silo != null && silo.TryInstall(part, GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, detail, closesMenu: false, icon: SiloParts.Icon(part),
			availableWhen: () => silo != null && silo.CanInstall
				&& UpgradePrice.CanPay(GameHandler.Instance, Building_PublicService_MissileSilo.PartCost))
			.AskFirst($"{PartName(part)}\n{detail}\n{WorkOn(Building_PublicService_MissileSilo.ToInstall(part))}");

	static string WorkOn(SiloUpgrade upgrade) =>
		$"{WorkTimes.Describe(Building_PublicService_MissileSilo.SecondsFor(upgrade))} of work, for good";

	static string PartName(SiloPart part) => part switch
	{
		SiloPart.Missiles => "Missiles",
		SiloPart.SpaceplanePad => "Spaceplane",
		_ => "Rocket pad"
	};

	static string Contents(SiloSlots slots) => slots.Parts.Count == 0
		? "No missiles or rocket pad yet"
		: string.Join(" + ", slots.Parts.Select(PartName));

	static string MissileState(MissileStock stock) =>
		stock.Capacity == 0 ? "" : $"Missiles {stock.Count} / {stock.Capacity}";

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
		if (building is AlienShip ship)
			return ship.Report;
		if (building is VillainLair)
			return "Block Luthor’s lair\n" + Condition(building);
		if (building is BlockulaMansion mansion)
			return mansion.Report + "\n" + Condition(building);
		string status = building.IsOnFire && building.IsUnderWork ? "On fire, work is paused" : building.IsOnFire ? "On fire" : building.IsUnderRepair ? "Under repair"
			: building is Bridge { IsBroken: true } ? "Broken"
			: building is Building_Normal_Service { Open: true, DoesBusiness: false } ? "No goods" : building is Building_Normal_Service { Open: true, HasStock: false } ? "Sold out" : building.IsOperational ? "Operational" : "Inactive";
		if (building is Building_Normal_Service_Store shop)
		{
			string products = shop.Products == Goods.None ? "General goods" : shop.Products.ToString();
			if (shop.Upcoming is { } next)
				products += $"\nBecoming {next.Name} · {Mathf.FloorToInt(shop.UpgradeProgress * 100)}%";
			return $"{status} · {products}{ShopReport.Appeal(shop)}{ShopReport.Of(shop)}\n{Condition(shop)}\n{WealthGrowth.Describe(shop)}\nInside {shop.PeopleInside.Count}{StaffReport.Of(shop)}{Delivery(shop)}";
		}
		string occupancy = building is Building_Normal_Residence house
			? $"Residents {building.Inhabitants.Count(person => person != null)} / {house.Places}"
			: $"Inside {building.PeopleInside.Count(person => person != null)}";
		if (building is Building_Normal_Residence home)
			occupancy += ShopReport.Of(home) + Nuisance(home);
		if (building is Building_Normal_Service restaurant)
			occupancy += ShopReport.Of(restaurant);
		if (building is Building_Normal { Hideout: { Active: true } site })
			occupancy += $"\n{site.Name} · {site.Place.InteriorRooms[site.Room].Name}";
		if (building is Resort resort)
			occupancy = $"Guests {resort.PeopleInside.Count - resort.Suites.GuestsInside} / {resort.GuestPlaces}" + (resort.Suites.All.Count > 0 ? $" · Suites {resort.Suites.All.Count}" : "");
		if (building is Building_PublicService_MissileSilo silo)
			occupancy = string.Join("\n", Contents(silo.Slots), MissileState(silo.Missiles), string.Join(" + ", RocketStates(silo.Rockets))).TrimEnd() + silo.DescribePlanes() + OrbitState();
		if (building is Building_Normal_Service_Bank { IsSpare: false } bank)
			occupancy += $"\nRoom for {bank.PointRoom} points{Interest.Report(bank)}";
		if (building is EmergencyStation station)
			occupancy = StationActions.Describe(station);
		if (building is SubwayStation subway && PlanetDistricts.Current != null)
			occupancy = SubwayReport.Describe(PlanetDistricts.Current.Subway, subway.WaitingRoom);
		if (building is Factory factory)
			occupancy = FactoryActions.Describe(factory);
		if (building is AttractionBuilding attraction)
			occupancy += attraction.IsAttended ? "\nSpecial guests come for it and stay longer" : "\nClosed until somebody works here";
		if (building is RobotHangar hangar)
			occupancy = hangar.DescribeRobot();
		if (building is Bridge bridge)
			occupancy = BridgeActions.Describe(bridge);
		if (building is Terminal terminal)
			occupancy = TerminalReport.Describe(terminal);
		if (building is BunkerEntrance entrance && PlanetDistricts.Current != null)
			occupancy = WayDown(PlanetDistricts.Current.Entrances, entrance);
		return $"{status}\n{Condition(building)}\n{WealthGrowth.Describe(building)}\n{occupancy}{StaffReport.Of(building)}".Replace("\n\n", "\n");
	}

	static string Nuisance(Building home) =>
		CityGuests.Soften(NeighbourNuisance.At(home)) is var nuisance and > 0 ? $"\nFactory or plant nearby: Happiness −{nuisance}" : "";

	static string Delivery(Building_Normal_Service shop) =>
		shop.Delivered.BonusAt(Time.time) is var bonus and > 0 ? $"\nFactory goods: Happiness +{bonus} per customer" : "";

	static string WayDown(EntranceRoutes entrances, BunkerEntrance entrance)
	{
		var reached = entrances.ReachedFrom(entrance);
		return reached.Count == 0
			? entrances.AwaitsBunker(entrance) ? "Opens when its bunker is finished" : "Build a bunker nearby to use it"
			: $"Bunkers {reached.Count} · Beds {reached.Sum(bunker => bunker.Beds.Count)} / {reached.Sum(bunker => bunker.Capacity)}";
	}

	static string Condition(Building building) => !building.TakesDamage ? "Indestructible" :
		$"Health {building.Health:0} / {building.MaxHealth:0} · {BuildingDamage.NameOf(BuildingDamage.StageOf(building))}";
}
