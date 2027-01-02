using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Draws what hangs at the windows of a facade, in the same blocks as the facade itself.</summary>
	internal sealed class WindowDressing
	{
		const float Block = .01f;
		static readonly Color32 Shutter = new(96, 88, 112, 255);
		static readonly Color32 Slat = new(70, 62, 86, 255);
		static readonly Color32 ShutterEdge = new(46, 40, 60, 255);
		static readonly Color32 Board = new(150, 112, 74, 255);
		static readonly Color32 BoardShade = new(104, 74, 50, 255);
		static readonly Color32 Box = new(142, 84, 52, 255);
		static readonly Color32 BoxShade = new(104, 58, 40, 255);
		static readonly Color32 Leaf = new(70, 148, 74, 255);
		static readonly Color32 LeafDark = new(44, 104, 62, 255);
		static readonly Color32[] Flowers = { new(255, 110, 130, 255), new(255, 214, 92, 255), new(250, 246, 240, 255), new(190, 120, 226, 255) };

		readonly EffectMesh mesh;
		readonly Vector2 origin;
		readonly Color tint;
		readonly int seed;

		public WindowDressing(EffectMesh mesh, Vector2 origin, Color tint, int seed)
		{
			this.mesh = mesh;
			this.origin = origin;
			this.tint = tint;
			this.seed = seed;
		}

		public void Shutters(Rect window, bool isBoarded)
		{
			var area = InBlocks(window);
			Fill(area.xMin, area.yMin, area.width, area.height, ShutterEdge);
			int leaf = (area.width - 3) / 2;
			Leaves(area.xMin + 1, area, leaf);
			Leaves(area.xMax - 1 - leaf, area, leaf);
			if (!isBoarded)
				return;
			Plank(area.xMin - 1, area.yMin + 2, area.width + 1);
			Plank(area.xMin, area.yMax - 4, area.width + 1);
		}

		void Leaves(int x, RectInt area, int width)
		{
			Fill(x, area.yMin + 1, width, area.height - 2, Shutter);
			for (int y = area.yMin + 2; y < area.yMax - 1; y += 2)
				Fill(x, y, width, 1, Slat);
		}

		void Plank(int x, int y, int width)
		{
			Fill(x, y, width, 2, Board);
			Fill(x, y, width, 1, BoardShade);
		}

		public void FlowerBox(Rect window)
		{
			var area = InBlocks(window);
			var random = new System.Random(seed ^ area.GetHashCode());
			Fill(area.xMin, area.yMin - 4, area.width, 2, Box);
			Fill(area.xMin, area.yMin - 4, area.width, 1, BoxShade);
			Fill(area.xMin, area.yMin - 2, area.width, 1, LeafDark);
			for (int x = area.xMin; x < area.xMax; x += 2)
				Fill(x, area.yMin - 1, 1, 1, random.Next(3) == 0 ? Leaf : Flowers[random.Next(Flowers.Length)]);
		}

		public void Entrance(Vector2 size, float mood, WealthLevel? trim)
		{
			int width = Mathf.RoundToInt(size.x / Block);
			int height = Mathf.RoundToInt(size.y / Block);
			if (trim.HasValue && trim != WealthLevel.Modest)
			{
				Color32 edging = trim switch
				{
					WealthLevel.Wealthy => new Color32(246, 190, 62, 255),
					WealthLevel.Comfortable => new Color32(242, 222, 186, 255),
					WealthLevel.Poor => BoardShade,
					_ => Slat
				};
				Fill(1, 0, 1, height - 4, edging);
				Fill(width - 2, 0, 1, height - 4, edging);
				Fill(1, height - 4, width - 2, 2, edging);
			}
			int span = Mathf.Min(10, width / 3);
			for (int side = 0; side < 2; side++)
			{
				if (Mathf.Abs(mood) <= side * .45f)
					break;
				int x = side == 0 ? 1 : width - span - 1;
				if (mood > 0)
					FlowerBox(new Rect(x * Block, .07f, span * Block, Block));
				else
				{
					Fill(x, 2, span, 2, Slat);
					Fill(x + 1, 4, span - 3, 1, BoardShade);
					Fill(x + 1, 5, 1, 3, LeafDark);
					Fill(x + 2, 7, 1, 2, Board);
				}
			}
		}

		static RectInt InBlocks(Rect area)
		{
			var min = Vector2Int.RoundToInt(area.min / Block);
			return new RectInt(min, Vector2Int.RoundToInt(area.max / Block) - min);
		}

		void Fill(int x, int y, int across, int up, Color32 color) =>
			mesh.Block(origin + new Vector2(x + across * .5f, y + up * .5f) * Block, across * Block, up * Block, (Color)color * tint);
	}
}
