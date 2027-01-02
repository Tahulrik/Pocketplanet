using System.Collections.Generic;
using Buildings;
using UnityEngine;

/// <summary>The symbols that say what a building or an upgrade is, where its picture alone doesn't.</summary>
internal static class BuildingIcons
{
	public static Sprite Shop => Load("Shop");
	public static Sprite BiggerHome => Menu("BiggerHome");
	public static Sprite Look => Menu("Look");

	static readonly Dictionary<string, Sprite> Sprites = new();

	internal static Sprite Load(string name)
	{
		if (Sprites.TryGetValue(name, out var sprite) && sprite)
			return sprite;
		return Sprites[name] = Resources.Load<Sprite>("Signs/" + name);
	}

	internal static Sprite Menu(string name) => name is "Hero" or "Office" or "Power" or "Attraction"
		? Load(name)
		: Resources.Load<Sprite>("Icons/" + name);

	internal static Sprite ForCard(GameObject prefab)
	{
		if (prefab.TryGetComponent<Building_Normal_Residence>(out _))
			return Menu("House");
		return Of(prefab);
	}

	/// <summary>Null for whatever its own picture explains, such as a meteor.</summary>
	public static Sprite Of(GameObject prefab)
	{
		if (prefab.TryGetComponent<Building>(out var building))
			return Category(building) is { } icon ? Load(icon) : null;
		return prefab.TryGetComponent<Bunker>(out _) ? Load("Bunker")
			: prefab.TryGetComponent<Generator>(out _) ? Load("Power") : null;
	}

	internal static string Category(Building building) => building switch
	{
		ITemporaryBuilding => null,
		Building_Normal_Service_Store or Building_Normal_Service_Restaurant => "Shop",
		Building_PublicService_Hospital => "Hospital",
		Building_PublicService_FireDepartment => "Fire",
		Building_PublicService_PoliceStation => "Police",
		Building_PublicService_MilitaryBase or Building_PublicService_MissileSilo => "Military",
		UtilityPlant plant => plant.Service == UtilityKind.Power ? "Power" : "Water",
		CleanPlant plant => plant.Service == UtilityKind.Power ? "Power" : "Water",
		AttractionBuilding or Resort => "Attraction",
		Office or Factory => "Office",
		RobotHangar or BlockulaMansion => "Hero",
		Airport or Harbor or SubwayStation => "Transport",
		BunkerEntrance => "Bunker",
		_ => null
	};
}
