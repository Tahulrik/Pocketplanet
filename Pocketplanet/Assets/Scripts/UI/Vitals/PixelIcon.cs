using System.Collections.Generic;
using UnityEngine;

/// <summary>Small pictures for the main screen, drawn from rows of letters in the colors of its frames.</summary>
internal static class PixelIcon
{
	static readonly Dictionary<char, Color> Colors = new()
	{
		['#'] = HudFrame.Ink, ['y'] = HudFrame.Gold, ['c'] = HudFrame.Cream, ['o'] = new Color32(219, 129, 56, 255),
		['g'] = new Color32(24, 150, 104, 255), ['r'] = new Color32(214, 64, 48, 255), ['s'] = new Color32(132, 147, 168, 255)
	};

	static Sprite happy, content, sad, coins, up, down, level, plus, minus;

	internal static Sprite Happy => happy != null ? happy : happy = Face("y#yyyyy#y", "yy#####yy");
	internal static Sprite Content => content != null ? content : content = Face("yyyyyyyyy", "yy#####yy");
	internal static Sprite Sad => sad != null ? sad : sad = Face("yy#####yy", "y#yyyyy#y");

	internal static Sprite Coins => coins != null ? coins : coins = Draw(
		"...........",
		"...#####...",
		"..#yyyyy#..",
		"..#ccccc#..",
		"..#ooooo#..",
		".##yyyyy##.",
		"#yy#####yy#",
		"#cccc#cccc#",
		"#oooo#oooo#",
		"#yyyy#yyyy#",
		".####.####.");

	internal static Sprite Up => up != null ? up : up = Draw("...g...", "..ggg..", ".ggggg.", "ggggggg", "..ggg..", "..ggg..", "..ggg..");
	internal static Sprite Down => down != null ? down : down = Draw("..rrr..", "..rrr..", "..rrr..", "rrrrrrr", ".rrrrr.", "..rrr..", "...r...");
	internal static Sprite Level => level != null ? level : level = Draw(".......", ".......", "sssssss", "sssssss", "sssssss", ".......", ".......");

	internal static Sprite Plus => plus != null ? plus : plus = Draw("..ggg..", "..ggg..", "ggggggg", "ggggggg", "ggggggg", "..ggg..", "..ggg..");
	internal static Sprite Minus => minus != null ? minus : minus = Draw(".......", ".......", "rrrrrrr", "rrrrrrr", "rrrrrrr", ".......", ".......");

	static Sprite Face(string upperMouth, string lowerMouth) => Draw(
		"...#####...",
		".##yyyyy##.",
		".#yyyyyyy#.",
		"#yy#yyy#yy#",
		"#yy#yyy#yy#",
		"#yyyyyyyyy#",
		$"#{upperMouth}#",
		$"#{lowerMouth}#",
		".#yyyyyyy#.",
		".##ooooo##.",
		"...#####...");

	static Sprite Draw(params string[] rows)
	{
		int width = rows[0].Length, height = rows.Length;
		var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
		{
			filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave
		};
		for (int y = 0; y < height; y++)
			for (int x = 0; x < width; x++)
				texture.SetPixel(x, height - 1 - y, Colors.TryGetValue(rows[y][x], out var color) ? color : Color.clear);
		texture.Apply(false, true);
		var sprite = Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect);
		sprite.hideFlags = HideFlags.HideAndDontSave;
		return sprite;
	}
}
