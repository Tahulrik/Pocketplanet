using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Stands a giant model of the goods on the roof of a shop.
	internal static class BuildingSign
	{
		const string Sign = "Shop sign";

		public static Sprite Art(string name) => Resources.Load<Sprite>("ShopSigns/" + name);

		public static void Show(Building building, string name)
		{
			var facade = building.Facade;
			var art = Art(name);
			var mounted = facade.transform.Find(Sign);
			if (art != null)
				Mount(building, facade, mounted, art);
			else if (mounted != null)
				mounted.gameObject.SetActive(false);
		}

		// Height of the roof above the ground, in the units of the artwork.
		internal static float RoofOf(string facade) => facade == "Restaurant" ? .29f : facade.EndsWith("_Wide") && ShopType.Named(facade[..^5]) is { Level: > 1 } ? .74f : .44f;

		static void Mount(Building owner, SpriteRenderer facade, Transform mounted, Sprite art)
		{
			var sign = mounted != null ? mounted.GetComponent<SpriteRenderer>() : Create(facade);
			sign.gameObject.SetActive(true);
			sign.sprite = art;
			var ground = facade.sprite.bounds;
			const float billboardSpace = .21f;
			const float roofDetail = .17f;
			float space = ground.size.x - billboardSpace - roofDetail;
			float scale = Mathf.Min(1, Mathf.Min(.36f / art.bounds.size.y, space / (art.bounds.size.x * 1.1f)));
			sign.GetComponent<SignWobble>().Fit(scale);
			float centre = Mathf.Max(ground.center.x, ground.min.x + billboardSpace + art.bounds.size.x * scale * .55f);
			sign.transform.localPosition = new Vector3(centre, ground.min.y + RoofOf(facade.sprite.name));
			if (owner.TryGetComponent<RowDepthStyle>(out var row))
				row.SetBaseColor(sign, Color.white);
		}

		static SpriteRenderer Create(SpriteRenderer facade)
		{
			var sign = new GameObject(Sign).AddComponent<SpriteRenderer>();
			sign.gameObject.layer = facade.gameObject.layer;
			sign.transform.SetParent(facade.transform, false);
			sign.sharedMaterial = facade.sharedMaterial;
			sign.sortingOrder = facade.sortingOrder + 1;
			sign.gameObject.AddComponent<SignWobble>();
			return sign;
		}
	}
}
