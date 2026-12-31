using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

internal static class HouseWidgets
{
	public static readonly Color Ink = new Color32(27, 38, 63, 255);
	public static readonly Color Cream = new Color32(255, 246, 219, 255);
	public static readonly Color Gold = new Color32(255, 207, 97, 255);
	public static readonly Color Teal = new Color32(20, 118, 102, 255);

	public static Image Panel(Transform parent, string name, float x, float y, float w, float h, Color color, Sprite sprite = null)
	{
		var image = OverlayFactory.CreateImage(parent, name, sprite, new Vector2(w, h), color);
		image.rectTransform.anchoredPosition = new Vector2(x, y);
		image.raycastTarget = false;
		return image;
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
			if (HouseInterior.AcceptsClick)
				press();
		});
		button.navigation = new Navigation { mode = Navigation.Mode.None };
		return button;
	}
}
