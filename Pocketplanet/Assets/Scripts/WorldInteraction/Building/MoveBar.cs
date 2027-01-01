using System;
using Buildings;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Asks at the bottom of the screen whether the building goes here, and says what that takes.</summary>
internal sealed class MoveBar
{
	const int SortingOrder = 57;
	const float Width = 860f;
	const float Height = 268f;
	const float AboveMenus = 330f;
	const float ButtonWidth = 390f;
	const float ButtonHeight = 104f;
	const float ButtonY = -66f;

	readonly Button confirm;
	readonly Text confirmLabel;

	public MoveBar(Transform owner, string building, float seconds, Action cancel, Action move)
	{
		var canvas = OverlayFactory.CreateOverlay(owner, "Move bar", SortingOrder);
		var panel = OverlayFactory.CreateImage(canvas.transform, "Panel", null, new Vector2(Width, Height), Color.white);
		HudFrame.Apply(panel, HudFrame.Dark, 6f);
		var rect = panel.rectTransform;
		rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 0f);
		rect.anchoredPosition = Vector2.up * AboveMenus;
		Line(rect, $"Move the {building.ToLowerInvariant()}", 40, HudFrame.Gold, 88f);
		Line(rect, $"Drag the planet to its new place · takes {WorkTimes.Describe(seconds)}", 28, HudFrame.Cream, 32f);
		AddButton(rect, "Cancel", -1f, HudFrame.Light, cancel);
		confirm = AddButton(rect, $"Move here · {GameHandler.Instance.PriceTag(MoveRules.Price)}", 1f, HudFrame.Selected, move);
		confirmLabel = confirm.GetComponentInChildren<Text>();
	}

	public void Show(bool canMove)
	{
		if (confirm.interactable == canMove)
			return;
		HouseWidgets.Enable(confirm, canMove);
		confirmLabel.color = canMove ? HudFrame.Ink : HudFrame.Slate;
	}

	static void Line(Transform parent, string text, int size, Color color, float y)
	{
		var line = OverlayFactory.CreateText(parent, text, size);
		line.color = color;
		line.rectTransform.anchoredPosition = Vector2.up * y;
	}

	static Button AddButton(Transform parent, string text, float side, Sprite frame, Action pressed)
	{
		var image = OverlayFactory.CreateImage(parent, text, null, new Vector2(ButtonWidth, ButtonHeight), Color.white);
		HudFrame.Apply(image, frame, 6f);
		image.rectTransform.anchoredPosition = new Vector2(side * (ButtonWidth / 2f + 12f), ButtonY);
		OverlayFactory.CreateText(image.transform, text, 34).color = HudFrame.Ink;
		var button = image.gameObject.AddComponent<Button>();
		button.navigation = new Navigation { mode = Navigation.Mode.None };
		button.onClick.AddListener(() => pressed());
		return button;
	}
}
