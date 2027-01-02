using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A question above the menus at the bottom of the screen, with up to two buttons.</summary>
internal sealed class BottomBar
{
	const int SortingOrder = 57;
	const float Width = 860f;
	const float Height = 268f;
	const float AboveMenus = 330f;
	const float ButtonWidth = 390f;
	const float ButtonHeight = 104f;
	const float ButtonY = -66f;
	readonly RectTransform panel;

	public BottomBar(Transform owner, string name, string title, string hint)
	{
		var canvas = OverlayFactory.CreateOverlay(owner, name, SortingOrder);
		var image = OverlayFactory.CreateImage(canvas.transform, "Panel", null, new Vector2(Width, Height), Color.white);
		HudFrame.Apply(image, HudFrame.Dark, 6f);
		panel = image.rectTransform;
		panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(.5f, 0f);
		panel.anchoredPosition = Vector2.up * AboveMenus;
		Line(title, 40, HudFrame.Gold, 88f);
		Line(hint, 28, HudFrame.Cream, 32f);
	}

	void Line(string text, int size, Color color, float y)
	{
		var line = OverlayFactory.CreateText(panel, text, size);
		line.color = color;
		line.rectTransform.anchoredPosition = Vector2.up * y;
	}

	/// <param name="side">-1 for the left, 1 for the right, 0 for the middle.</param>
	public Button AddButton(string text, float side, Sprite frame, Action pressed)
	{
		var image = OverlayFactory.CreateImage(panel, text, null, new Vector2(ButtonWidth, ButtonHeight), Color.white);
		HudFrame.Apply(image, frame, 6f);
		image.rectTransform.anchoredPosition = new Vector2(side * (ButtonWidth / 2f + 12f), ButtonY);
		OverlayFactory.CreateText(image.transform, text, 34).color = HudFrame.Ink;
		var button = image.gameObject.AddComponent<Button>();
		button.navigation = new Navigation { mode = Navigation.Mode.None };
		button.onClick.AddListener(() => pressed());
		return button;
	}
}
