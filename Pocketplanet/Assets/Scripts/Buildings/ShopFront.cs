using UnityEngine;

namespace Buildings
{
	internal sealed class ShopFront
	{
		readonly Building_Normal_Service_Store shop;
		readonly SpriteRenderer facade;
		readonly Sprite original;
		readonly Vector3 scale;
		readonly BoxCollider2D box;
		readonly Vector2 size;
		readonly Vector2 offset;

		public ShopFront(Building_Normal_Service_Store shop)
		{
			this.shop = shop;
			facade = shop.Facade;
			original = facade.sprite;
			scale = facade.transform.localScale;
			box = shop.GetComponentInChildren<BoxCollider2D>();
			size = box.size;
			offset = box.offset;
		}

		public static Sprite Artwork(ShopUpgrade trade) =>
			Resources.Load<GameObject>(trade.StorePrefab).GetComponent<Building_Normal_Service_Store>().Facade.sprite;

		public void ChangeTo(ShopUpgrade branch)
		{
			var sprite = branch.IsTrade ? Artwork(branch) : original;
			float fit = original.bounds.size.x / sprite.bounds.size.x;
			shop.ResetFacadeEffects();
			facade.sprite = sprite;
			facade.transform.localScale = scale * fit;
			box.size = branch.IsTrade ? (Vector2)sprite.bounds.size * fit : size;
			box.offset = branch.IsTrade ? (Vector2)sprite.bounds.center * fit : offset;
			shop.Workplace?.RefitShop(sprite.name);
		}
	}
}
