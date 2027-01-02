using Buildings;
using UnityEngine;

/// <summary>The symbols that say what a building or an upgrade is, where its picture alone doesn't.</summary>
internal static class BuildingIcons
{
	public static Sprite Shop => Load("Shop");
	public static Sprite Food => Load("Restaurant");
	public static Sprite BiggerHome => Load("BiggerHome");
	public static Sprite Look => Load("Look");

	internal static Sprite Load(string name) => Resources.Load<Sprite>("Icons/" + name);

	/// <summary>Null for whatever its own picture explains, such as a meteor.</summary>
	public static Sprite Of(GameObject prefab)
	{
		if (prefab.TryGetComponent<Building>(out var building))
			return Category(building) is { } icon ? Load(icon) : null;
		return prefab.TryGetComponent<Bunker>(out _) ? Load("Bunker")
			: prefab.TryGetComponent<Vault>(out _) ? Load("Vault")
			: prefab.TryGetComponent<Generator>(out _) ? Load("Generator") : null;
	}

	internal static string Category(Building building) => building switch
	{
		Building_Normal_Residence => "House",
		Building_Normal_Service_Store => "Shop",
		Building_Normal_Service_Bank => "Bank",
		Building_Normal_Service_Restaurant => "Restaurant",
		Building_PublicService_Hospital => "Hospital",
		Building_PublicService_FireDepartment => "Fire",
		Building_PublicService_PoliceStation => "Police",
		Building_PublicService_MilitaryBase => "Military",
		Building_PublicService_MissileSilo => "Silo",
		UtilityPlant plant => plant.Service == UtilityKind.Power ? "Power" : "Water",
		CleanPlant plant => plant.Service == UtilityKind.Power ? "Power" : "Water",
		AttractionBuilding => "Attraction",
		Office => "Office",
		RobotHangar => "Robot",
		Factory => "Factory",
		Airport => "Airport",
		Harbor => "Harbor",
		SubwayStation => "Subway",
		Bridge => "Bridge",
		BunkerEntrance => "Entrance",
		Resort => "Resort",
		_ => null
	};
}
