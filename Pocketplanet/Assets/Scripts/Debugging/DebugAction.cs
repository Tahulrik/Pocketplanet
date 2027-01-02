using System;
using UnityEngine;

internal sealed class DebugAction : IDebugRow
{
	const float Height = 96;
	readonly DebugButton button;

	public RectTransform Rect => button.Rect;

	internal DebugAction(Transform parent, string title, float width, Action press) =>
		button = new DebugButton(parent, title, new Vector2(width, Height), () => press());

	public void Refresh()
	{
	}
}
