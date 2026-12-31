using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Hangs a sign on the door of a building that has nobody to work there.</summary>
	internal static class VacancySign
	{
		const string Sign = "Vacancy sign";
		const float Size = .075f;
		const float DoorShare = .62f;
		static readonly Color Board = new(.98f, .95f, .86f);
		static readonly Color Ink = new(.2f, .2f, .25f);
		static readonly Color Warning = new(.86f, .22f, .2f);
		static Sprite picture;

		static Sprite Picture => picture != null ? picture : picture = UiShapes.Create(Paint);

		public static void Show(Building building, bool visible)
		{
			var facade = building.Facade;
			var sign = facade.transform.Find(Sign);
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

		static Transform Create(Building building, SpriteRenderer facade)
		{
			var sign = new GameObject(Sign).AddComponent<SpriteRenderer>();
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

		// A white board with a crossed out person.
		static Color Paint(Vector2 point)
		{
			float edge = Mathf.Max(Mathf.Abs(point.x), Mathf.Abs(point.y));
			if (edge > .97f)
				return Color.clear;
			if (edge > .8f || Mathf.Abs(point.x - point.y) < .16f)
				return Warning;
			bool head = (point - new Vector2(0f, .32f)).magnitude < .24f;
			bool shoulders = point.y > -.6f && new Vector2(point.x / .46f, (point.y + .6f) / .6f).magnitude < 1f;
			return head || shoulders ? Ink : Board;
		}
	}
}
