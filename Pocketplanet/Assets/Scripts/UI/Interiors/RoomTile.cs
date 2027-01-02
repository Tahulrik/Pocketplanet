using Buildings;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class RoomTile
{
	public const float Width = 486;
	static readonly Color Timber = new Color32(80, 46, 37, 255);
	static readonly Color Shade = new Color32(46, 23, 28, 73);
	static Sprite glow;
	readonly Image light;
	readonly InteriorRoom room;
	readonly RawImage art;
	readonly RoomWealth wealth;
	readonly RoomScars scars;
	readonly RoomSite site;
	int level;

	public RectTransform Bounds { get; }
	public Transform Floor { get; }
	public HallSeats Seats { get; private set; }

	public RoomTile(RectTransform parent, InteriorRoom room, Texture atlas, System.Action<InteriorRoom> select,
		Rect area)
	{
		this.room = room;
		float x = parent.rect.xMin + area.center.x;
		float y = parent.rect.yMax - area.center.y;
		float height = Width * area.height / area.width;
		var wall = Panel(parent, room.Name, x, y, Width, height, Timber);
		Bounds = wall.rectTransform;
		Bounds.localScale = Vector3.one * (area.width / Width);
		Click(wall, () => select(room)).transition = Selectable.Transition.None;
		art = Furnish(Bounds, atlas, height);
		wealth = RoomWealth.Create(art.rectTransform, room.GetHashCode());
		scars = RoomScars.Create(art.rectTransform, room.GetHashCode());
		site = RoomSite.Create(art.rectTransform, room.IsPlanned);
		light = Panel(art.transform, "Room light", 0, 0, art.rectTransform.rect.width,
			art.rectTransform.rect.height, new Color32(255, 206, 104, 255), WarmLight());
		Floor = Occupants(art.rectTransform);
		Refresh(false);
	}

	public void AddSeats(int places) => Seats = new HallSeats(Floor, places);

	static Sprite WarmLight()
	{
		if (glow == null)
			glow = UiShapes.Create(point =>
			{
				float edge = Mathf.Max(Mathf.Abs(point.x), Mathf.Abs(point.y));
				float rim = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.93f, .99f, edge));
				return new Color(1, 1, 1, .045f + .32f * Mathf.Pow(edge, 7) + .4f * rim);
			});
		return glow;
	}

	static RawImage Furnish(Transform parent, Texture atlas, float height)
	{
		var picture = OverlayFactory.CreateRect(parent, "Furniture");
		picture.sizeDelta = new Vector2(Width - 14, height - 19);
		var image = picture.gameObject.AddComponent<RawImage>();
		image.texture = atlas;
		image.raycastTarget = false;
		Panel(picture, "Ceiling shadow", 0, picture.rect.yMax - 10, picture.rect.width, 20, Shade);
		Panel(picture, "Side shadow", picture.rect.xMin + 6, 0, 12, picture.rect.height, Shade);
		Panel(parent, "Floor joist", 0, 6 - height / 2, Width, 6, new Color32(175, 101, 57, 255));
		return image;
	}

	static Transform Occupants(RectTransform picture)
	{
		var floor = OverlayFactory.CreateRect(picture, "Occupants");
		floor.localScale = Vector3.one * Mathf.Min(1, picture.rect.height / 274);
		floor.localPosition = Vector3.down * (picture.rect.height - 274 * floor.localScale.y) / 2;
		return floor;
	}

	public void ShowWealth(float value) => wealth.Show(value);

	public void ShowDamage(DamageStage stage) => scars.Show(stage);

	public void Refresh(bool selected)
	{
		light.enabled = selected;
		ShowWork();
	}

	public void ShowWork()
	{
		site.Show(room.IsUnderConstruction, room.Progress * room.WorkNeeded, room.Progress);
		if (level == room.Level)
			return;
		level = room.Level;
		art.uvRect = RoomAtlas.Frame(room);
	}
}
