using System.Collections.Generic;
using UnityEngine;

namespace Buildings
{
	/// <summary>Paints bridges, bent around the planet. The pivot is the middle of the road's top edge.</summary>
	internal static class BridgeArt
	{
		const float PixelsPerUnit = 100f;
		static readonly Color32 Clear = new(0, 0, 0, 0);
		static readonly Color32 Soot = new(28, 26, 38, 255);
		static readonly Dictionary<(float, bool, DamageStage), Sprite> painted = new();

		public static Sprite Of(BridgeCurve curve, bool walkway, DamageStage damage = DamageStage.Intact)
		{
			var look = (Mathf.Round(curve.Span * 20f), walkway, damage);
			if (!painted.TryGetValue(look, out var sprite) || sprite == null)
				painted[look] = sprite = Paint(curve, BridgeDesign.Of(BridgeKinds.For(curve.Span), curve.Span, walkway), damage);
			return sprite;
		}

		static Sprite Paint(BridgeCurve curve, BridgeDesign design, DamageStage damage)
		{
			var area = Area(curve, design);
			int columns = Mathf.CeilToInt(area.width * PixelsPerUnit);
			int rows = Mathf.CeilToInt(area.height * PixelsPerUnit);
			var pixels = new Color32[columns * rows];
			for (int y = 0; y < rows; y++)
				for (int x = 0; x < columns; x++)
				{
					var place = curve.Straighten(area.min + new Vector2(x + .5f, y + .5f) / PixelsPerUnit);
					if (place.y < design.Top && place.y > design.Bottom)
						pixels[y * columns + x] = Wear(design.At(place.x, place.y), place, damage);
				}
			var texture = new Texture2D(columns, rows, TextureFormat.RGBA32, false)
			{
				name = "Bridge", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
			};
			texture.SetPixels32(pixels);
			texture.Apply(false, true);
			var sprite = Sprite.Create(texture, new Rect(0, 0, columns, rows), -area.min * PixelsPerUnit / new Vector2(columns, rows),
				PixelsPerUnit, 0, SpriteMeshType.FullRect);
			sprite.name = "Bridge";
			return sprite;
		}

		static Rect Area(BridgeCurve curve, BridgeDesign design)
		{
			float end = curve.Half + BridgeDesign.Overlap;
			float side = curve.Bend(end, design.Top).x;
			return Rect.MinMaxRect(-side, curve.Bend(end, design.Bottom).y, side, design.Top);
		}

		static Color32 Wear(Color32 color, Vector2 place, DamageStage damage)
		{
			if (damage == DamageStage.Intact || color.a == 0)
				return color;
			float luck = Mathf.PerlinNoise(place.x * 5f + 40f, place.y * 9f + 40f);
			float limit = damage == DamageStage.Heavy ? .36f : .24f;
			if (luck > limit)
				return color;
			return luck < limit - .08f && place.y > 0f ? Clear : Color32.Lerp(color, Soot, .7f);
		}
	}
}
