using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Paints a strip of ground in the same blocks as the building art, darker where the water reaches it.
	internal static class BeachArt
	{
		const float PixelsPerUnit = 100f;
		const int Block = 4;
		const int Rim = 1;
		const float WetWidth = 0.14f;
		const float BelowGround = 0.05f;
		static readonly Color32 Clear = new(0, 0, 0, 0);

		public static Sprite Paint(BeachShape beach, GroundColors colors)
		{
			float bottom = beach.Ground(beach.HalfWidth) - BelowGround;
			int columns = Mathf.RoundToInt(2f * beach.HalfWidth * PixelsPerUnit);
			int rows = Mathf.CeilToInt((beach.Surface(0f) - bottom) * PixelsPerUnit) + 1;
			var pixels = new Color32[columns * rows];
			for (int x = 0; x < columns; x++)
			{
				float across = (x + 0.5f) / PixelsPerUnit - beach.HalfWidth;
				int top = Mathf.CeilToInt((beach.Surface(across) - bottom) * PixelsPerUnit);
				bool wet = beach.SwimLength > 0f && (beach.Waterline - across) * beach.SeaSide < WetWidth;
				for (int y = 0; y < rows; y++)
					pixels[y * columns + x] = y >= top ? Clear : wet ? colors.WaterEdge : y >= top - Rim ? colors.Rim : colors.Grain(Speckle(x, y));
			}
			var texture = new Texture2D(columns, rows, TextureFormat.RGBA32, false)
			{
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};
			texture.SetPixels32(pixels);
			texture.Apply(false, true);
			return Sprite.Create(texture, new Rect(0f, 0f, columns, rows), new Vector2(0.5f, -bottom * PixelsPerUnit / rows),
				PixelsPerUnit, 0, SpriteMeshType.FullRect);
		}

		static int Speckle(int x, int y) => (x / Block * 73856093 ^ y / Block * 19349663) >> 3 & 0xff;
	}
}
