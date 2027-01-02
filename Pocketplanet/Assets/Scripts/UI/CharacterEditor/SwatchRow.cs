using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static BankWidgets;
using static HouseWidgets;

/// <summary>The colors of the open slot, in one row.</summary>
internal sealed class SwatchRow
{
	const float Widest = 84;
	const float OwnWidth = 1.7f;
	const float Gap = 6;

	readonly Transform parent;
	readonly Action changed;
	readonly List<(Image frame, Func<bool> active)> swatches = new();
	WardrobeSlot slot;
	Image own;

	public SwatchRow(Transform parent, Action changed)
	{
		this.parent = parent;
		this.changed = changed;
	}

	public void Show(WardrobeSlot choice, float width, float y)
	{
		foreach (var (frame, _) in swatches)
			UnityEngine.Object.Destroy(frame.gameObject);
		swatches.Clear();
		own = null;
		slot = choice;
		float places = slot.Colours.Count + (slot.ClearColour != null ? OwnWidth : 0);
		if (places == 0)
			return;
		float step = Mathf.Min(Widest + Gap, width / places);
		float x = -step * places / 2;
		if (slot.ClearColour != null)
		{
			own = Add("Natural", x + step * OwnWidth / 2, y, step * OwnWidth - Gap, slot.OwnColour(), slot.ClearColour, () => !slot.IsPainted());
			Label(own.transform, "Natural", 24, Ink);
			x += step * OwnWidth;
		}
		foreach (var colour in slot.Colours)
		{
			Add("Color", x + step / 2, y, step - Gap, colour, () => slot.Paint(colour), () => slot.IsPainted() && Same(slot.Colour(), colour));
			x += step;
		}
	}

	Image Add(string title, float x, float y, float width, Color colour, Action press, Func<bool> active)
	{
		var frame = Frame(parent, title, x, y, width, 84, HudFrame.Light, 4);
		var paint = Panel(frame.transform, "Paint", 0, 2, width - 26, 54, colour);
		ClickButton(frame, () =>
		{
			press();
			changed();
		});
		swatches.Add((frame, active));
		return paint;
	}

	public void Refresh()
	{
		foreach (var (frame, active) in swatches)
			frame.sprite = active() ? HudFrame.Selected : HudFrame.Light;
		if (own != null)
			own.color = slot.OwnColour();
	}

	static bool Same(Color one, Color other) => Mathf.Abs(one.r - other.r) + Mathf.Abs(one.g - other.g) + Mathf.Abs(one.b - other.b) < .02f;
}
