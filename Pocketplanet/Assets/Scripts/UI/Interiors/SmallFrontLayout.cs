using Buildings;
using UnityEngine;

/// <summary>Where the rooms are in a building that has not grown yet. They stand side by side on its only floor.</summary>
internal static class SmallFrontLayout
{
	// Measured in source pixels from the bottom left of the small front.
	public static Rect Opening(Building building, Rect sprite) => building switch
	{
		Harbor => Share(sprite, 75, 55, 485, 275),
		SubwayStation => Share(sprite, 70, 40, 490, 240),
		Airport => Share(sprite, 75, 65, 705, 260),
		Factory => Share(sprite, 60, 45, 760, 275),
		_ => Share(sprite, sprite.width * .06f, 30, sprite.width * .94f, 215)
	};

	public static Rect Slot(int index, int rooms) => new((float)index / rooms, 0, 1f / rooms, 1);

	static Rect Share(Rect sprite, float left, float bottom, float right, float top) =>
		Rect.MinMaxRect(left / sprite.width, bottom / sprite.height, right / sprite.width, top / sprite.height);
}
