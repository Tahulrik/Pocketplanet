using System.Collections.Generic;
using Buildings;
using UnityEngine;

internal readonly struct WealthMark
{
	public readonly RectInt Area;
	public readonly Color32 Color;
	public readonly WealthLevel Level;

	public WealthMark(RectInt area, Color32 color, WealthLevel level)
	{
		Area = area;
		Color = color;
		Level = level;
	}
}

// Measured in blocks from the room's lower left corner.
internal sealed class WealthPattern
{
	static readonly Color32 Gloom = new(20, 22, 32, 138);
	static readonly Color32 Mould = new(44, 58, 46, 225);
	static readonly Color32 MouldSpot = new(82, 100, 66, 225);
	static readonly Color32 Drip = new(48, 44, 40, 150);
	static readonly Color32 Puddle = new(72, 98, 116, 235);
	static readonly Color32 PuddleShine = new(142, 170, 182, 235);
	static readonly Color32 Dullness = new(74, 70, 74, 92);
	static readonly Color32 Plaster = new(186, 174, 156, 255);
	static readonly Color32 PaperCurl = new(116, 104, 92, 255);
	static readonly Color32 FloorPatch = new(142, 112, 82, 255);
	static readonly Color32 FloorNail = new(70, 52, 44, 255);
	static readonly Color32 Fade = new(126, 120, 116, 84);
	static readonly Color32 Scuff = new(70, 48, 40, 130);
	static readonly Color32 Lath = new(150, 128, 104, 255);
	static readonly Color32 Cosy = new(255, 206, 128, 16);
	static readonly Color32 Cream = new(246, 230, 196, 255);
	static readonly Color32 CreamLight = new(255, 248, 226, 255);
	static readonly Color32 CreamShade = new(188, 160, 122, 255);
	static readonly Color32 Shine = new(255, 214, 120, 24);
	static readonly Color32 Gold = new(240, 184, 62, 255);
	static readonly Color32 GoldLight = new(255, 231, 142, 255);
	static readonly Color32 GoldShade = new(168, 108, 38, 255);
	static readonly Color32 Drape = new(132, 34, 62, 255);
	static readonly Color32 DrapeFold = new(94, 22, 50, 255);
	static readonly Color32 Candle = new(255, 248, 214, 255);

	readonly List<WealthMark> marks = new();
	readonly System.Random random;
	readonly int width;
	readonly int height;
	int Floor => height / 5;

	public IReadOnlyList<WealthMark> Marks => marks;

	public WealthPattern(int width, int height, int seed, bool industrial = false)
	{
		this.width = width;
		this.height = height;
		random = new System.Random(seed);
		AddAbysmal();
		AddPoor();
		AddModest();
		AddComfortable();
		AddWealthy(industrial);
	}

	void AddAbysmal()
	{
		const WealthLevel level = WealthLevel.Abysmal;
		Add(0, 0, width, height, Gloom, level);
		for (int x = random.Next(4); x < width; x += random.Next(3, 9))
		{
			int length = random.Next(height / 12, height / 3);
			Add(x, height - length, random.Next(1, 3), length, Drip, level);
		}
		AddMould(0, 1, level);
		AddMould(width, -1, level);
		AddPuddle(random.Next(width / 8, width / 3), level);
		AddPuddle(random.Next(width / 2, width * 3 / 4), level);
	}

	void AddMould(int wall, int inward, WealthLevel level)
	{
		for (int row = 0; row < height / 2; row++)
		{
			int reach = Mathf.Max(1, width / 8 * (height / 2 - row) / (height / 2) + random.Next(-2, 3));
			Add(inward > 0 ? wall : wall - reach, height - 1 - row, reach, 1, Mould, level);
			Add(wall + inward * random.Next(1, reach + 3), height - 1 - row, 1, 1, MouldSpot, level);
		}
	}

	void AddPuddle(int x, WealthLevel level)
	{
		int span = width / 7;
		Add(x + 2, 1, span - 4, 1, Puddle, level);
		Add(x, 2, span, 2, Puddle, level);
		Add(x + 3, 4, span - 5, 1, Puddle, level);
		Add(x + 3, 3, span / 3, 1, PuddleShine, level);
	}

