using System;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>A small picture that hangs on a building's door while something is wrong there.</summary>
	internal sealed class DoorSign
	{
		const float Size = .075f;
		const float DoorShare = .62f;

		readonly string name;
		readonly Func<Vector2, Color> paint;
		Sprite picture;

		public DoorSign(string name, Func<Vector2, Color> paint)
		{
			this.name = name;
			this.paint = paint;
		}

		Sprite Picture => picture != null ? picture : picture = UiShapes.Create(paint);

		public void Show(Building building, bool visible)
		{
			var facade = building.Facade;
			var sign = facade.transform.Find(name);
			if (!visible)
			{
				if (sign != null)
					sign.gameObject.SetActive(false);
				return;
			}
			if (FacadeMap.For(facade.sprite.name) is not { } map)
				return;
			if (sign == null)
				sign = Create(building, facade);
			sign.gameObject.SetActive(true);
			var door = map.Door;
			sign.localPosition = facade.sprite.bounds.min + new Vector3(door.center.x, door.y + door.height * DoorShare);
		}

		Transform Create(Building building, SpriteRenderer facade)
		{
			var sign = new GameObject(name).AddComponent<SpriteRenderer>();
			sign.gameObject.layer = facade.gameObject.layer;
			sign.transform.SetParent(facade.transform, false);
			sign.transform.localScale = Vector3.one * Size;
			sign.sprite = Picture;
			sign.sharedMaterial = facade.sharedMaterial;
			sign.sortingLayerID = facade.sortingLayerID;
			sign.sortingOrder = facade.sortingOrder + 2;
			if (building.TryGetComponent<RowDepthStyle>(out var row))
				row.SetBaseColor(sign, Color.white);
			return sign.transform;
		}
	}
}
