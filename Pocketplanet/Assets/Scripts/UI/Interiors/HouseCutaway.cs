using Buildings;
using UnityEngine;
using static HouseWidgets;

internal sealed class HouseCutaway
{
	readonly RectTransform opening;
	readonly Vector3 centre;
	readonly float width;
	readonly Building house;

	public SpriteRenderer Facade { get; }
	public RoomTile[] Tiles { get; }
	public Bounds Frame { get; }

	public HouseCutaway(Transform parent, SpriteRenderer facade, Building house, System.Action<InteriorRoom> select)
	{
		Facade = facade;
		this.house = house;
		var home = house as Building_Normal_Residence;
		var sprite = facade.sprite;
		Tiles = new RoomTile[house.InteriorRooms.Count];
		var front = home != null ? WindowArea(house.buildingSize, sprite.rect) : WorkplaceLayout.Opening(house.Workplace, sprite.rect);
		var bounds = facade.localBounds;
		var frame = bounds;
		frame.Encapsulate(bounds.min + Vector3.up * (front.yMin * bounds.size.y));
		Frame = frame;
		centre = bounds.min + Vector3.Scale(bounds.size, front.center);
		width = bounds.size.x * front.width;
		float height = bounds.size.y * front.height;
		int columns = home != null && house.buildingSize == BuildingSize.Small ? 2 : 1;
		float layoutWidth = columns * RoomTile.Width;
		float layoutHeight = layoutWidth * height / width;
		opening = OverlayFactory.CreateRect(parent, "Rooms");
		opening.sizeDelta = new Vector2(layoutWidth, layoutHeight);
		if (home == null)
		{
			WorkplaceLayout.Furnish(opening, house, Tiles, select);
			RefreshState();
			return;
		}
		float entrance = columns == 2 ? FrameEntrance(facade.sprite.rect, front) : 0;
		float roomHeight = (layoutHeight - entrance) * columns / Tiles.Length;
		var atlas = Resources.Load<Texture2D>("HomeRooms");
		foreach (var room in home.Rooms.All)
		{
			int i = room.Index;
			var area = new Rect(i % columns * RoomTile.Width, i / columns * roomHeight, RoomTile.Width, roomHeight);
			Tiles[i] = new RoomTile(opening, room, atlas, select, area);
		}
		RefreshState();
	}

	public void RefreshState()
	{
		for (int i = 0; i < Tiles.Length; i++)
		{
			Tiles[i].ShowWealth(house.Wealth.Value);
			Tiles[i].ShowDamage(house.StageOfRoom(i));
			Tiles[i].ShowWork();
		}
	}

	// Townhouse doors rise above the neighbouring window frames. Fit a transom over each window.
	float FrameEntrance(Rect sprite, Rect front)
	{
		float doorTop = sprite.height > sprite.width ? .365f : .48f;
		float height = (doorTop - front.yMin) * opening.rect.height / front.height;
		float span = (front.width - .335f) * opening.rect.width / front.width / 2f;
		float x = (opening.rect.width - span) / 2;
		AddTransom(-x, span, height);
		AddTransom(x, span, height);
		return height;
	}

	void AddTransom(float x, float span, float height)
	{
		var beam = Panel(opening, "Window frame", x, opening.rect.yMin + height / 2, span, height, Ink);
		Panel(beam.transform, "Sill", 0, height / 2 - 20, span, 40, new Color32(247, 215, 164, 255));
		float pane = (span - 56) / 3;
		for (int i = -1; i <= 1; i++)
			Panel(beam.transform, "Glass", i * (pane + 14), -20, pane, height - 72, new Color32(84, 138, 155, 255));
	}

	// Normalized window bays above the entrance and below the cornice, measured from the sprite's lower left.
	static Rect WindowArea(BuildingSize size, Rect sprite) => size switch
	{
		BuildingSize.Large => Rect.MinMaxRect(.06f, .103f, .94f, .943f),
		BuildingSize.Medium => Rect.MinMaxRect(.078f, .18f, .922f, .915f),
		_ when sprite.height > sprite.width => Rect.MinMaxRect(.08f, .265f, .92f, .87f),
		_ => Rect.MinMaxRect(.075f, .348f, .925f, .87f)
	};

	public void Project(Camera camera)
	{
		var source = Facade.transform;
		var position = camera.WorldToScreenPoint(source.TransformPoint(centre));
		var rotation = Quaternion.Inverse(camera.transform.rotation) * source.rotation;
		float pixelsPerUnit = camera.pixelHeight / (2f * camera.orthographicSize);
		opening.SetPositionAndRotation((Vector2)position, rotation);
		opening.localScale = Vector3.one * (width * source.lossyScale.x * pixelsPerUnit / opening.rect.width);
	}
}
