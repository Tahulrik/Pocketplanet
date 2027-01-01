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

		static RectInt InBlocks(Rect area)
		{
			var min = Vector2Int.RoundToInt(area.min / Block);
			return new RectInt(min, Vector2Int.RoundToInt(area.max / Block) - min);
		}

		void Fill(int x, int y, int across, int up, Color32 color) =>
			mesh.Block(origin + new Vector2(x + across * .5f, y + up * .5f) * Block, across * Block, up * Block, (Color)color * tint);
	}
}
