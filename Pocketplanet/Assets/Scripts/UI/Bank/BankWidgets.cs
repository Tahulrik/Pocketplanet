using System.Globalization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

internal static class BankWidgets
{
	static readonly CultureInfo Danish = CultureInfo.GetCultureInfo("da-DK");
	internal static readonly Color Paper = new Color32(255, 251, 237, 255);
	internal static readonly Color Slate = new Color32(69, 88, 121, 255);
	internal static readonly Color Rust = new Color32(173, 62, 44, 255);

	internal static Button ClickButton(Image image, UnityAction action)
	{
		image.raycastTarget = true;
		var button = image.gameObject.AddComponent<Button>();
		button.targetGraphic = image;
		button.navigation = new Navigation { mode = Navigation.Mode.None };
		button.onClick.AddListener(action);
		return button;
	}

	internal static Text Field(Transform parent, float x, float y, int size, Color tint, TextAnchor alignment)
	{
		var label = HouseWidgets.Label(parent, "", size, tint);
		label.rectTransform.anchorMin = label.rectTransform.anchorMax = Vector2.one * .5f;
		label.rectTransform.sizeDelta = new Vector2(405, 64);
		label.rectTransform.pivot = new Vector2(alignment == TextAnchor.MiddleRight ? 1 : 0, .5f);
		label.rectTransform.anchoredPosition = new Vector2(x, y);
		label.alignment = alignment;
		return label;
	}

	internal static string Coins(decimal value) => value.ToString("N2", CultureInfo.InvariantCulture);
	internal static string DanishAmount(decimal value) => value.ToString("N2", Danish);
	internal static string Kroner(decimal value) => DanishAmount(value) + " kr.";
}
