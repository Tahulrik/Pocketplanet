using UnityEngine;
using UnityEngine.UI;

/// <summary>A small text panel above a point on the screen. It never catches a finger. The owner may not be on a canvas.</summary>
sealed class HudTooltip
{
	const float NarrowestText = 260f;
	const float WidestText = 620f;
	const float Gap = 14f;
	const float Margin = 16f;
	const float HeadingHeight = 58f;
	const float LineHeight = 42f;
	const int SortingOrder = 58;

	readonly Canvas canvas;
	readonly RectTransform panel;
	readonly Text heading;
	readonly Text detail;

	internal HudTooltip(Transform owner)
	{
		canvas = OverlayFactory.CreateOverlay(owner, "Tooltip", SortingOrder);
		var frame = OverlayFactory.CreateImage(canvas.transform, "Panel", null, Vector2.zero, Color.white);
		HudFrame.Apply(frame, HudFrame.Dark, 5f);
		frame.raycastTarget = false;
		panel = frame.rectTransform;
		panel.anchorMin = panel.anchorMax = Vector2.zero;
		panel.pivot = new Vector2(.5f, 0f);
		heading = Line("", 34, HudFrame.Gold);
		detail = Line("", 26, HudFrame.Cream);
		Hide();
	}

	Text Line(string text, int size, Color color)
	{
		var line = OverlayFactory.CreateText(panel, text, size);
		line.color = color;
		line.horizontalOverflow = HorizontalWrapMode.Wrap;
		return line;
	}

	internal void Show(string title, string text, Vector2 screenPoint)
	{
		canvas.enabled = true;
		heading.text = title;
		detail.text = text;
		int lines = text.Length == 0 ? 0 : text.Split('\n').Length;
		float body = lines * LineHeight;
		float width = Mathf.Clamp(Mathf.Max(heading.preferredWidth, detail.preferredWidth), NarrowestText, WidestText) + 4f * Margin;
		panel.sizeDelta = new Vector2(width, HeadingHeight + body + 2f * Margin);
		Stretch(heading.rectTransform, body + Margin, Margin);
		Stretch(detail.rectTransform, Margin, HeadingHeight + Margin);
		Place(screenPoint / canvas.scaleFactor + Vector2.up * Gap);
	}

	void Place(Vector2 point)
	{
		var screen = ((RectTransform)canvas.transform).rect.size;
		float side = panel.sizeDelta.x / 2f + Margin;
		panel.anchoredPosition = new Vector2(Mathf.Clamp(point.x, side, Mathf.Max(side, screen.x - side)),
			Mathf.Clamp(point.y, 0f, screen.y - panel.sizeDelta.y - Margin));
	}

	static void Stretch(RectTransform line, float bottom, float top)
	{
		line.offsetMin = new Vector2(Margin, bottom);
		line.offsetMax = new Vector2(-Margin, -top);
	}

	internal void Hide()
	{
		if (canvas != null)
			canvas.enabled = false;
	}

	internal void Destroy()
	{
		if (canvas != null)
			Object.Destroy(canvas.gameObject);
	}
}
