using System.Collections.Generic;
using Buildings;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The text box of the arc menu. For a building it also explains each needs icon.</summary>
sealed class InfoPanel
{
	const float MinWidth = 440f;
	const float MinHeight = 138f;
	const float Margin = 28f;
	const float IconSize = NeedIcons.Size * 2.5f;
	const float RowHeight = IconSize + 6f;
	const float TextStart = 18f + IconSize + 10f;
	const float LegendFloor = 20f;

	readonly RectTransform panel;
	readonly Text text;
	readonly List<(Image icon, Text meaning)> legend = new();

	public bool IsOpen => panel.gameObject.activeSelf;
	public string Text => text.text;
	public Vector2 Size => panel.rect.size;

	public InfoPanel(Transform parent, int fontSize)
	{
		var frame = OverlayFactory.CreateImage(parent, "Details", null, new Vector2(MinWidth, MinHeight), Color.white);
		HudFrame.Apply(frame, HudFrame.Light, 6f);
		frame.raycastTarget = false;
		panel = frame.rectTransform;
		text = OverlayFactory.CreateText(panel, "", fontSize);
		text.color = HudFrame.Ink;
	}

	public void Show(string words, IReadOnlyList<BuildingNeed> needs)
	{
		text.text = words;
		float legendWidth = Explain(needs);
		float legendHeight = needs.Count == 0 ? 0f : needs.Count * RowHeight + LegendFloor;
		panel.sizeDelta = new Vector2(Mathf.Max(MinWidth, text.preferredWidth + Margin, legendWidth),
			Mathf.Max(needs.Count == 0 ? MinHeight : 0f, text.preferredHeight + Margin + legendHeight));
		text.rectTransform.offsetMin = new Vector2(0f, legendHeight + 4f);
		text.rectTransform.offsetMax = Vector2.up * (needs.Count == 0 ? 4f : -8f);
		panel.gameObject.SetActive(true);
	}

	public void Hide() => panel.gameObject.SetActive(false);

	public void Place(Vector2 position)
	{
		panel.anchoredPosition = position;
		panel.rotation = Quaternion.identity;
	}

	float Explain(IReadOnlyList<BuildingNeed> needs)
	{
		while (legend.Count < needs.Count)
			legend.Add(CreateRow(legend.Count));
		float width = 0f;
		for (int i = 0; i < legend.Count; i++)
		{
			var (icon, meaning) = legend[i];
			icon.gameObject.SetActive(i < needs.Count);
			if (i >= needs.Count)
				continue;
			icon.sprite = NeedIcons.Of(needs[i].Kind, needs[i].Level);
			icon.rectTransform.anchoredPosition = new Vector2(18f + IconSize * .5f, LegendFloor + (needs.Count - i - .5f) * RowHeight);
			meaning.text = $"{needs[i].Kind}: {needs[i].Meaning}";
			width = Mathf.Max(width, TextStart + meaning.preferredWidth + 20f);
		}
		return width;
	}

	(Image, Text) CreateRow(int index)
	{
		var icon = OverlayFactory.CreateImage(panel, "Need " + index, null, Vector2.one * IconSize, Color.white);
		icon.raycastTarget = false;
		icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = Vector2.zero;
		var meaning = OverlayFactory.CreateText(icon.transform, "", text.fontSize - 2);
		meaning.color = HudFrame.Ink;
		meaning.alignment = TextAnchor.MiddleLeft;
		meaning.rectTransform.anchoredPosition = Vector2.right * (IconSize + 10f);
		return (icon, meaning);
	}
}
