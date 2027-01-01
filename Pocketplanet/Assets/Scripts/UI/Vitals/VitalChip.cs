using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One of the city's vitals on the main screen: a picture, its state in a word and a bar, and an arrow for where it is going.</summary>
internal sealed class VitalChip
{
	internal const float Width = 272;
	internal const float Height = 84;
	const float IconSize = 55;
	const float ArrowSize = 28;
	const float TextLeft = 74;
	const float BarWidth = 150;
	const float BarHeight = 14;
	const float MiddleWidth = 4;
	const float FairReach = .2f;
	const int FontSize = 24;
	static readonly Color Good = new Color32(24, 150, 104, 255);
	static readonly Color Fair = new Color32(236, 168, 52, 255);
	static readonly Color Poor = new Color32(214, 64, 48, 255);

	readonly Image icon;
	readonly Text state;
	readonly Image bar;
	readonly Image arrow;

	internal VitalChip(RectTransform parent, string name, float x, Sprite picture)
	{
		var frame = HouseWidgets.Frame(parent, name, x, 0, Width, Height, HudFrame.Light);
		icon = Child(frame, "Icon", 14 + IconSize / 2, 2, new Vector2(IconSize, IconSize), Color.white, picture);
		state = HouseWidgets.Label(frame.transform, "", FontSize, HudFrame.Ink);
		state.name = name + " state";
		state.alignment = TextAnchor.MiddleLeft;
		state.rectTransform.offsetMin = new Vector2(TextLeft, 30);
		state.rectTransform.offsetMax = new Vector2(0, -6);
		Child(frame, "Bar back", TextLeft + BarWidth / 2, -12, new Vector2(BarWidth, BarHeight), HudFrame.Slate);
		bar = Child(frame, "Bar", TextLeft + BarWidth / 2, -12, new Vector2(0, BarHeight), Good);
		Child(frame, "Bar middle", TextLeft + BarWidth / 2, -12, new Vector2(MiddleWidth, BarHeight + 6), HudFrame.Ink);
		arrow = Child(frame, name + " trend", Width - 14 - ArrowSize / 2, 2, new Vector2(ArrowSize, ArrowSize), Color.white, PixelIcon.Level);
	}

	static Image Child(Image frame, string name, float x, float y, Vector2 size, Color color, Sprite sprite = null)
	{
		var image = HouseWidgets.Panel(frame.transform, name, 0, 0, size.x, size.y, color, sprite);
		image.rectTransform.anchorMin = image.rectTransform.anchorMax = new Vector2(0, .5f);
		image.rectTransform.anchoredPosition = new Vector2(x, y);
		return image;
	}

	internal Sprite Icon { set => icon.sprite = value; }

	/// <summary>The bar grows from the middle: to the left down to -1, to the right up to 1.</summary>
	internal void Show(string text, float share, TrendDirection trend)
	{
		share = Mathf.Clamp(share, -1, 1);
		if (state.text != text)
			state.text = text;
		bar.rectTransform.pivot = new Vector2(share < 0 ? 1 : 0, .5f);
		bar.rectTransform.sizeDelta = new Vector2(Mathf.Round(BarWidth / 2 * Mathf.Abs(share)), BarHeight);
		bar.color = share < -FairReach ? Poor : share < FairReach ? Fair : Good;
		arrow.sprite = trend switch
		{
			TrendDirection.Rising => PixelIcon.Up,
			TrendDirection.Falling => PixelIcon.Down,
			_ => PixelIcon.Level
		};
	}
}
