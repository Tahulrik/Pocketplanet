using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Holds a value at one of a few levels. The first button gives it back to the game.</summary>
internal sealed class DebugChoice<T> : IDebugRow where T : struct
{
	const float CaptionHeight = 56;
	const float ButtonHeight = 88;
	const float Spacing = 10;
	readonly string title;
	readonly Func<T?> read;
	readonly Text caption;
	readonly List<(DebugButton button, string text, T? value)> options = new();

	public RectTransform Rect { get; }

	internal DebugChoice(Transform parent, string title, float width, IReadOnlyList<(string text, T value)> levels,
		Func<T?> read, Action<T?> write, string release = "Auto")
	{
		this.title = title;
		this.read = read;
		Rect = OverlayFactory.CreateRect(parent, title);
		Rect.sizeDelta = new Vector2(width, CaptionHeight + ButtonHeight);
		caption = OverlayFactory.CreateText(Rect, "", 38);
		caption.color = HudFrame.Ink;
		caption.alignment = TextAnchor.UpperCenter;

		float buttonWidth = (width - levels.Count * Spacing) / (levels.Count + 1);
		AddOption(release, null, buttonWidth, write);
		foreach (var (text, value) in levels)
			AddOption(text, value, buttonWidth, write);
	}

	void AddOption(string text, T? value, float width, Action<T?> write)
	{
		var button = new DebugButton(Rect, $"{title} {text}", new Vector2(width, ButtonHeight), () =>
		{
			write(value);
			Refresh();
		});
		button.Rect.anchorMin = button.Rect.anchorMax = button.Rect.pivot = Vector2.zero;
		button.Rect.anchoredPosition = new Vector2(options.Count * (width + Spacing), 0);
		options.Add((button, text, value));
	}

	public void Refresh()
	{
		var current = read();
		caption.text = title;
		foreach (var (button, text, value) in options)
		{
			bool chosen = EqualityComparer<T?>.Default.Equals(value, current);
			button.Show(text, chosen);
			if (chosen)
				caption.text = $"{title}: {text.ToLowerInvariant()}";
		}
	}
}
