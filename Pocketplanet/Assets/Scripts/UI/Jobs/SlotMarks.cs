using Citizens.Jobs;
using UnityEngine;

/// <summary>The small pixel pictures on the work slots.</summary>
internal static class SlotMarks
{
	static readonly Color Grey = new Color32(104, 113, 126, 255);
	static readonly Color Shade = new Color32(66, 74, 88, 255);
	static Sprite hole;
	static Sprite chosen;
	static Sprite keep;
	static Sprite up;
	static Sprite down;
	static Sprite closed;
	static Sprite clock;

	/// <summary>A grey hole in the wall, where a portrait fits in.</summary>
	public static Sprite Hole => hole != null ? hole : hole = Recess(HudFrame.Ink, new Color32(190, 204, 211, 255));
	public static Sprite Chosen => chosen != null ? chosen : chosen = Recess(HudFrame.Gold, HudFrame.Gold);

	public static Sprite Keep => keep != null ? keep : keep = Draw(HudFrame.Gold,
		"..#####..", ".#ooooo#.", ".#o###o#.", ".#o#.#o#.", "#########", "#ooooooo#", "#ooo#ooo#", "#ooo#ooo#", "#ooooooo#", "#########");

	public static Sprite Of(SlotRule rule) => rule switch { SlotRule.First => Up, SlotRule.Last => Down, _ => Closed };

	static Sprite Up => up != null ? up : up = Draw(new Color32(94, 227, 181, 255),
		"....#....", "...#o#...", "..#ooo#..", ".#ooooo#.", "#ooooooo#", "####o####", "..#ooo#..", "..#ooo#..", "..#####..");

	static Sprite Down => down != null ? down : down = Draw(new Color32(112, 200, 255, 255),
		"..#####..", "..#ooo#..", "..#ooo#..", "####o####", "#ooooooo#", ".#ooooo#.", "..#ooo#..", "...#o#...", "....#....");

	public static Sprite Closed => closed != null ? closed : closed = Draw(new Color32(255, 117, 99, 255),
		".##...##.", "#oo#.#oo#", "#ooo#ooo#", ".#ooooo#.", "..#ooo#..", ".#ooooo#.", "#ooo#ooo#", "#oo#.#oo#", ".##...##.");

	public static Sprite Clock => clock != null ? clock : clock = Draw(HudFrame.Cream,
		"..#####..", ".#ooooo#.", "#ooo#ooo#", "#ooo#ooo#", "#ooo###o#", "#ooooooo#", "#ooooooo#", ".#ooooo#.", "..#####..");

	static Sprite Draw(Color fill, params string[] rows) => HudFrame.Draw(rows[0].Length, rows.Length, (x, y) => rows[rows.Length - 1 - y][x] switch
	{
		'#' => HudFrame.Ink,
		'o' => fill,
		_ => Color.clear
	});

	// Shaded at the top and lit at the bottom, so it looks sunk into the wall.
	static Sprite Recess(Color edge, Color lip)
	{
		const int size = 9;
		return HudFrame.Draw(size, size, (x, y) =>
		{
			int side = Mathf.Min(x, size - 1 - x);
			if (side + Mathf.Min(y, size - 1 - y) == 0)
				return Color.clear;
			if (y == 0)
				return lip;
			return side == 0 || y == size - 1 ? edge : y >= size - 3 || x == 1 ? Shade : Grey;
		}, Vector4.one * 3);
	}
}
