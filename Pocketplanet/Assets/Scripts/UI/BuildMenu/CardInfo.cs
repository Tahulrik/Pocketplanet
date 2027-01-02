using Buildings;
using UnityEngine;

/// <summary>What the menu tells about a card. Whatever is unknown here is filed under Special, so it always shows up.</summary>
public readonly struct CardInfo
{
	CardInfo(CardCategory category, string name, string detail)
	{
		Category = category;
		Name = name;
		Detail = detail;
		Underground = false;
		NeedsGodMode = false;
	}

	CardInfo(CardInfo card, bool underground, bool needsGodMode)
	{
		this = card;
		Underground = underground;
		NeedsGodMode = needsGodMode;
	}

	public CardCategory Category { get; }
	public string Name { get; }
	public string Detail { get; }
	/// <summary>Whatever is buried goes below the street, everything else stands on the surface.</summary>
	public bool Underground { get; }
	/// <summary>For what otherwise only turns up by itself.</summary>
	public bool NeedsGodMode { get; }

	public static CardInfo Of(GameObject prefab) => new CardInfo(Describe(prefab),
		prefab.TryGetComponent<IBuried>(out _), ComesByItself(prefab));

	static bool ComesByItself(GameObject prefab) => prefab.TryGetComponent<IComesByItself>(out _)
		|| prefab.TryGetComponent<EventTypeTag>(out var tag) && tag._EventType != EventCategory.Building;

	/// <summary>Shops and homes are offered once for each plot. What they become is chosen later. Every city has its bank from the start.</summary>
	public static bool IsOffered(GameObject prefab)
	{
		if (prefab.TryGetComponent<Building_Normal_Service_Bank>(out _))
			return false;
		if (prefab.TryGetComponent<Building_Normal_Residence>(out var home))
			return home.buildingSize == BuildingSize.Small && HomeCatalog.Looks(home)[0] == home;
		return !prefab.TryGetComponent<Building_Normal_Service_Store>(out _) || prefab.TryGetComponent<BuildingPlot>(out _);
	}

	static CardInfo Describe(GameObject prefab)
	{
		if (prefab.TryGetComponent<Building>(out var building))
			return OfBuilding(building);
		if (prefab.TryGetComponent<Bunker>(out _))
			return new CardInfo(CardCategory.Special, "Bunker", "Shelters people underground");
		if (prefab.TryGetComponent<Vault>(out _))
			return new CardInfo(CardCategory.Services, "Vault", $"Room for {Treasury.VaultRoom} more points");
		if (prefab.TryGetComponent<Generator>(out _))
			return new CardInfo(CardCategory.Utilities, "Backup generator", "Powers nearby buildings when the power plant is gone");
		return prefab.TryGetComponent<EventTypeTag>(out var tag) ? OfEvent(tag._EventType, prefab.name) : Unknown(prefab.name);
	}

	static CardInfo OfBuilding(Building building) => building switch
	{
		Building_Normal_Residence home => OfHome(home, PlotRules.For(home)),
		Building_Normal_Service_Bank => new CardInfo(CardCategory.Services, "Planet Bank", "Keeps your building points"),
		Building_Normal_Service_Restaurant => new CardInfo(CardCategory.Shops, "Restaurant", "Sells food"),
		Building_Normal_Service_Store shop => OfShop(PlotRules.SizeOf(shop), PlotRules.For(shop)),
		Building_PublicService_Hospital => new CardInfo(CardCategory.Services, "Hospital", "Sends medics to the injured"),
		Building_PublicService_FireDepartment => new CardInfo(CardCategory.Services, "Fire station", "Sends crews to put out fires"),
		Building_PublicService_PoliceStation => new CardInfo(CardCategory.Services, "Police station", "Sends officers after criminals"),
		Building_PublicService_MilitaryBase => new CardInfo(CardCategory.Services, "Military base", "Sends soldiers, tanks and jets after Blockzilla"),
		UtilityPlant plant => new CardInfo(CardCategory.Utilities, plant.Service + " plant",
			$"Supplies the city with {plant.Service.ToString().ToLowerInvariant()}. Needs a worker, and nobody likes to live next to it"),
		CleanPlant plant => new CardInfo(CardCategory.Utilities, plant.Title,
			$"Clean {plant.Service.ToString().ToLowerInvariant()} for the whole city. Turns up by itself outside god mode"),
		Circus => new CardInfo(CardCategory.Special, "Traveling circus", "Needs a worker. Great fun for a while, then it moves on. Turns up by itself outside god mode"),
		AttractionBuilding attraction => new CardInfo(CardCategory.Special, attraction.Title,
			"Needs a worker. Special guests come for it and stay longer. Turns up by itself outside god mode"),
		Office => new CardInfo(CardCategory.Utilities, "Office", "Jobs for many people. Bothers nobody"),
		CleanFactory => new CardInfo(CardCategory.Utilities, "Clean factory",
			"Makes goods for nearby shops without the smoke. Turns up by itself outside god mode"),
		Factory => new CardInfo(CardCategory.Utilities, "Factory", "Makes goods for nearby shops, but smokes out homes"),
		Airport => new CardInfo(CardCategory.Utilities, "Airport", "A plane to another airport"),
		Bridge => new CardInfo(CardCategory.Utilities, "Bridge", "Vehicles cross the sea. A walkway can be added for people"),
		Harbor => new CardInfo(CardCategory.Utilities, "Harbor", "A ship to another harbor"),
		SubwayStation => new CardInfo(CardCategory.Utilities, "Subway station", "Trains to the other stations"),
		BunkerEntrance => new CardInfo(CardCategory.Special, "Bunker entrance", "The way down to bunkers nearby"),
		Building_PublicService_MissileSilo => new CardInfo(CardCategory.Special, "Missile silo", "Shoots down meteors and launches rockets"),
		TimeMachine => new CardInfo(CardCategory.Special, "Time machine", "A time traveler lives in it during a visit. Turns up by itself outside god mode"),
		RobotHangar => new CardInfo(CardCategory.Special, "Giant robot", "Wakes up to fight Blockzilla. Turns up by itself outside god mode"),
		Resort => new CardInfo(CardCategory.Special, "Resort", "Skiing on a snowy mountain, bathing on a beach, a garden on grassland"),
		_ => Unknown(building.name)
	};

	static CardInfo OfHome(Building_Normal_Residence home, PlotRules rules) => new CardInfo(CardCategory.Homes, home.DisplayName,
		$"{rules.HomeRooms} rooms\nUpgrades from {rules.Residents(BuildingSize.Small)} to {rules.Residents(BuildingSize.Large)} residents");

	static CardInfo OfShop(PlotSize plot, PlotRules rules) => new CardInfo(CardCategory.Shops, $"{plot} shop",
		$"{rules.ShopRooms} rooms, opens as a general store\nMakes people in range happier. {FurthestType(plot)}");

	static string FurthestType(PlotSize plot) => plot switch
	{
		PlotSize.Wide => "Can become any kind of shop",
		PlotSize.Medium => "Can become a market or a dealership",
		_ => "Can become a market"
	};

	static CardInfo OfEvent(EventCategory type, string fallback) => type switch
	{
		EventCategory.Mafia => new CardInfo(CardCategory.Special, "Mafia", "Mobsters take wealth from buildings"),
		EventCategory.Robber => new CardInfo(CardCategory.Special, "Robber", "Takes wealth from people"),
		EventCategory.Fire => new CardInfo(CardCategory.Special, "Fire", "Drop on a building to set it on fire"),
		EventCategory.Meteor => new CardInfo(CardCategory.Special, "Meteor", "Hits the spot you drop it on"),
		EventCategory.MeteorShower => new CardInfo(CardCategory.Special, "Meteor shower", "Many meteors at once"),
		EventCategory.Blockzilla => new CardInfo(CardCategory.Special, "Blockzilla", "A monster that wrecks buildings"),
		EventCategory.BlockMan => new CardInfo(CardCategory.Special, "Blockman", "A hero who fights Blockzilla. Comes to the best cities by himself outside god mode"),
		_ => Unknown(fallback)
	};

	static CardInfo Unknown(string name) => new CardInfo(CardCategory.Special, name.Replace('_', ' ').Trim(), "");
}
