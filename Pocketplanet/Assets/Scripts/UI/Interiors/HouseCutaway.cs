using System.Linq;
using Buildings;
using UnityEngine;
using static HouseWidgets;

internal sealed class HouseCutaway
{
	const float RoomShape = 1.4f;
	// Source pixels.
	const float LowestFlats = 1000;
	const float WallEdge = 46;
	const float EntranceTop = 262;
	const float DoorFrame = 31;
	const float PaneWidth = 51;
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
		var front = home != null ? WindowArea(sprite.rect) : WorkplaceLayout.Opening(house, sprite.rect);
		var bounds = facade.localBounds;
		var frame = bounds;
		frame.Encapsulate(bounds.min + Vector3.up * (front.yMin * bounds.size.y));
		Frame = frame;
		centre = bounds.min + Vector3.Scale(bounds.size, front.center);
		width = bounds.size.x * front.width;
		float height = bounds.size.y * front.height;
		float entrance = home != null && !IsFlats(sprite.rect) ? EntranceTop - front.yMin * sprite.rect.height : 0;
		int columns = home != null ? Columns(Tiles.Length, front.width * sprite.rect.width, front.height * sprite.rect.height - entrance) : 1;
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
		if (entrance > 0)
			FrameEntrance(sprite, front, entrance);
		float scale = layoutWidth / (front.width * sprite.rect.width);
		float roomHeight = (layoutHeight - entrance * scale) * columns / Tiles.Length;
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

	// As many columns as it takes to keep the rooms closest to the shape of their pictures.
	static int Columns(int rooms, float wide, float high) =>
		Enumerable.Range(1, rooms).Where(columns => rooms % columns == 0)
			.OrderBy(columns => Mathf.Abs(Mathf.Log(wide / columns / (high * columns / rooms) / RoomShape))).First();

	// Townhouse doors rise above the neighbouring window frames. Fit a transom over the windows beside the door.
	void FrameEntrance(Sprite sprite, Rect front, float height)
	{
		var door = FacadeMap.For(sprite.name).Door;
		float left = front.xMin * sprite.rect.width;
		float right = front.xMax * sprite.rect.width;
		float scale = opening.rect.width / (right - left);
		AddTransom(left, door.xMin * sprite.pixelsPerUnit - DoorFrame);
		AddTransom(door.xMax * sprite.pixelsPerUnit + DoorFrame, right);

		void AddTransom(float from, float to) =>
			Transom(opening.rect.xMin + ((from + to) / 2 - left) * scale, (to - from) * scale, height * scale,
				Mathf.Max(1, Mathf.RoundToInt((to - from) / PaneWidth)));
	}

	void Transom(float x, float span, float height, int panes)
	{
		var beam = Panel(opening, "Window frame", x, opening.rect.yMin + height / 2, span, height, Ink);
		Panel(beam.transform, "Sill", 0, height / 2 - 20, span, 40, new Color32(247, 215, 164, 255));
		float step = (span - 14) / panes;
		for (int i = 0; i < panes; i++)
			Panel(beam.transform, "Glass", (i - (panes - 1) / 2f) * step, -20, step - 14, height - 72, new Color32(84, 138, 155, 255));
	}

	static bool IsFlats(Rect sprite) => sprite.height > LowestFlats;

	// Normalized window bays above the entrance and below the cornice, measured from the sprite's lower left.
	static Rect WindowArea(Rect sprite)
	{
		float foot = IsFlats(sprite) ? 260 : 190;
		float cornice = sprite.height * (IsFlats(sprite) ? .025f : .13f) + (IsFlats(sprite) ? 84 : 0);
		float side = WallEdge / sprite.width;
		return Rect.MinMaxRect(side, foot / sprite.height, 1 - side, 1 - cornice / sprite.height);
	}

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
