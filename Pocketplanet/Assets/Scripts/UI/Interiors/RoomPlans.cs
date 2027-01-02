using System;
using System.Collections.Generic;
using System.Linq;
using Buildings;
using UnityEngine;

/// <summary>Where the rooms are behind each front, in source pixels from its bottom left. They stand on the storeys of docs/building-scale.md.</summary>
internal static class RoomPlans
{
	const float Street = 30;
	const float Doorway = 200;
	const float FirstFloor = 250;
	const float Storey = 140;

	static readonly Dictionary<string, Rect[]> ByFront = Catalogue();

	public static IEnumerable<string> Workplaces => ByFront.Keys;

	/// <summary>Null for a front that is not made for this many rooms.</summary>
	public static IReadOnlyList<Rect> For(Building building, string front)
	{
		int rooms = building.InteriorRooms.Count;
		if (building is Building_Normal_Residence)
			return HomePlan.Create(FacadeMap.For(front), rooms);
		if (!ByFront.TryGetValue(front, out var plan))
			return null;
		if (building is Building_Normal_Service_Store && rooms < plan.Length)
			return plan.Take(rooms).ToArray();
		return plan.Length == rooms ? plan : null;
	}

	public static Rect Around(IReadOnlyList<Rect> rooms) => Rect.MinMaxRect(
		rooms.Min(room => room.xMin), rooms.Min(room => room.yMin), rooms.Max(room => room.xMax), rooms.Max(room => room.yMax));

	static Rect Room(float left, float bottom, float right, float top) => Rect.MinMaxRect(left, bottom, right, top);

	static Rect Ground(float left, float right) => new(left, Street, right - left, Doorway);

	static Rect Upstairs(float left, float right, float floor = FirstFloor) => new(left, floor, right - left, Storey);

	static Dictionary<string, Rect[]> Catalogue()
	{
		var plans = new Dictionary<string, Rect[]>();
		AddShops(plans);
		AddResorts(plans);
		AddStations(plans);
		Add(plans, new[] { Room(75, 60, 705, 260) }, "AirportSmall");
		Add(plans, new[] { Room(700, 260, 1900, 400) }, "Airport", "AirportLarge");
		Add(plans, new[] { Room(75, 50, 485, 270) }, "HarborSmall");
		Add(plans, new[] { Room(60, 50, 740, 270) }, "Harbor", "HarborLarge");
		Add(plans, new[] { Ground(70, 490) }, "SubwayStationSmall");
		Add(plans, new[] { Ground(90, 1110) }, "SubwayStation", "SubwayStationLarge");
		var bank = new[] { Room(110, 90, 340, 290), Room(640, 90, 870, 290) };
		Add(plans, new[] { Room(40, 60, 240, 260), Room(400, 60, 600, 260) }, "Bank");
		Add(plans, bank, "Bank2", "Bank3");
		Add(plans, new[] { Ground(30, 220), Ground(380, 570) },
			"PowerPlant", "PowerPlant2", "PowerPlant3", "WaterPlant", "WaterPlant2", "WaterPlant3");
		Add(plans, new[] { Ground(43, 303), Ground(463, 733) }, "Restaurant");
		Add(plans, new[] { Room(60, 40, 550, 270), Room(560, 40, 760, 270) }, "FactorySmall");
		Add(plans, new[] { Room(80, 40, 930, 400), Room(940, 40, 1650, 400) }, "Factory", "FactoryLarge");
		Add(plans, new[] { Upstairs(40, 390, 260), Ground(40, 390) }, "RobotHangar", "RobotHangarEmpty");
		AddArrivals(plans);
		return plans;
	}

