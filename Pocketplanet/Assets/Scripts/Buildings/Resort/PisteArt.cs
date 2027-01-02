using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Paints the snow of a ski run in the same blocks as the building art, only finer along its edge.
	internal static class PisteArt
	{
		const float PixelsPerUnit = 50f;
		const int Block = 6;
		const int Rim = 2;
		const float TrackWidth = 0.022f;
		static readonly Color32 Clear = new(0, 0, 0, 0);
		static readonly Color32 Bright = new(255, 255, 255, 255);
		static readonly Color32 Bank = new(168, 190, 208, 255);
		static readonly Color32 Track = new(190, 210, 226, 255);
		static readonly Color32[] Snow = { new(240, 246, 250, 255), new(229, 238, 245, 255) };

		public static Sprite Paint(SkiRun run)
		{
			var area = Area(run);
			int columns = Mathf.CeilToInt(area.width * PixelsPerUnit);
			int rows = Mathf.CeilToInt(area.height * PixelsPerUnit);
			var covered = Cover(run.Piste, area.min, columns, rows);
			var pixels = new Color32[columns * rows];
			for (int y = 0; y < rows; y++)
				for (int x = 0; x < columns; x++)
					pixels[y * columns + x] = Shade(covered, x, y);
			DrawTrack(pixels, columns, rows, run, area.min);
			return Create(pixels, columns, rows, -area.min * PixelsPerUnit / new Vector2(columns, rows));
		}

		static Rect Area(SkiRun run)
		{
			var min = Vector2.positiveInfinity;
			var max = Vector2.negativeInfinity;
			for (float time = 0f; time < run.Duration; time += 0.05f)
			{
				var (position, _, move) = run.At(time);
				if (move != SkiMove.Skiing)
					continue;
				min = Vector2.Min(min, position);
				max = Vector2.Max(max, position);
			}
			var margin = Vector2.one * run.Piste.Margin;
			return Rect.MinMaxRect(min.x - margin.x, min.y - margin.y, max.x + margin.x, max.y + margin.y);
		}

		static bool[,] Cover(SkiPiste piste, Vector2 corner, int columns, int rows)
		{
			var covered = new bool[columns, rows];
			for (int y = 0; y < rows; y++)
				for (int x = 0; x < columns; x++)
					covered[x, y] = piste.Covers(corner + new Vector2(x + 0.5f, y + 0.5f) / PixelsPerUnit);
			return covered;
		}

		static Color32 Shade(bool[,] covered, int x, int y)
		{
			if (!covered[x, y])
				return Clear;
			if (y < Rim || !covered[x, y - Rim])
				return Bank;
			if (y + Rim >= covered.GetLength(1) || !covered[x, y + Rim])
				return Bright;
			return Snow[Noise(x / Block, y / Block) % Snow.Length];
		}

		static int Noise(int x, int y) => ((x * 73856093) ^ (y * 19349663)) >> 3 & 0xff;

		static void DrawTrack(Color32[] pixels, int columns, int rows, SkiRun run, Vector2 corner)
		{
			for (float time = 0f; time < run.Duration; time += 0.01f)
			{
				var (position, _, move) = run.At(time);
				if (move != SkiMove.Skiing)
					continue;
				for (float offset = -TrackWidth; offset <= TrackWidth; offset += 2f * TrackWidth)
				{
					int x = Mathf.FloorToInt((position.x - corner.x) * PixelsPerUnit);
					int y = Mathf.FloorToInt((position.y + offset - corner.y) * PixelsPerUnit);
					if (x >= 0 && x < columns && y >= 0 && y < rows && pixels[y * columns + x].a > 0)
						pixels[y * columns + x] = Track;
				}
			}
		}

		static Sprite Create(Color32[] pixels, int columns, int rows, Vector2 pivot)
		{
			var texture = new Texture2D(columns, rows, TextureFormat.RGBA32, false)
			{
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};
			texture.SetPixels32(pixels);
			texture.Apply(false, true);
			return Sprite.Create(texture, new Rect(0f, 0f, columns, rows), pivot, PixelsPerUnit, 0, SpriteMeshType.FullRect);
		}
	}
}
