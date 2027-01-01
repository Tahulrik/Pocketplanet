using System.Collections.Generic;
using Buildings;
using UnityEngine;

/// <summary>Pixel icons for what a building depends on. Each need has its own shape, and a mark shows a shortage without relying on color.</summary>
static class NeedIcons
{
	public const int Size = 17;
	const int TileSize = 14;
	const int GlyphSize = 10;
	const int GlyphOffset = 2;
	const int BadgeSize = 7;

	static readonly Color Green = new Color32(102, 217, 132, 255);
	static readonly Color Yellow = new Color32(255, 209, 74, 255);
	static readonly Color Red = new Color32(245, 104, 88, 255);

	static readonly Dictionary<(NeedKind, NeedLevel?), Sprite> sprites = new();

	static readonly Dictionary<NeedKind, string[]> glyphs = new()
	{
		[NeedKind.Power] = new[]
		{
			".....###..",
			"....###...",
			"...###....",
			"..###.....",
			".#######..",
			"....###...",
			"...###....",
			"..###.....",
			"..##......",
			"..#......."
		},
		[NeedKind.Water] = new[]
		{
			"....##....",
			"....##....",
			"...####...",
			"...####...",
			"..######..",
			".########.",
			".#.######.",
			".#..#####.",
			"..#..###..",
			"...####..."
		},
		[NeedKind.Workers] = new[]
		{
			"...####...",
			"..######..",
			".########.",
			"...#..#...",
			"...####...",
			"....##....",
			"..######..",
			".########.",
			".##.##.##.",
			".##.##.##."
		},
		[NeedKind.Goods] = new[]
		{
			"##########",
			"#........#",
			"##########",
			".#......#.",
			".#.####.#.",
			".#......#.",
			".#......#.",
			".#......#.",
			".########.",
			".........."
		},
		[NeedKind.Missiles] = new[]
		{
			"....##....",
			"...####...",
			"..######..",
			"..######..",
			"...####...",
			"...####...",
			"...####...",
			"..######..",
			".########.",
			".##.##.##."
		},
		[NeedKind.Bunker] = new[]
		{
			"##########",
			"....##....",
			"....##....",
			"..######..",
			"...####...",
			"....##....",
			"##########",
			"#........#",
			"#........#",
			"##########"
		}
	};

	static readonly string[] exclamation = { "..#..", "..#..", "..#..", ".....", "..#.." };
	static readonly string[] cross = { "#...#", ".#.#.", "..#..", ".#.#.", "#...#" };

	/// <summary>Without a level the icon only says which need it is.</summary>
	public static Sprite Of(NeedKind kind, NeedLevel? level = null)
	{
		if (!sprites.TryGetValue((kind, level), out var sprite) || sprite == null)
			sprites[(kind, level)] = sprite = HudFrame.Draw(Size, Size, (x, y) => Pixel(glyphs[kind], level, x, y));
		return sprite;
	}

	public static Color ColorOf(NeedLevel level) => level switch
	{
		NeedLevel.Supplied => Green,
		NeedLevel.Short => Yellow,
		_ => Red
	};

	static Color Pixel(string[] glyph, NeedLevel? level, int x, int y)
	{
		if (level is NeedLevel.Short or NeedLevel.Missing)
		{
			int left = x - (Size - BadgeSize), low = y - (Size - BadgeSize);
			if (left >= 0 && low >= 0 && !IsCorner(left, low, BadgeSize))
				return IsSet(level == NeedLevel.Short ? exclamation : cross, left - 1, low - 1) ? HudFrame.Cream : HudFrame.Ink;
		}
		if (x >= TileSize || y >= TileSize || IsCorner(x, y, TileSize))
			return Color.clear;
		bool rim = x == 0 || y == 0 || x == TileSize - 1 || y == TileSize - 1;
		return rim || IsSet(glyph, x - GlyphOffset, y - GlyphOffset) ? HudFrame.Ink : level is { } known ? ColorOf(known) : HudFrame.Cream;
	}

	static bool IsCorner(int x, int y, int size) => (x == 0 || x == size - 1) && (y == 0 || y == size - 1);

	static bool IsSet(string[] rows, int x, int y) =>
		y >= 0 && y < rows.Length && x >= 0 && x < rows[0].Length && rows[rows.Length - 1 - y][x] == '#';
}
