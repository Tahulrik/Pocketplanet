using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	internal static class BuildingPlaque
	{
		const string Mount = "Building type";

		internal static SpriteRenderer Fit(Building building)
		{
			var wall = building.Facade;
			if (building is Building_Normal_Residence || !wall || !wall.sprite)
				return null;
			string category = BuildingIcons.Category(building);
			if (category == null)
				return null;
			var mounted = wall.transform.Find(Mount);
			var sign = mounted ? mounted.GetComponent<SpriteRenderer>() : Create(building, wall);
			var placement = SignMount.For(building, wall.sprite);
			sign.sprite = placement.Style == "Billboard"
				? Resources.Load<Sprite>($"Signs/Billboard/{category}")
				: BuildingIcons.Load(category);
			Vector2 size = sign.sprite.bounds.size;
			float scale = Mathf.Min(placement.Size.x / size.x, placement.Size.y / size.y);
			sign.transform.localScale = new Vector3(scale, scale, 1);
			sign.transform.localPosition = placement.Position + Vector2.up * ((placement.Size.y - size.y * scale) * .5f);
			return sign;
		}

		static SpriteRenderer Create(Building building, SpriteRenderer wall)
		{
			var sign = new GameObject(Mount).AddComponent<SpriteRenderer>();
			sign.transform.SetParent(wall.transform, false);
			sign.gameObject.layer = wall.gameObject.layer;
			if (building is Bridge)
				sign.forceRenderingOff = !RoadLayer.Visible;
			else
				sign.sharedMaterial = wall.sharedMaterial;
			sign.sortingLayerID = wall.sortingLayerID;
			sign.sortingOrder = wall.sortingOrder + 2;
			if (building.TryGetComponent<RowDepthStyle>(out var row))
				row.SetBaseColor(sign, Color.white);
			return sign;
		}
	}
}
