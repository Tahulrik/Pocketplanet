using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	internal sealed class MountainTrail
	{
		const float PixelsPerUnit = 80;
		readonly Vector2[] turns;
		readonly float[] distances;

		public Vector2 Summit => turns[^1];

		public MountainTrail(MountainFeature mountain)
		{
			float w = mountain.Range.Length;
			float h = mountain.Height;
			// Leave room for both towers of the grand hotel, even on a short, narrow peak.
			float clearance = Mathf.InverseLerp(2.1f, 1.4f, h);
			turns = new Vector2[]
			{
				new(.29f * w, .025f), new(.20f * w, .23f * h), new(.25f * w, .38f * h),
				new(Mathf.Max(.16f * w, .50f), .56f * h),
				new(Mathf.Max(.18f * w, .54f), .69f * h),
				new(.065f * w, .83f * h + .04f * clearance),
				new(.10f * w, .92f * h), new(.03f, h)
			};
			distances = new float[turns.Length];
			for (int i = 1; i < turns.Length; i++)
				distances[i] = distances[i - 1] + Vector2.Distance(turns[i - 1], turns[i]);
		}

		// The same line supplies both the treads and the visitor's footing.
		Vector2 Point(float share)
		{
			float distance = share * distances[^1];
			int i = 1;
			while (i < turns.Length - 1 && distance > distances[i])
				i++;
			return Vector2.Lerp(turns[i - 1], turns[i], Mathf.InverseLerp(distances[i - 1], distances[i], distance));
		}

		public (Vector2 Position, bool Left, bool Stopped) Walk(float share, Vector2 seat)
		{
			if (share < .08f)
				return (Vector2.Lerp(seat, turns[0], share / .08f), turns[0].x < seat.x, false);
			if (share > .86f)
				return (Vector2.Lerp(turns[0], Vector2.zero, (share - .86f) / .14f), true, false);
			if (share >= .41f && share <= .53f)
				return (Summit, false, true);
			bool climbing = share < .41f;
			float t = climbing ? (share - .08f) / .33f : (.86f - share) / .33f;
			var here = Point(t);
			return (here, Point(t + (climbing ? .005f : -.005f)).x < here.x, false);
		}

		static void Lantern(Color32[] pixels, int width, int height, Vector2Int foot)
		{
			var ink = new Color32(42, 49, 74, 255);
			for (int y = 0; y <= 13; y++)
			{
				int row = foot.y + y;
				if (row >= height)
					break;
				int half = y is >= 7 and <= 12 ? 2 : 1;
				for (int x = -half; x <= half; x++)
				{
					int column = foot.x - 4 + x;
					if (column < 0 || column >= width)
						continue;
					pixels[row * width + column] = y is >= 8 and <= 11 && Mathf.Abs(x) <= 1
						? new Color32(255, 206, 84, 255) : ink;
				}
			}
		}

		public Sprite Draw()
		{
			int width = Mathf.CeilToInt(turns[0].x * PixelsPerUnit) + 5;
			int height = Mathf.CeilToInt(Summit.y * PixelsPerUnit) + 1;
			var pixels = new Color32[width * height];
			int steps = Mathf.CeilToInt(distances[^1] * PixelsPerUnit / 2);
			for (int i = 0; i <= steps; i++)
			{
				var foot = Vector2Int.RoundToInt(Point((float)i / steps) * PixelsPerUnit);
				for (int x = Mathf.Max(0, foot.x - 4); x <= foot.x + 4; x++)
				{
					int at = Mathf.Max(2, foot.y) * width + x;
					pixels[at - 2 * width] = new Color32(47, 49, 65, 255);
					pixels[at - width] = new Color32(153, 94, 62, 255);
					pixels[at] = new Color32(245, 196, 118, 255);
				}
			}
			for (int i = 1; i <= 5; i += 2)
				Lantern(pixels, width, height, Vector2Int.RoundToInt(turns[i] * PixelsPerUnit));
			var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
			{
				filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
			};
			texture.SetPixels32(pixels);
			texture.Apply(false, true);
			return Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.zero, PixelsPerUnit, 0, SpriteMeshType.FullRect);
		}
	}
}
