using Buildings;
using UnityEngine;
using static HouseWidgets;

internal static class WorkplaceLayout
{
	// Source pixels of concrete below the silo's ground line. The rooms start under it.
	const float SiloFooting = 40f;

	// Sprite-local bounds. A negative lower edge extends the cutaway below the surface.
	public static Rect Opening(Building building, Rect sprite) => building is GrowingLandmark { Level: > 1 } landmark
		? GroundFloor(UsualOpening(building, sprite), landmark.FullHeight / sprite.height) : UsualOpening(building, sprite);

	// The storeys a landmark gains stand on top of its rooms.
	static Rect GroundFloor(Rect usual, float share) =>
		Rect.MinMaxRect(usual.xMin, usual.yMin * share, usual.xMax, usual.yMax * share);

	static Rect UsualOpening(Building building, Rect sprite) => building is Building_Normal_Service_Store
		? ShopLayout.Opening(PlotRules.SizeOf(building)) : building is IStartsSmall { IsSmall: true } ? SmallFrontLayout.Opening(building, sprite) : building.Workplace.All[0].Art switch
	{
		WorkplaceArt.Bank => Rect.MinMaxRect(.126f, .31f, .874f, .615f),
		WorkplaceArt.Restaurant => Rect.MinMaxRect(.065f, .088f, .935f, .545f),
		WorkplaceArt.Fire => UpperFloors(Rect.MinMaxRect(.045f, .191f, .955f, .766f), 1306f, sprite),
		WorkplaceArt.Hospital => UpperFloors(Rect.MinMaxRect(.076f, .204f, .924f, .805f), 1233f, sprite),
		WorkplaceArt.Police or WorkplaceArt.Armory => UpperFloors(Rect.MinMaxRect(.055f, .289f, .945f, .813f), 892f, sprite),
		WorkplaceArt.Lounge or WorkplaceArt.BeachBar => ResortOpening(building.Workplace.All.Count),
		WorkplaceArt.Shaft => Rect.MinMaxRect(.018f, -.8f * sprite.width / sprite.height, .982f, -SiloFooting / sprite.height),
		_ => Rect.MinMaxRect(.048f, .084f, .952f, .308f)
	};

	// An enlarged station keeps its ground floor and roof, so only the part between them grows.
	static Rect UpperFloors(Rect usual, float usualHeight, Rect sprite)
	{
		float ratio = usualHeight / sprite.height;
		return Rect.MinMaxRect(usual.xMin, usual.yMin * ratio, usual.xMax, 1f - (1f - usual.yMax) * ratio);
	}

	static Rect ResortOpening(int rooms) => rooms switch
	{
		2 => Rect.MinMaxRect(.065f, .088f, .935f, .545f),
		4 => Rect.MinMaxRect(.05f, .055f, .95f, .68f),
		_ => Rect.MinMaxRect(.035f, .042f, .965f, .655f)
	};

	public static void Furnish(RectTransform opening, Building building, RoomTile[] tiles, System.Action<InteriorRoom> select)
	{
		var rooms = building.Workplace.All;
		var kind = rooms[0].Art;
		if (kind == WorkplaceArt.Shaft)
			Framing(opening);
		foreach (var room in rooms)
		{
			var slot = building is Building_Normal_Service_Store ? ShopLayout.Slot(PlotRules.SizeOf(building), room.Index)
				: kind is WorkplaceArt.Lounge or WorkplaceArt.BeachBar ? ResortSlot(room.Index, rooms.Count) : building is IStartsSmall { IsSmall: true } ? SmallFrontLayout.Slot(room.Index, rooms.Count) : Slot(kind, room.Index);
			var size = opening.rect.size;
			var area = new Rect(Vector2.Scale(size, slot.position), Vector2.Scale(size, slot.size));
			var tile = new RoomTile(opening, room, RoomAtlas.Of(room), select, area);
			tiles[room.Index] = tile;
			if (room.Art == WorkplaceArt.Shaft && building is Building_PublicService_MissileSilo { HasLauncher: true } silo)
				LaunchBay(tile, silo);
		}
	}

	// Two rooms a floor from the ground up. The lodge keeps its front door between them.
	static Rect ResortSlot(int index, int rooms)
	{
		float span = rooms == 2 ? .405f : .5f;
		float height = 2f / rooms;
		return new Rect(index % 2 == 0 ? 0 : 1 - span, 1 - (index / 2 + 1) * height, span, height);
	}

	static Rect Slot(WorkplaceArt kind, int index)
	{
		if (kind == WorkplaceArt.Shaft)
			return index == 0 ? new Rect(.545f, .015f, .44f, .96f)
				: new Rect(.016f, .015f + (index - 1) * .48f, .529f, .48f);
		if (kind is WorkplaceArt.Fire or WorkplaceArt.Police or WorkplaceArt.Hospital or WorkplaceArt.Armory)
			return new Rect(0, index == 0 ? .5f : 0, 1, .5f);
		float span = kind switch
		{
			WorkplaceArt.Restaurant => .405f,
			WorkplaceArt.Water or WorkplaceArt.Power => .344f,
			_ => .5f
		};
		return new Rect(index == 0 ? 0 : 1 - span, 0, span, 1);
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
