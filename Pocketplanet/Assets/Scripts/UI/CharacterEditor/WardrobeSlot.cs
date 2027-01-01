using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Something that fits in a slot. Some pieces come with a color of their own.</summary>
internal readonly struct Piece
{
	public Piece(Sprite picture, Color? colour = null) => (Picture, Colour) = (picture, colour);

	public Sprite Picture { get; }
	public Color? Colour { get; }
}

/// <summary>One thing about a person that can be changed: what they can have there, and in which colors.</summary>
internal sealed class WardrobeSlot
{
	public string Title { get; set; }
	public IReadOnlyList<Piece> Pieces { get; set; }
	public IReadOnlyList<Color> Colours { get; set; } = Array.Empty<Color>();
	public bool OnFace { get; set; }

	/// <summary>Hides the brows or the mouth that everyone is drawn with. Choosing nothing brings that one back.</summary>
	public Sprite Cover { get; set; }

	public Func<Sprite> Worn { get; set; }
	public Action<Piece> Wear { get; set; }
	public Func<Color> Colour { get; set; } = () => Color.white;
	public Action<Color> Paint { get; set; }

	/// <summary>Goes back to the color they have by themselves. Only hair has one.</summary>
	public Action ClearColour { get; set; }
	public Func<Color> OwnColour { get; set; }
	public Func<bool> IsPainted { get; set; } = () => true;
}

internal sealed class WardrobeTab
{
	public WardrobeTab(string title, params WardrobeSlot[] slots) => (Title, Slots) = (title, slots);

	public string Title { get; }
	public IReadOnlyList<WardrobeSlot> Slots { get; }
}
