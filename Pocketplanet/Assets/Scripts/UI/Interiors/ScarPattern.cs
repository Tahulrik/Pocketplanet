using System.Collections.Generic;
using Buildings;
using UnityEngine;

internal readonly struct Scar
{
	public readonly RectInt Area;
	public readonly Color32 Color;
	public readonly DamageStage Stage;

	public Scar(RectInt area, Color32 color, DamageStage stage)
	{
		Area = area;
		Color = color;
		Stage = stage;
	}
}

// Measured in blocks from the room's lower left corner.
internal sealed class ScarPattern
{
	static readonly Color32 Soot = new(24, 18, 27, 88);
	static readonly Color32 Crack = new(29, 21, 31, 235);
	static readonly Color32 Edge = new(255, 236, 205, 70);
	static readonly Color32 Hole = new(23, 20, 36, 245);
	static readonly Color32 Brick = new(133, 67, 54, 255);
	static readonly Color32 Rubble = new(121, 105, 101, 255);
	static readonly Color32 RubbleTop = new(171, 151, 137, 255);

	readonly List<Scar> scars = new();
	readonly System.Random random;
	readonly int width;
	readonly int height;
	int Floor => height / 5;

	public IReadOnlyList<Scar> Scars => scars;

	public ScarPattern(int width, int height, int seed)
	{
		this.width = width;
		this.height = height;
		random = new System.Random(seed);
		Fill();
	}

	void Fill()
	{
		AddSoot();
		AddHole(DamageStage.Heavy);
		AddCracks();
		for (int i = 0; i < 9; i++)
			AddRubble(i < 3 ? DamageStage.Light : DamageStage.Heavy);
	}

	void AddSoot()
	{
		Add(0, 0, width, height, Soot, DamageStage.Heavy);
		for (int x = 0; x < width; x += 4)
		{
			int depth = random.Next(height / 10, height / 4);
			Add(x, height - depth, 4, depth, Soot, DamageStage.Light);
		}
	}

	void AddHole(DamageStage stage)
	{
		int radius = Mathf.Max(5, width / 11);
		var center = new Vector2Int(random.Next(radius + 2, Mathf.Max(radius + 3, width - radius - 2)),
			random.Next(height * 3 / 5, height * 4 / 5));
		for (int row = -radius * 2 / 3; row <= radius * 2 / 3; row++)
		{
			int reach = Mathf.RoundToInt(Mathf.Sqrt(radius * radius - row * row * 2.2f)) - random.Next(2);
			int left = center.x - reach;
			Add(left - 2, center.y + row, reach * 2 + 4, 1, Brick, stage);
			Add(left, center.y + row, reach * 2, 1, Hole, stage);
		}
		foreach (int side in new[] { -1, 1 })
			AddCrack(center + Vector2Int.right * side * radius, new Vector2Int(side, random.Next(2) * 2 - 1), width / 6, stage);
	}

	void AddCracks()
	{
		int length = Mathf.Min(width, height) / 2;
		int left = random.Next(2);
		for (int i = 0; i < 4; i++)
		{
			bool fromLeft = i % 2 == left;
			bool high = i is 0 or 3;
			var start = new Vector2Int(fromLeft ? 0 : width - 1,
				high ? height - 1 - random.Next(height / 10) : random.Next(height * 2 / 5, height * 3 / 5));
			AddCrack(start, new Vector2Int(fromLeft ? 1 : -1, high ? -1 : 1), length, i < 2 ? DamageStage.Light : DamageStage.Heavy);
		}
	}

	void AddCrack(Vector2Int at, Vector2Int heading, int length, DamageStage stage)
	{
		for (int walked = 0; walked < length;)
		{
			int run = random.Next(2, 5);
			int rise = random.Next(1, 4);
			int thickness = walked < length / 2 ? 2 : 1;
			Add(heading.x > 0 ? at.x : at.x - run + 1, at.y, run, thickness, Crack, stage);
			Add(heading.x > 0 ? at.x : at.x - run + 1, at.y - 1, run, 1, Edge, stage);
			at.x += heading.x * run;
			Add(at.x, heading.y > 0 ? at.y : at.y - rise, thickness, rise + 1, Crack, stage);
			at.y += heading.y * rise;
			walked += run;
			if (length > 12 && walked > length / 3 && walked - run <= length / 3)
				AddCrack(at, new Vector2Int(heading.x, -heading.y), length / 3, stage);
			if (at.y <= Floor || at.y >= height)
				return;
		}
	}

	void AddRubble(DamageStage stage)
	{
		int size = random.Next(2, 5);
		int x = random.Next(1, Mathf.Max(2, width - size - 1));
		int y = random.Next(1, Mathf.Max(2, Floor / 2));
		Add(x, y, size, size - 1, Rubble, stage);
		Add(x, y + size - 1, size - 1, 1, RubbleTop, stage);
	}

	void Add(int x, int y, int across, int up, Color32 color, DamageStage stage)
	{
		var area = new RectInt(x, y, across, up);
		area.ClampToBounds(new RectInt(0, 0, width, height));
		if (area.width > 0 && area.height > 0)
			scars.Add(new Scar(area, color, stage));
	}
}
