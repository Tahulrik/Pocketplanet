using System.Collections.Generic;
using Buildings;
using UnityEngine;

internal sealed class HouseCutaway
{
	// The camera stays near the street at a tower. Its rooms are on the lowest floors.
	const float TallestView = 1;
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
		var sprite = facade.sprite;
		Tiles = new RoomTile[house.InteriorRooms.Count];
		var plan = RoomPlans.For(house, sprite.name);
		var front = plan == null ? WorkplaceLayout.Opening(house, sprite.rect) : Share(RoomPlans.Around(plan), sprite.rect);
		var bounds = facade.localBounds;
		Frame = InView(bounds, front);
		centre = bounds.min + Vector3.Scale(bounds.size, front.center);
		width = bounds.size.x * front.width;
		opening = OverlayFactory.CreateRect(parent, "Rooms");
		opening.sizeDelta = new Vector2(RoomTile.Width, RoomTile.Width * bounds.size.y * front.height / width);
		if (plan == null || house is Terminal or SubwayStation)
			WorkplaceLayout.Furnish(opening, house, Tiles, select);
		else
			Furnish(plan, select);
		RefreshState();
	}

	void Furnish(IReadOnlyList<Rect> plan, System.Action<InteriorRoom> select)
	{
		var around = RoomPlans.Around(plan);
		float scale = opening.rect.width / around.width;
		foreach (var room in house.InteriorRooms)
		{
			var place = plan[room.Index];
			var area = new Rect((place.xMin - around.xMin) * scale, (around.yMax - place.yMax) * scale, place.width * scale, place.height * scale);
			Tiles[room.Index] = new RoomTile(opening, room, RoomAtlas.Of(room), select, area);
		}
	}

	static Bounds InView(Bounds facade, Rect front)
	{
		var view = new Bounds();
		view.SetMinMax(facade.min, new Vector3(facade.max.x, Mathf.Min(facade.max.y, facade.min.y + TallestView), facade.max.z));
		view.Encapsulate(facade.min + Vector3.up * (front.yMin * facade.size.y));
		return view;
	}

	static Rect Share(Rect area, Rect sprite) =>
		new(area.x / sprite.width, area.y / sprite.height, area.width / sprite.width, area.height / sprite.height);

	public void RefreshState()
	{
		for (int i = 0; i < Tiles.Length; i++)
		{
			Tiles[i].ShowWealth(house.Wealth.Look);
			Tiles[i].ShowDamage(house.StageOfRoom(i));
			Tiles[i].ShowWork();
		}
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
