using UnityEngine;

namespace Buildings
{
	/// <summary>Gives a shop the front of its type, as wide as the one it was built with.</summary>
	internal sealed class ShopFront
	{
		readonly Building_Normal_Service_Store shop;
		readonly SpriteRenderer facade;
		readonly BoxCollider2D box;
		readonly Vector3 scale;
		readonly float width;

		public ShopFront(Building_Normal_Service_Store shop)
		{
			this.shop = shop;
			facade = shop.Facade;
			scale = facade.transform.localScale;
			width = facade.sprite.bounds.size.x;
			box = shop.GetComponentInChildren<BoxCollider2D>();
		}

		public static Sprite Artwork(ShopType type, PlotSize plot) => Resources.Load<Sprite>($"ShopFronts/{type.Name}_{plot}");

		public void Show(ShopType type, PlotSize plot)
		{
			var sprite = Artwork(type, plot);
			float fit = Mathf.Min(1, width / sprite.bounds.size.x);
			shop.ResetFacadeEffects();
			facade.sprite = sprite;
			BuildingPlaque.Fit(shop);
			facade.transform.localScale = scale * fit;
			box.size = (Vector2)sprite.bounds.size * fit;
			box.offset = (Vector2)sprite.bounds.center * fit;
			shop.Workplace?.RefitShop(type);
		}
	}
}
