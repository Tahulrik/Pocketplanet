using System.Collections.Generic;
using UnityEngine;

namespace Citizens
{
	// Uniform pictures show a whole person with painted hair or headgear above the face and clothes below it.
	// Cutting them at mid-height separates the two.
	internal static class UniformSprites
	{
		static readonly Dictionary<Sprite, Sprite> outfits = new();
		static readonly Dictionary<Sprite, Sprite> headgear = new();

		public static Sprite Outfit(Sprite picture) => Half(outfits, picture, 0, 1);

		public static Sprite Headgear(Sprite picture) => Half(headgear, picture, .5f, 0);

		static Sprite Half(Dictionary<Sprite, Sprite> cache, Sprite picture, float bottom, float pivot)
		{
			if (cache.TryGetValue(picture, out var half) && half != null)
				return half;
			var area = picture.rect;
			area.y += area.height * bottom;
			area.height /= 2;
			half = Sprite.Create(picture.texture, area, new Vector2(.5f, pivot), picture.pixelsPerUnit, 0, SpriteMeshType.FullRect);
			half.name = picture.name;
			return cache[picture] = half;
		}
	}
}
