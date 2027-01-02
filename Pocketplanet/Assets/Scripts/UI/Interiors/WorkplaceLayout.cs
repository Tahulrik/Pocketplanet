using Buildings;
using UnityEngine;
using static HouseWidgets;

/// <summary>Places the rooms of buildings that <see cref="RoomPlans"/> does not know: those below the ground, and the hangar.</summary>
internal static class WorkplaceLayout
{
	// Source pixels of concrete below the silo's ground line. The rooms start under it.
	const float SiloFooting = 40f;
	const int RoomsWithoutHall = 3;
	// The part of the silo's depth that its waiting room takes, over the full width.
	const float SiloHall = .34f;

	// Sprite-local bounds. A negative lower edge extends the cutaway below the surface.
	public static Rect Opening(Building building, Rect sprite) => building is IGrows { Growth: { Level: > 1 } } plan
		? GroundFloor(UsualOpening(building, sprite), plan.RoomFrontHeight / sprite.height) : UsualOpening(building, sprite);

	// The storeys a building gains stand on top of its rooms.
	static Rect GroundFloor(Rect usual, float share) =>
		Rect.MinMaxRect(usual.xMin, usual.yMin * share, usual.xMax, usual.yMax * share);

	static Rect UsualOpening(Building building, Rect sprite) => building is IStartsSmall { IsSmall: true } ? SmallFrontLayout.Opening(building, sprite) : building.Workplace.All[0].Art switch
	{
		WorkplaceArt.Hall => HallOpening(building),
		WorkplaceArt.Shaft => Rect.MinMaxRect(.018f, -SiloDepth(building) * sprite.width / sprite.height, .982f, -SiloFooting / sprite.height),
		_ => Rect.MinMaxRect(.048f, .084f, .952f, .308f)
	};

	static float SiloDepth(Building silo) => silo.Workplace.All.Count > RoomsWithoutHall ? 1.2f : .8f;

	// Below the name on the front. The airport keeps its door, or the hall would be far too wide for its height.
	static Rect HallOpening(Building building) => building switch
	{
		Harbor => Rect.MinMaxRect(.051f, .048f, .627f, .277f),
		Airport => Rect.MinMaxRect(.345f, .054f, .94f, .375f),
		_ => Rect.MinMaxRect(.075f, .03f, .925f, .47f)
	};

	public static void Furnish(RectTransform opening, Building building, RoomTile[] tiles, System.Action<InteriorRoom> select)
	{
		var rooms = building.Workplace.All;
		var kind = rooms[0].Art;
		if (kind == WorkplaceArt.Shaft)
			Framing(opening);
		foreach (var room in rooms)
		{
			var slot = building is IStartsSmall { IsSmall: true } ? SmallFrontLayout.Slot(room.Index, rooms.Count) : kind == WorkplaceArt.Shaft ? SiloSlot(room.Index, rooms.Count) : Slot(kind, room.Index);
			var size = opening.rect.size;
			var area = new Rect(Vector2.Scale(size, slot.position), Vector2.Scale(size, slot.size));
			var art = building is Harbor && room.Art == WorkplaceArt.Hall
				? Resources.Load<Texture2D>("HarborHall") : RoomAtlas.Of(room);
			var tile = new RoomTile(opening, room, art, select, area);
			tiles[room.Index] = tile;
			if (room.Art == WorkplaceArt.Hall && building.WaitingRoom is { } hall)
				tile.AddSeats(hall.Places);
			if (room.Art == WorkplaceArt.Shaft && building is Building_PublicService_MissileSilo { HasLauncher: true } silo)
				LaunchBay(tile, silo);
		}
	}

	static Rect SiloSlot(int index, int rooms)
	{
		if (index == RoomsWithoutHall)
			return new Rect(.016f, .012f, .969f, SiloHall);
		var usual = index == 0 ? new Rect(.545f, .015f, .44f, .96f)
			: new Rect(.016f, .015f + (index - 1) * .48f, .529f, .48f);
		if (rooms == RoomsWithoutHall)
			return usual;
		float rest = 1 - SiloHall;
		return new Rect(usual.x, SiloHall + usual.y * rest, usual.width, usual.height * rest);
	}

	static Rect Slot(WorkplaceArt kind, int index)
	{
		if (kind == WorkplaceArt.Hall)
			return new Rect(0, 0, 1, 1);
		return new Rect(index * .5f, 0, .5f, 1);
	}

	static void Framing(RectTransform parent)
	{
		var size = parent.rect.size;
		Panel(parent, "Underground lining", 0, 0, size.x + 8, size.y + 8, Ink);
		Panel(parent, "Steel casing", 0, 0, size.x, size.y, new Color32(95, 111, 130, 255));
	}

	static void LaunchBay(RoomTile tile, Building_PublicService_MissileSilo silo)
	{
		var rocket = silo.missilePrefab.GetComponent<SpriteRenderer>().sprite;
		var missile = Panel(tile.Bounds, "Interceptor", 0, 0, RoomTile.Width * .55f,
			tile.Bounds.rect.height * .81f, Color.white, rocket);
		missile.preserveAspect = true;
	}
}
