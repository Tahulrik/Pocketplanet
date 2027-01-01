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
	}

	CardInfo(CardInfo card, bool underground)
	{
		this = card;
		Underground = underground;
	}

	public CardCategory Category { get; }
	public string Name { get; }
	public string Detail { get; }
	/// <summary>Whatever is buried goes below the street, everything else stands on the surface.</summary>
	public bool Underground { get; }

	public static CardInfo Of(GameObject prefab) => new CardInfo(Describe(prefab), prefab.TryGetComponent<IBuried>(out _));

	/// <summary>Bigger homes only come from upgrades and events, never straight from the menu.</summary>
	public static bool IsOffered(GameObject prefab) =>
		!prefab.TryGetComponent<Building_Normal_Residence>(out var home) || home.buildingSize == BuildingSize.Small;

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
		Building_Normal_Residence home => new CardInfo(CardCategory.Homes, home.buildingSize + " house", "A home for residents"),
		Building_Normal_Service_Bank => new CardInfo(CardCategory.Services, "Planet Bank", "Keeps the residents' money"),
		Building_Normal_Service_Restaurant => new CardInfo(CardCategory.Shops, "Restaurant", "Sells food"),
		Building_Normal_Service_Store shop => OfShop(shop.Products),
		Building_PublicService_Hospital => new CardInfo(CardCategory.Services, "Hospital", "Sends medics to the injured"),
		Building_PublicService_FireDepartment => new CardInfo(CardCategory.Services, "Fire station", "Sends crews to put out fires"),
		Building_PublicService_PoliceStation => new CardInfo(CardCategory.Services, "Police station", "Sends officers after criminals"),
		Building_PublicService_MilitaryBase => new CardInfo(CardCategory.Services, "Military base", "Sends soldiers, tanks and jets after Blockzilla"),
		UtilityPlant plant => new CardInfo(CardCategory.Utilities, plant.Service + " plant",
			$"Supplies the city with {plant.Service.ToString().ToLowerInvariant()}. Needs a worker"),
		Factory => new CardInfo(CardCategory.Utilities, "Factory", "Makes goods for nearby shops, but smokes out homes"),
		Airport => new CardInfo(CardCategory.Utilities, "Airport", "A plane to another airport"),
		Bridge => new CardInfo(CardCategory.Utilities, "Bridge", "Vehicles cross the sea. A walkway can be added for people"),
		Harbor => new CardInfo(CardCategory.Utilities, "Harbor", "A ship to another harbor"),
		SubwayStation => new CardInfo(CardCategory.Utilities, "Subway station", "Trains to the other stations"),
		BunkerEntrance => new CardInfo(CardCategory.Special, "Bunker entrance", "The way down to bunkers nearby"),
		Building_PublicService_MissileSilo => new CardInfo(CardCategory.Special, "Missile silo", "Shoots down meteors and launches rockets"),
		Resort => new CardInfo(CardCategory.Special, "Resort", "Skiing on a snowy mountain, bathing on a beach, a garden elsewhere"),
		_ => Unknown(building.name)
	};

	static CardInfo OfShop(Goods goods) => goods switch
	{
		Goods.Food => new CardInfo(CardCategory.Shops, "Doughnut shop", "Sells food"),
		Goods.Construction => new CardInfo(CardCategory.Shops, "Tool shop", "Sells construction supplies"),
		Goods.Haircuts => new CardInfo(CardCategory.Shops, "Barber", "Gives haircuts"),
		Goods.Electronics => new CardInfo(CardCategory.Shops, "Electronics shop", "Sells electronics"),
		_ => new CardInfo(CardCategory.Shops, "Shop", "Sells goods")
	};

	static CardInfo OfEvent(EventCategory type, string fallback) => type switch
	{
		EventCategory.Mafia => new CardInfo(CardCategory.Special, "Mafia", "Mobsters extort shops and people"),
		EventCategory.Robber => new CardInfo(CardCategory.Special, "Robber", "Robs shops and people"),
		EventCategory.Meteor => new CardInfo(CardCategory.Special, "Meteor", "Hits the spot you drop it on"),
		EventCategory.MeteorShower => new CardInfo(CardCategory.Special, "Meteor shower", "Many meteors at once"),
		EventCategory.Blockzilla => new CardInfo(CardCategory.Special, "Blockzilla", "A monster that wrecks buildings"),
		EventCategory.BlockMan => new CardInfo(CardCategory.Special, "Blockman", "A hero who fights Blockzilla"),
		_ => Unknown(fallback)
	};

	static CardInfo Unknown(string name) => new CardInfo(CardCategory.Special, name.Replace('_', ' ').Trim(), "");
}
