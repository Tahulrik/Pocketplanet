using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	internal static class SlopePart
	{
		public static SpriteRenderer Add(Transform slope, RowDepthStyle style, string name, Sprite sprite, int order, Vector2 position)
		{
			var part = new GameObject(name).AddComponent<SpriteRenderer>();
			part.gameObject.layer = slope.gameObject.layer;
			part.transform.SetParent(slope, false);
			part.transform.localPosition = position;
			part.sprite = sprite;
			part.sortingOrder = order;
			style.SetBaseColor(part, Color.white);
			return part;
		}
	}
}
