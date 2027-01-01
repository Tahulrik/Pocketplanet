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
			return Of(building);
		return prefab.TryGetComponent<Bunker>(out _) ? Load("Bunker")
			: prefab.TryGetComponent<Vault>(out _) ? Load("Vault")
			: prefab.TryGetComponent<Generator>(out _) ? Load("Generator") : null;
	}

	static Sprite Of(Building building) => building switch
	{
		Building_Normal_Residence => Load("House"),
		Building_Normal_Service_Store => Shop,
		Building_Normal_Service_Bank => Load("Bank"),
		Building_Normal_Service_Restaurant => Load("Restaurant"),
		Building_PublicService_Hospital => Load("Hospital"),
		Building_PublicService_FireDepartment => Load("Fire"),
		Building_PublicService_PoliceStation => Load("Police"),
		Building_PublicService_MilitaryBase => Load("Military"),
		Building_PublicService_MissileSilo => Load("Silo"),
		UtilityPlant plant => Load(plant.Service == UtilityKind.Power ? "Power" : "Water"),
		CleanPlant plant => Load(plant.Service == UtilityKind.Power ? "Power" : "Water"),
		AttractionBuilding => Load("Attraction"),
		Office => Load("Office"),
		RobotHangar => Load("Robot"),
		Factory => Load("Factory"),
		Airport => Load("Airport"),
		Harbor => Load("Harbor"),
		SubwayStation => Load("Subway"),
		Bridge => Load("Bridge"),
		BunkerEntrance => Load("Entrance"),
		Resort => Load("Resort"),
		_ => null
	};
}
