using UnityEngine;

namespace Buildings
{
	internal readonly struct SignMount
	{
		public Vector2 Position { get; }
		public Vector2 Size { get; }
		public string Style { get; }

		SignMount(Vector2 position, Vector2 size, string style)
		{
			Position = position;
			Size = size;
			Style = style;
		}

		public static SignMount For(Building owner, Sprite front)
		{
			string art = front.name;
			Vector2 origin = front.bounds.min;
			Vector2 size = front.bounds.size;
			float middle = size.x / 2;
			Rect door = FacadeMap.For(art)?.Door ?? default;
			bool small = art.EndsWith("Small");
			SignMount Panel(float x, float y, float width = .20f, float height = .14f) =>
				new(origin + new Vector2(x, y), new Vector2(width, height), "Mounted");
			SignMount Board(float x, float roof, float width = .20f) =>
				new(origin + new Vector2(x, roof - .02f), Vector2.one * width, "Billboard");

			return owner switch
			{
				Bridge => new(new Vector2(0, BridgeDesign.DeckBottom - .05f), new Vector2(.20f, .14f), "Mounted"),
				Building_Normal_Service_Store or Building_Normal_Service_Restaurant =>
					Board(.112f, BuildingSign.RoofOf(art), .17f),
				Building_PublicService_MissileSilo => Panel(door.xMin - .062f, .052f, .115f, .09f),
				BunkerEntrance => Panel(middle, .47f, .22f, .15f),
				Zoo or ThemePark or Circus => Panel(door.center.x, door.yMax + .035f),
				AlienShip => Panel(middle, .25f, .20f, .14f),
				BlockulaMansion => Panel(middle, .245f),
				Casino => Panel(middle, art switch { "Casino2" => 1.08f, "Casino3" => 1.57f, _ => .58f }),
				AttractionBuilding when art == "StarObservatory" => Panel(middle, .455f),
				AttractionBuilding => Panel(door.xMin - .07f, .085f, .14f, .11f),
				Building_PublicService_Hospital => Panel(door.center.x, .265f, .22f, .145f),
				Building_PublicService_PoliceStation or Building_PublicService_FireDepartment => Panel(door.center.x, .245f),
				EmergencyStation => Panel(door.center.x, small ? .245f : StationModules.RoofHeight(front) - .015f),
				Office => Panel(middle, size.y - (art.EndsWith("Large") ? .34f : .16f)),
				CleanFactory => Panel(.165f, size.y - .22f),
				UtilityPlant => art == "WaterPlant3" ? Panel(.20f, .74f, .22f, .22f) : Panel(.30f, .26f, .22f, .22f),
				CleanPlant => Panel(door.center.x, .26f, .22f, .22f),
				RobotHangar => Panel(.215f, .435f, .20f, .14f),
				Factory when small => Panel(.69f, .335f, .17f, .13f),
				Factory => Panel(.40f, .275f, .18f, .14f),
				Building_Normal_Service_Bank => Panel(middle, art == "Bank" ? .28f : size.y - .35f, .18f, .13f),
				SubwayStation => Panel(middle, small ? .32f : size.y - .55f, .20f, .14f),
				Airport => Panel(small ? .39f : 1.185f, small ? .31f : size.y - .68f),
				Harbor => Panel(small ? .275f : .405f, small ? .275f : size.y - .765f),
				Resort when art is "CountryGrandHotel" or "SkiGrandHotel" or "DesertGrandHotel" => Panel(middle, .765f, .18f, .12f),
				Resort when art is "CountryHouse" or "SkiLodge" or "DesertLodge" => Panel(middle, .28f, .16f, .105f),
				Resort when art.EndsWith("GrandHotel") => Panel(middle, .70f, .18f, .12f),
				Resort when art.EndsWith("Hotel") => Panel(middle, .295f, .18f, .11f),
				Resort => Panel(door.center.x, door.yMax, .16f, .105f),
				_ => Panel(middle, size.y - .12f, .18f, .12f)
			};
		}
	}
}
