using System;
using UnityEngine;

/// <summary>Says at the bottom of the screen what the player is picking a building for.</summary>
internal sealed class PickBar
{
	public PickBar(Transform owner, string title, string hint, Action cancel, (string label, Action choose)? shortcut)
	{
		var bar = new BottomBar(owner, "Pick bar", title, hint);
		bar.AddButton("Cancel", shortcut == null ? 0f : -1f, HudFrame.Light, cancel);
		if (shortcut is { } other)
			bar.AddButton(other.label, 1f, HudFrame.Selected, other.choose);
	}
}
