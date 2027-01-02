using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

internal static class HouseWidgets
{
	public static readonly Color Ink = HudFrame.Ink;
	public static readonly Color Cream = HudFrame.Cream;
	public static readonly Color Gold = HudFrame.Gold;
	public const float FramePixel = 6;
	public static readonly Color Teal = new Color32(20, 118, 102, 255);

	public static Image Panel(Transform parent, string name, float x, float y, float w, float h, Color color, Sprite sprite = null)
	{
		var image = OverlayFactory.CreateImage(parent, name, sprite, new Vector2(w, h), color);
		image.rectTransform.anchoredPosition = new Vector2(x, y);
		image.raycastTarget = false;
		return image;
	}

	public static Image Frame(Transform parent, string name, float x, float y, float w, float h, Sprite frame, float pixel = FramePixel)
	{
		var image = Panel(parent, name, x, y, w, h, Color.white);
		HudFrame.Apply(image, frame, pixel);
		return image;
	}

	public static void Enable(Button button, bool enabled)
	{
		var colors = button.colors;
		colors.disabledColor = Color.white;
		button.colors = colors;
		button.interactable = enabled;
		button.image.sprite = enabled ? HudFrame.Selected : HudFrame.Disabled;
	}

	public static Text Label(Transform parent, string value, int size, Color color, float y = 0)
	{
		var text = OverlayFactory.CreateText(parent, value, size);
		text.rectTransform.anchoredPosition = Vector2.up * y;
		text.color = color;
		return text;
	}

	public static Button Click(Image image, UnityAction press)
	{
		image.raycastTarget = true;
		var button = image.gameObject.AddComponent<Button>();
		button.targetGraphic = image;
		button.onClick.AddListener(() =>
		{
			if (!HouseInterior.IsOpen || HouseInterior.AcceptsClick)
				press();
		});
		button.navigation = new Navigation { mode = Navigation.Mode.None };
		return button;
	}
}
