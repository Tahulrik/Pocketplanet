using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The category label and filter buttons on top of the Build drawer. They slide in and out with it.</summary>
public sealed class BuildFilterBar : MonoBehaviour
{
	const float LabelHeight = 72f;
	const float ButtonHeight = 92f;
	const float Padding = 16f;
	const float Height = LabelHeight + ButtonHeight + Padding;

	readonly Dictionary<CardCategory, Image> buttons = new Dictionary<CardCategory, Image>();
	Action<CardCategory> chosen;
	RectTransform drawer;
	RectTransform triggers;
	Vector2 triggersHome;
	CityHudLayout layout;
	CanvasGroup group;
	Text label;

	internal static BuildFilterBar On(ScrollRect tray, Action<CardCategory> chosen)
	{
		var rect = OverlayFactory.CreateRect(tray.transform, "Filters");
		rect.anchorMin = new Vector2(0f, 1f);
		rect.anchorMax = Vector2.one;
		rect.pivot = new Vector2(.5f, 0f);
		rect.sizeDelta = new Vector2(0f, Height);
		var bar = rect.gameObject.AddComponent<BuildFilterBar>();
		bar.Build((RectTransform)tray.transform.parent, chosen);
		return bar;
	}

	void Build(RectTransform panel, Action<CardCategory> onChosen)
	{
		drawer = panel;
		chosen = onChosen;
		layout = GetComponentInParent<CityHudLayout>();
		group = gameObject.AddComponent<CanvasGroup>();
		foreach (var trigger in FindObjectsByType<TriggerButtonSetup>())
			if (trigger.Panel == panel.gameObject)
				triggers = (RectTransform)trigger.transform.parent;
		if (triggers != null)
			triggersHome = triggers.anchoredPosition;

		gameObject.AddComponent<Image>().color = HudFrame.Ink;
		label = OverlayFactory.CreateText(transform, "", 50);
		label.color = HudFrame.Gold;
		Span(label.rectTransform, 0f, 1f, ButtonHeight + Padding, LabelHeight);
		foreach (CardCategory category in Enum.GetValues(typeof(CardCategory)))
			AddButton(category);
	}

	void AddButton(CardCategory category)
	{
		var image = OverlayFactory.CreateImage(transform, category.ToString(), null, Vector2.zero, Color.white);
		HudFrame.Apply(image, HudFrame.Dark, 6f);
		OverlayFactory.CreateText(image.transform, category.ToString(), 40);
		image.gameObject.AddComponent<Button>().onClick.AddListener(() => chosen(category));
		buttons[category] = image;
	}

	static void Span(RectTransform rect, float left, float right, float bottom, float height)
	{
		rect.anchorMin = new Vector2(left, 0f);
		rect.anchorMax = new Vector2(right, 0f);
		rect.offsetMin = new Vector2(Padding / 2f, bottom);
		rect.offsetMax = new Vector2(-Padding / 2f, bottom + height);
	}

	/// <summary>Shows a button for each category on offer, with the chosen one lit and its name on top.</summary>
	internal void Show(ICollection<CardCategory> offered, CardCategory category, string heading)
	{
		label.text = heading;
		int place = 0;
		foreach (var pair in buttons)
		{
			pair.Value.gameObject.SetActive(offered.Contains(pair.Key));
			if (!offered.Contains(pair.Key))
				continue;
			Span(pair.Value.rectTransform, (float)place / buttons.Count, (place + 1f) / buttons.Count, Padding / 2f, ButtonHeight);
			place++;
			bool active = pair.Key == category;
			pair.Value.sprite = active ? HudFrame.Selected : HudFrame.Dark;
			pair.Value.GetComponentInChildren<Text>(true).color = active ? HudFrame.Ink : HudFrame.Cream;
		}
	}

	void LateUpdate()
	{
		float open = 1f - Mathf.Clamp01(Mathf.Abs(drawer.anchoredPosition.x) / drawer.rect.width);
		group.alpha = open > .01f ? 1f : 0f;
		group.blocksRaycasts = open > .01f;
		if (triggers != null)
			triggers.anchoredPosition = triggersHome + Vector2.up * (Height * open);
		if (layout != null)
			layout.FilterHeight = Height * open;
	}
}