	static void AddShops(Dictionary<string, Rect[]> plans)
	{
		var small = new[] { Ground(38, 231), Ground(391, 595) };
		var medium = new[] { Ground(50, 390), Ground(550, 750), Upstairs(50, 390) };
		var wide = new[] { Ground(21, 411), Ground(571, 961), Upstairs(81, 401), Upstairs(581, 901) };
		foreach (string type in ShopType.All.Select(type => type.Name))
		{
			plans.Add(type + "_Small", small);
			plans.Add(type + "_Medium", medium);
			plans.Add(type + "_Wide", wide);
		}
		Add(plans, small, "Barber");
		Add(plans, new[] { Room(228, 30, 568, 330), Room(38, 30, 218, 330) }, "Hardware");
		Add(plans, wide, "Bakery");
		Add(plans, new[] { Ground(50, 390), Ground(550, 890), Upstairs(50, 390), Upstairs(550, 890) }, "Electric");
	}

	static void AddArrivals(Dictionary<string, Rect[]> plans)
	{
		foreach (var (name, house) in new[] { ("SolarFarm", 320), ("WindFarm", 300), ("SpringWaterworks", 720) })
			Add(plans, new[] { Ground(house + 30, house + 220), Ground(house + 380, house + 570) }, name);
		Add(plans, new[] { Ground(30, 395), Ground(705, 1070) }, "Casino", "Casino2");
		Add(plans, new[] { Ground(330, 695), Ground(1005, 1370) }, "Casino3");
		Add(plans, new[] { Ground(50, 500), Ground(820, 1270) }, "Circus");
		Add(plans, new[] { Ground(210, 990) }, "AlienShip", "Raider");
		Add(plans, new[] { Ground(100, 860), Upstairs(100, 860) }, "BlockulaMansion");
		Add(plans, new[] { Ground(670, 840), Ground(1000, 1170) }, "Zoo");
		foreach (var (name, side) in new[] { ("ThemePark", 0), ("ThemePark2", 0), ("ThemePark3", 0) })
			Add(plans, new[] { Ground(side + 830, side + 1000), Ground(side + 1300, side + 1470) }, name);
		Add(plans, new[] { Ground(40, 500), Ground(800, 1260) }, "GardenPyramid");
		Add(plans, new[] { Ground(40, 350), Ground(650, 960) }, "StarObservatory");
		Add(plans, new[] { Ground(30, 310), Ground(610, 890) }, "Office", "OfficeTall", "OfficeTallLarge");
		Add(plans, new[] { Ground(30, 320), Ground(480, 890) }, "CleanFactory", "CleanFactoryTall", "CleanFactoryTallLarge");
	}

	static void AddResorts(Dictionary<string, Rect[]> plans)
	{
		var lodge = new[] { Ground(50, 310), Ground(470, 730) };
		var hotel = lodge.Concat(new[] { Upstairs(50, 260, 290), Upstairs(520, 730, 290) }).ToArray();
		var grandHotel = new[]
		{
			Ground(30, 250), Ground(550, 770), Upstairs(30, 395, 290), Upstairs(405, 770, 290),
			Upstairs(30, 395, 430), Upstairs(405, 770, 430)
		};
		Add(plans, lodge, "SkiLodge", "BeachLodge", "CountryHouse", "DesertLodge");
		Add(plans, hotel, "SkiHotel", "BeachHotel", "CountryHotel", "DesertHotel");
		Add(plans, grandHotel, "SkiGrandHotel", "BeachGrandHotel", "CountryGrandHotel", "DesertGrandHotel");
	}

	static void AddStations(Dictionary<string, Rect[]> plans)
	{
		foreach (var (name, first) in new[] { ("FireStation", 44), ("Hospital", 102), ("Police", 63), ("MilitaryBase", 63) })
		{
			Add(plans, new[] { Ground(first - 5, first + 220), Ground(first + 380, first + 605) }, name + "Small");
			Add(plans, new[] { Ground(first, first + 390), Ground(first + 690, first + 1080) }, name, name + "Large");
		}
	}

	static void Add(Dictionary<string, Rect[]> plans, Rect[] rooms, params string[] fronts)
	{
		foreach (string front in fronts)
			plans.Add(front, rooms);
	}
}