	void AddPoor()
	{
		const WealthLevel level = WealthLevel.Poor;
		Add(0, 0, width, height, Dullness, level);
		for (int i = 0; i < 4; i++)
			AddPeelingPaper(width * i / 4 + random.Next(1, width / 8), level);
		for (int i = 0; i < 2; i++)
			AddFloorPatch(width * i / 2 + random.Next(2, width / 4), level);
	}

	void AddPeelingPaper(int x, WealthLevel level)
	{
		int across = random.Next(5, 9);
		int up = random.Next(height / 9, height / 5);
		Add(x, height - up, across, up, Plaster, level);
		Add(x + 1, height - up - 1, across - 2, 1, Plaster, level);
		Add(x - 1, height - up - 3, across + 1, 3, PaperCurl, level);
	}

	void AddFloorPatch(int x, WealthLevel level)
	{
		int across = random.Next(10, 16);
		Add(x, 2, across, 4, FloorPatch, level);
		foreach (int nail in new[] { x + 1, x + across - 2 })
		{
			Add(nail, 2, 1, 1, FloorNail, level);
			Add(nail, 5, 1, 1, FloorNail, level);
		}
	}

	void AddModest()
	{
		const WealthLevel level = WealthLevel.Modest;
		Add(0, 0, width, height, Fade, level);
		for (int i = 0; i < 6; i++)
			Add(random.Next(width), random.Next(1, Floor), random.Next(4, 11), 1, Scuff, level);
		for (int x = random.Next(3, 9); x < width; x += random.Next(9, 20))
			Add(x, height - 2, random.Next(3, 8), 2, Lath, level);
	}

	void AddComfortable()
	{
		const WealthLevel level = WealthLevel.Comfortable;
		Add(0, 0, width, height, Cosy, level);
		AddTrim(height - 4, CreamShade, Cream, CreamLight, level);
		AddTrim(0, CreamShade, Cream, CreamLight, level);
	}

	void AddWealthy(bool industrial)
	{
		const WealthLevel level = WealthLevel.Wealthy;
		Add(0, 0, width, height, Shine, level);
		AddTrim(height - 4, GoldShade, Gold, GoldLight, level);
		AddTrim(0, GoldShade, Gold, GoldLight, level);
		if (industrial)
		{
			foreach (int x in new[] { 1, width - 4 })
			{
				Add(x, 3, 3, height - 7, GoldShade, level);
				Add(x + 1, 3, 1, height - 7, GoldLight, level);
			}
			return;
		}
		AddDrape(0, level);
		AddDrape(width - width / 13, level);
		AddChandelier(level);
	}

	void AddTrim(int y, Color32 shade, Color32 body, Color32 shine, WealthLevel level)
	{
		Add(0, y, width, 1, shade, level);
		Add(0, y + 1, width, 1, body, level);
		Add(0, y + 2, width, 1, shine, level);
	}

	void AddDrape(int x, WealthLevel level)
	{
		int span = width / 13;
		Add(x, 0, span, height, Drape, level);
		for (int fold = 1; fold < span; fold += 3)
			Add(x + fold, 0, 1, height, DrapeFold, level);
		Add(x, height / 2, span, 2, Gold, level);
	}

	void AddChandelier(WealthLevel level)
	{
		int centre = width / 2;
		int reach = Mathf.Max(6, width / 9);
		int y = height * 7 / 10;
		Add(centre, y, 1, height - y, GoldShade, level);
		Add(centre - reach, y, reach * 2 + 1, 1, Gold, level);
		Add(centre - reach / 2, y - 2, reach / 2 * 2 + 1, 2, GoldShade, level);
		for (int i = -2; i <= 2; i++)
		{
			int x = centre + i * reach / 2;
			Add(x, y + 1, 1, 2, Candle, level);
			Add(x, y + 3, 1, 1, GoldLight, level);
			Add(x, y - 3, 1, 1, Candle, level);
		}
	}

	void Add(int x, int y, int across, int up, Color32 color, WealthLevel level)
	{
		var area = new RectInt(x, y, across, up);
		area.ClampToBounds(new RectInt(0, 0, width, height));
		if (area.width > 0 && area.height > 0)
			marks.Add(new WealthMark(area, color, level));
	}
}
