using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A small panel on the screen that tells what happens to some buildings, with a line to each. It never catches a finger.</summary>
internal sealed class EffectLabel
{
	const int FontSize = 28;
	const float LineHeight = 36f;
	const float Padding = 12f;
	const float LineWidth = 4f;
	static readonly Color LineColor = new Color(1f, .965f, .86f, .75f);

	readonly List<RectTransform> lines = new();
	readonly Transform lineLayer;
	readonly RectTransform panel;
	readonly Text text;

	/// <summary>The lines of all labels share a layer behind the panels.</summary>
	public EffectLabel(Transform panelLayer, Transform lineLayer)
	{
		this.lineLayer = lineLayer;
		var frame = OverlayFactory.CreateImage(panelLayer, "Effect", null, Vector2.zero, Color.white);
		HudFrame.Apply(frame, HudFrame.Dark, 4f);
		frame.raycastTarget = false;
		panel = frame.rectTransform;
		panel.anchorMin = panel.anchorMax = Vector2.zero;
		panel.pivot = new Vector2(.5f, 0f);
		text = OverlayFactory.CreateText(panel, "", FontSize);
		text.supportRichText = true;
	}

	public Vector2 Size => panel.sizeDelta;

	public void Write(string value)
	{
		if (text.text == value)
			return;
		text.text = value;
		panel.sizeDelta = new Vector2(text.preferredWidth + 3f * Padding, value.Split('\n').Length * LineHeight + 2f * Padding);
	}

	/// <summary>Puts the lower middle of the panel at a place on the canvas.</summary>
	public void Place(Vector2 position, IReadOnlyList<Vector2> targets)
	{
		Show(true);
		panel.anchoredPosition = position;
		while (lines.Count < targets.Count)
			lines.Add(AddLine());
		for (int i = 0; i < lines.Count; i++)
		{
			lines[i].gameObject.SetActive(i < targets.Count);
			if (i < targets.Count)
				Draw(lines[i], targets[i], position + Vector2.up * Padding);
		}
	}

	RectTransform AddLine()
	{
		var line = OverlayFactory.CreateImage(lineLayer, "Line", null, Vector2.zero, LineColor);
		line.raycastTarget = false;
		line.rectTransform.anchorMin = line.rectTransform.anchorMax = Vector2.zero;
		line.rectTransform.pivot = new Vector2(.5f, 0f);
		return line.rectTransform;
	}

	static void Draw(RectTransform line, Vector2 from, Vector2 to)
	{
		line.anchoredPosition = from;
		line.sizeDelta = new Vector2(LineWidth, (to - from).magnitude);
		line.localRotation = Quaternion.FromToRotation(Vector3.up, to - from);
	}

	public void Show(bool visible)
	{
		panel.gameObject.SetActive(visible);
		if (!visible)
			foreach (var line in lines)
				line.gameObject.SetActive(false);
	}
}
