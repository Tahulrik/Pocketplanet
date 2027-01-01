using Buildings;
using UnityEngine;

/// <summary>Where the rooms of a shop are, by plot. Small and medium shops keep their door in view, a wide one has its rooms above it.</summary>
internal static class ShopLayout
{
	// Sprite-local bounds.
	public static Rect Opening(PlotSize plot) => plot switch
	{
		PlotSize.Wide => Rect.MinMaxRect(.08f, .26f, .92f, .735f),
		PlotSize.Medium => Rect.MinMaxRect(.063f, .075f, .937f, .71f),
		_ => Rect.MinMaxRect(.06f, .07f, .94f, .315f)
	};

	// Parts of the opening, measured from its upper left corner.
	public static Rect Slot(PlotSize plot, int room) => plot switch
	{
		PlotSize.Wide => new Rect(room % 2 * .5f, room / 2 * .5f, .5f, .5f),
		PlotSize.Medium => room switch
		{
			0 => new Rect(0, 0, .5f, 1),
			1 => new Rect(.735f, .45f, .265f, .55f),
			_ => new Rect(.5f, 0, .5f, .45f)
		},
		_ => new Rect(room * .64f, 0, .36f, 1)
	};
}
