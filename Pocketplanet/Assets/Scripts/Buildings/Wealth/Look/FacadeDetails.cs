using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Buildings
{
	// Rubbish, weeds and washing on the front of a poor building; flowers, lanterns and a carpet on a rich one.
	internal sealed class FacadeDetails
	{
		const float Block = .01f;
		const int BagWidth = 7;
		static readonly Color32 Bag = new(44, 46, 58, 255);
		static readonly Color32 BagShine = new(86, 90, 108, 255);
		static readonly Color32 Crate = new(150, 108, 66, 255);
		static readonly Color32 CrateEdge = new(98, 66, 42, 255);
		static readonly Color32 Weed = new(98, 122, 52, 255);
		static readonly Color32 WeedDark = new(66, 88, 42, 255);
		static readonly Color32 Line = new(210, 204, 190, 255);
		static readonly Color32 Leaf = new(70, 148, 74, 255);
		static readonly Color32 LeafDark = new(44, 104, 62, 255);
		static readonly Color32 Box = new(142, 84, 52, 255);
		static readonly Color32 Gold = new(242, 188, 66, 255);
		static readonly Color32 GoldLight = new(255, 232, 146, 255);
		static readonly Color32 GoldShade = new(170, 110, 40, 255);
		static readonly Color32 Carpet = new(184, 38, 58, 255);
		static readonly Color32 CarpetShade = new(130, 24, 48, 255);
		static readonly Color32[] Washing = { new(214, 220, 226, 255), new(190, 92, 78, 255), new(94, 128, 168, 255), new(206, 176, 104, 255) };
		static readonly Color32[] Flowers = { new(255, 110, 130, 255), new(255, 214, 92, 255), new(250, 246, 240, 255), new(190, 120, 226, 255) };

		readonly List<WealthDetail> details = new();
		readonly System.Random random;
		readonly int width;
		readonly RectInt door;

		public IReadOnlyList<WealthDetail> All => details;
		public IReadOnlyList<Rect> Openings { get; }
		public IReadOnlyList<Rect> Walls { get; }

		public FacadeDetails(Vector2 size, Rect door, IReadOnlyList<Rect> windows, int seed)
		{
			random = new System.Random(seed);
			width = Mathf.FloorToInt(size.x / Block);
			this.door = InBlocks(door);
			Openings = windows.Append(door).ToArray();
			Walls = WallCuts.Around(size, Openings).ToArray();
			AddRubbish();
			AddWeeds();
			foreach (var window in windows)
				AddAtWindow(InBlocks(window));
			AddEntrance();
		}

		static RectInt InBlocks(Rect area)
		{
			var min = Vector2Int.RoundToInt(area.min / Block);
			return new RectInt(min, Vector2Int.RoundToInt(area.max / Block) - min);
		}

		void AddAtWindow(RectInt window)
		{
			if (window.yMin > door.yMax && random.NextDouble() < .4)
				AddWashing(window);
			AddFlowerBox(window);
		}

		void AddRubbish()
		{
			for (int i = 0; i < 2 + width / 30; i++)
			{
				int x = BesideDoor(BagWidth + 1);
				if (i % 2 == 0)
					AddBag(x, i < 2 ? WealthLevel.Poor : WealthLevel.Abysmal);
				else
					AddCrate(x);
			}
		}

		int BesideDoor(int across)
		{
			int left = door.xMin - across;
			int right = width - across - door.xMax;
			if (left <= 1 || right > 1 && random.Next(2) == 0)
				return door.xMax + random.Next(Mathf.Max(1, right));
			return random.Next(1, left);
		}

		void AddBag(int x, WealthLevel level)
		{
			float turn = Turn();
			Add(x, 0, BagWidth, 4, Bag, level, turn);
			Add(x + 1, 4, BagWidth - 2, 1, Bag, level, turn);
			Add(x + 3, 5, 1, 2, Bag, level, turn);
			Add(x + 1, 2, 1, 2, BagShine, level, turn);
			Add(x + 2, 4, 2, 1, BagShine, level, turn);
		}

		void AddCrate(int x)
		{
			float turn = Turn();
			Add(x, 0, 7, 6, CrateEdge, WealthLevel.Abysmal, turn);
			Add(x + 1, 1, 5, 1, Crate, WealthLevel.Abysmal, turn);
			Add(x + 1, 3, 5, 2, Crate, WealthLevel.Abysmal, turn);
		}

		void AddWeeds()
		{
			for (int x = random.Next(3); x < width; x += random.Next(2, 7))
				if (x < door.xMin || x >= door.xMax)
					Add(x, 0, 1, random.Next(2, 6), random.Next(2) == 0 ? Weed : WeedDark,
						random.Next(2) == 0 ? WealthLevel.Poor : WealthLevel.Abysmal, Turn());
		}

		void AddWashing(RectInt window)
		{
			float turn = Turn();
			Add(window.xMin - 2, window.yMin - 1, window.width + 4, 1, Line, WealthLevel.Poor, turn);
			for (int x = window.xMin - 1; x < window.xMax; x += 4)
				Add(x, window.yMin - 1 - random.Next(3, 5), 3, 4, Washing[random.Next(Washing.Length)], WealthLevel.Poor, turn);
		}

		void AddFlowerBox(RectInt window)
		{
			const WealthLevel level = WealthLevel.Comfortable;
			float turn = Turn();
			Add(window.xMin, window.yMin - 4, window.width, 2, Box, level, turn);
			Add(window.xMin, window.yMin - 2, window.width, 1, LeafDark, level, turn);
			for (int x = window.xMin; x < window.xMax; x += 2)
				Add(x, window.yMin - 1, 1, 1, random.Next(3) == 0 ? Leaf : Flowers[random.Next(Flowers.Length)], level, turn);
			Add(window.xMin, window.yMin - 3, window.width, 1, Gold, WealthLevel.Wealthy, turn);
			Add(window.xMin, window.yMin - 4, window.width, 1, GoldShade, WealthLevel.Wealthy, turn);
		}

		void AddEntrance()
		{
			if (door.width <= 0)
				return;
			AddBush(door.xMin - 8);
			AddBush(door.xMax + 2);
			AddLantern(door.xMin - 3);
			AddLantern(door.xMax + 1);
			Add(door.xMin - 1, 0, door.width + 2, door.yMin, CarpetShade, WealthLevel.Wealthy, .3f);
			Add(door.xMin + 1, 0, door.width - 2, door.yMin, Carpet, WealthLevel.Wealthy, .3f);
		}

		void AddBush(int x)
		{
			const WealthLevel level = WealthLevel.Comfortable;
			Add(x + 1, 0, 4, 3, Box, level, .5f);
			Add(x + 1, 2, 4, 1, GoldLight, WealthLevel.Wealthy, .4f);
			Add(x, 3, 6, 5, LeafDark, level, .5f);
			Add(x + 1, 4, 4, 5, Leaf, level, .5f);
			Add(x + 1, 9, 4, 4, LeafDark, WealthLevel.Wealthy, .4f);
			Add(x + 2, 10, 2, 4, Leaf, WealthLevel.Wealthy, .4f);
		}

		void AddLantern(int x)
		{
			const WealthLevel level = WealthLevel.Wealthy;
			int y = door.yMax - 4;
			Add(x, y, 2, 4, GoldShade, level, .6f);
			Add(x, y + 1, 2, 2, GoldLight, level, .6f);
		}

		float Turn() => (float)random.NextDouble();

		void Add(int x, int y, int across, int up, Color32 color, WealthLevel level, float turn)
		{
			var area = new RectInt(x, y, across, up);
			area.ClampToBounds(new RectInt(0, 0, width, int.MaxValue));
			if (area.width > 0 && area.height > 0)
				details.Add(new WealthDetail(area, color, level, turn));
		}
	}
}
