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
			string category = building is TimeMachine ? "TimeMachine" : BuildingIcons.Category(building);
			if (category == null)
				return null;
			var mounted = wall.transform.Find(Mount);
			var sign = mounted ? mounted.GetComponent<SpriteRenderer>() : Create(building, wall);
			var placement = SignMount.For(building, wall.sprite);
			sign.sprite = Resources.Load<Sprite>($"Signs/{placement.Style}/{category}");
			sign.transform.localPosition = placement.Position;
			sign.transform.localScale = new Vector3(placement.Size.x / sign.sprite.bounds.size.x,
				placement.Size.y / sign.sprite.bounds.size.y, 1);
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
