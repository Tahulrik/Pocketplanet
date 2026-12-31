#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using UnityEngine;

internal sealed class DebugToggle : IDebugRow
{
	const float Height = 96;
	readonly string title;
	readonly Func<bool> read;
	readonly DebugButton button;

	public RectTransform Rect => button.Rect;

	internal DebugToggle(Transform parent, string title, float width, Func<bool> read, Action<bool> write)
	{
		this.title = title;
		this.read = read;
		button = new DebugButton(parent, title, new Vector2(width, Height), () =>
		{
			write(!read());
			Refresh();
		});
	}

	public void Refresh()
	{
		bool on = read();
		button.Show($"{title}: {(on ? "on" : "off")}", on);
	}
}
#endif
