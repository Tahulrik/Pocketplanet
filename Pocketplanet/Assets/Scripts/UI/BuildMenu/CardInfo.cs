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
		IsReserved = false;
	}

	CardInfo(CardInfo card, bool underground, bool needsGodMode, bool isReserved)
	{
		this = card;
		IsReserved = isReserved;
		if (isReserved)
			Category = CardCategory.Special;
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

	/// <summary>Comes to stay. The player can build it when it came without finding a place.</summary>
	public bool IsReserved { get; }

	public static CardInfo Of(GameObject prefab) => new CardInfo(Describe(prefab),
		prefab.TryGetComponent<IBuried>(out _), ComesByItself(prefab),
		prefab.TryGetComponent<IComesByItself>(out var visitor) && visitor is not ITemporaryBuilding);

	static bool ComesByItself(GameObject prefab) => prefab.TryGetComponent<IComesByItself>(out _)
		|| prefab.TryGetComponent<EventTypeTag>(out var tag) && tag._EventType != EventCategory.Building;

	/// <summary>Shops and homes are offered once for each plot. What they become is chosen later. Every city has its bank from the start.</summary>
	public static bool IsOffered(GameObject prefab)
	{
		if (prefab.TryGetComponent<AlienShip>(out _) || prefab.TryGetComponent<VillainLair>(out _))
			return false;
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
			return new CardInfo(CardCategory.Special, "Bunker", "Underground shelter");
		if (prefab.TryGetComponent<Vault>(out _))
			return new CardInfo(CardCategory.Services, "Vault", $"Room for {Treasury.VaultRoom} more points");
		if (prefab.TryGetComponent<Generator>(out _))
			return new CardInfo(CardCategory.Utilities, "Backup generator", "Local backup power");
		return prefab.TryGetComponent<EventTypeTag>(out var tag) ? OfEvent(tag._EventType, prefab.name) : Unknown(prefab.name);
	}

	static CardInfo OfBuilding(Building building) => building switch
	{
		Building_Normal_Residence home => OfHome(home, PlotRules.For(home)),
		Building_Normal_Service_Bank => new CardInfo(CardCategory.Services, "Planet Bank", "City treasury"),
		Building_Normal_Service_Restaurant => new CardInfo(CardCategory.Shops, "Restaurant", "A local place to eat"),
		Building_Normal_Service_Store shop => OfShop(PlotRules.SizeOf(shop)),
		Building_PublicService_Hospital => new CardInfo(CardCategory.Services, "Hospital", "Emergency care"),
		Building_PublicService_FireDepartment => new CardInfo(CardCategory.Services, "Fire station", "Fire and rescue"),
		Building_PublicService_PoliceStation => new CardInfo(CardCategory.Services, "Police station", "Neighborhood patrols"),
		Building_PublicService_MilitaryBase => new CardInfo(CardCategory.Services, "Military base", "Ground and air defense"),
		UtilityPlant plant => new CardInfo(CardCategory.Utilities, plant.Service + " plant",
			$"City {plant.Service.ToString().ToLowerInvariant()} supply"),
		CleanPlant plant => new CardInfo(CardCategory.Utilities, plant.Title,
			$"Clean {plant.Service.ToString().ToLowerInvariant()}"),
		Circus => new CardInfo(CardCategory.Special, "Traveling circus", "A short stay under the big top"),
		AttractionBuilding attraction => new CardInfo(CardCategory.Special, attraction.Title,
			"A day out in the city"),
		Office => new CardInfo(CardCategory.Utilities, "Office", "Office jobs"),
		CleanFactory => new CardInfo(CardCategory.Utilities, "Clean factory",
			"Clean manufacturing"),
		Factory => new CardInfo(CardCategory.Utilities, "Factory", "Local manufacturing"),
		Airport => new CardInfo(CardCategory.Utilities, "Airport", "Air travel"),
		Bridge => new CardInfo(CardCategory.Utilities, "Bridge", "A road across the water"),
		Harbor => new CardInfo(CardCategory.Utilities, "Harbor", "Sea travel"),
		SubwayStation => new CardInfo(CardCategory.Utilities, "Subway station", "Underground travel"),
		BunkerEntrance => new CardInfo(CardCategory.Special, "Bunker entrance", "Shelter access"),
		Building_PublicService_MissileSilo => new CardInfo(CardCategory.Special, "Missile silo", "Launch facilities"),
		TimeMachine => new CardInfo(CardCategory.Special, "Time machine", "Visitors from another age"),
		AlienShip => new CardInfo(CardCategory.Special, "Alien ship", "Friendly visitors from space"),
		VillainLair => new CardInfo(CardCategory.Special, "Block Luthor’s lair", "A secret laboratory"),
		BlockulaMansion => new CardInfo(CardCategory.Special, "Blockula’s mansion", "A frightening ally after dark"),
		RobotHangar => new CardInfo(CardCategory.Special, "Giant robot", "A guardian on standby"),
		Resort => new CardInfo(CardCategory.Special, "Resort", "Mountain, beach or countryside"),
		_ => Unknown(building.name)
	};

	static CardInfo OfHome(Building_Normal_Residence home, PlotRules rules) => new CardInfo(CardCategory.Homes, home.DisplayName,
		$"2 rooms · {rules.Residents(BuildingSize.Small)} {(rules.Residents(BuildingSize.Small) == 1 ? "resident" : "residents")}");

	static CardInfo OfShop(PlotSize plot) => new CardInfo(CardCategory.Shops, $"{plot} shop",
		"2 rooms · General store");

	static CardInfo OfEvent(EventCategory type, string fallback) => type switch
	{
		EventCategory.Mafia => new CardInfo(CardCategory.Special, "Mafia", "Organized crime"),
		EventCategory.Robber => new CardInfo(CardCategory.Special, "Robber", "A thief on the loose"),
		EventCategory.Fire => new CardInfo(CardCategory.Special, "Fire", "Drop on a building to set it on fire"),
		EventCategory.Meteor => new CardInfo(CardCategory.Special, "Meteor", "A visitor from space"),
		EventCategory.MeteorShower => new CardInfo(CardCategory.Special, "Meteor shower", "A storm of falling rocks"),
		EventCategory.Blockzilla => new CardInfo(CardCategory.Special, "Blockzilla", "Trouble on a very large scale"),
		EventCategory.BlockMan => new CardInfo(CardCategory.Special, "Blockman", "Give a resident a secret identity"),
		_ => Unknown(fallback)
	};

	static CardInfo Unknown(string name) => new CardInfo(CardCategory.Special, name.Replace('_', ' ').Trim(), "");
}
