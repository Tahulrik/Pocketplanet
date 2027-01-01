using System.Linq;
using Buildings;
using PocketPlanet.Planet;
using UnityEditor;
using UnityEngine;

// The numbers are the ones of PlotRules, which a script outside the game can't read.
// Makes the prefab of every shop plot and of every home that came with the plots, from the older ones.
public static class MakePlots
{
	const string Root = "Assets/Resources/Buildings/";
	const string Folder = Root + "Plots";
	const string Shop = Root + "Special/Building_Normal_Store_Barber.prefab";

	public static string Run()
	{
		if (!AssetDatabase.IsValidFolder(Folder))
			AssetDatabase.CreateFolder(Root.TrimEnd('/'), "Plots");
		foreach (var plot in new[] { PlotSize.Small, PlotSize.Medium, PlotSize.Wide })
			MakeShop(plot);
		MakeHomes("House_Medium", 4, PlotSize.Medium, "SmallHouses/Building_Small_001");
		MakeHomes("House_Wide", 4, PlotSize.Wide, "SmallHouses/Building_Small_001");
		MakeHomes("Flats_Medium", 5, PlotSize.Medium, "MediumHouses/Building_Medium");
		MakeHomes("Flats_Wide", 5, PlotSize.Wide, "MediumHouses/Building_Medium");
		MakeHomes("Tower_Small", 5, PlotSize.Small, "LargeHouses/Building_Big_001");
		MakeHomes("Tower_Wide", 5, PlotSize.Wide, "LargeHouses/Building_Big_001");
		AssetDatabase.SaveAssets();
		return string.Join("\n", Resources.LoadAll<Building>("Buildings/Plots").Select(plot =>
			$"{plot.name} {SizeOf(plot.GetComponent(PlotType)).intValue} {plot.GetComponent<Building>().buildingSize} {plot.GetComponent<Building>().MaxInhabitants} {PlanetFootprint.For(plot.gameObject).Width}"));
	}

	static System.Type PlotType => System.Type.GetType("Buildings.BuildingPlot, Assembly-CSharp", true);
	static SerializedProperty SizeOf(Component plot) => new SerializedObject(plot).FindProperty("size");

	static int Residents(PlotSize plot, BuildingSize level) => new[,] { { 1, 3, 5 }, { 2, 4, 7 }, { 3, 6, 10 } }
		[(int)plot, level == BuildingSize.Large ? 2 : level == BuildingSize.Medium ? 1 : 0];

	static void MakeShop(PlotSize plot) => Edit(Shop, $"{Folder}/Shop_{plot}.prefab", shop =>
	{
		Stand(shop, plot, Resources.Load<Sprite>("ShopFronts/General store_" + plot));
		var data = new SerializedObject(shop.GetComponent<Building_Normal_Service_Store>());
		data.FindProperty("originalTrade").intValue = 0;
		data.ApplyModifiedPropertiesWithoutUndo();
	});

	static void MakeHomes(string front, int looks, PlotSize plot, string from)
	{
		for (int i = 1; i <= looks; i++)
		{
			string name = $"{front}_{i}";
			Edit($"{Root}{from}.prefab", $"{Folder}/{name}.prefab", home =>
			{
				Stand(home, plot, Resources.Load<Sprite>("HomeFronts/" + name));
				var building = home.GetComponent<Building>();
				building.MaxInhabitants = Residents(plot, building.buildingSize);
			});
		}
	}

	static void Stand(GameObject building, PlotSize plot, Sprite front)
	{
		var size = SizeOf(building.AddComponent(PlotType));
		size.intValue = (int)plot;
		size.serializedObject.ApplyModifiedPropertiesWithoutUndo();
		building.transform.position = Vector3.zero;
		building.transform.Find("Graphics/Building").GetComponent<SpriteRenderer>().sprite = front;
		foreach (var box in building.GetComponentsInChildren<BoxCollider2D>())
		{
			box.size = front.bounds.size;
			box.offset = front.bounds.center;
		}
		building.GetComponentInChildren<EventCost>().Cost = new[] { 5, 8, 12 }[(int)plot];
		var footprint = building.TryGetComponent<PlanetFootprint>(out var old) ? old : building.AddComponent<PlanetFootprint>();
		footprint.Configure(new[] { .64f, .80f, .99f }[(int)plot], RowPreference.Any, PlacementRuleKind.LandOnly);
	}

	static void Edit(string from, string to, System.Action<GameObject> change)
	{
		var building = PrefabUtility.LoadPrefabContents(from);
		change(building);
		PrefabUtility.SaveAsPrefabAsset(building, to);
		PrefabUtility.UnloadPrefabContents(building);
	}
}
