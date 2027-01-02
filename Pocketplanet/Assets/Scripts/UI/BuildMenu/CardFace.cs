using Buildings;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The front of a card: a symbol that says what it is, its picture beside it and its name below. Plots show their width in tiles.</summary>
internal sealed class CardFace
{
	const float Middle = -14f;
	const float NameHeight = -104f;
	const float NameWidth = 244f;
	const int NameSize = 30;
	const float SymbolSize = 110f;
	const float SymbolOnPlot = 88f;
	const float Side = 62f;
	const float TileSize = 24f;
	const float TileHeight = -60f;
	const float TileGap = 4f;
	static readonly Vector2 PictureBeside = new(112f, 112f);
	static readonly Vector2 PictureAlone = new(216f, 118f);

	readonly Transform card;
	readonly Image picture;

	public CardFace(Transform card, Image picture, GameObject prefab, string name)
	{
		this.card = card;
		this.picture = picture;
		var symbol = BuildingIcons.ForCard(prefab);
		var plot = prefab.GetComponent<Building>() is { } building && IsPlotted(building) ? PlotRules.SizeOf(building) : (PlotSize?)null;
		Place(picture.rectTransform, symbol == null ? PictureAlone : PictureBeside, new Vector2(symbol == null ? 0 : Side, Middle));
		picture.preserveAspect = true;
		if (symbol != null)
			Draw("Symbol", symbol, plot.HasValue ? SymbolOnPlot : SymbolSize, new Vector2(-Side, plot.HasValue ? Middle + 18f : Middle));
		if (plot is { } size)
			ShowWidth((int)size + 1);
		Write(name);
	}

	/// <summary>A card without anything to place: only its symbol and its name.</summary>
	public CardFace(Transform card, Image picture, Sprite symbol, string name)
	{
		this.card = card;
		this.picture = picture;
		picture.sprite = symbol;
		picture.preserveAspect = true;
		Place(picture.rectTransform, PictureAlone, new Vector2(0, Middle));
		Write(name);
	}

	public void Show(GameObject prefab) => picture.sprite = prefab.GetComponentInChildren<SpriteRenderer>().sprite;

	static bool IsPlotted(Building building) => building is Building_Normal_Residence or Building_Normal_Service_Store;

	void ShowWidth(int tiles)
	{
		for (int i = 0; i < tiles; i++)
		{
			var tile = Draw("Tile", null, TileSize, new Vector2(-Side + (i - (tiles - 1) / 2f) * (TileSize + TileGap), TileHeight));
			tile.color = HudFrame.Gold;
		}
	}

	Image Draw(string name, Sprite sprite, float size, Vector2 position)
	{
		var image = OverlayFactory.CreateImage(card, name, sprite, Vector2.one * size, Color.white);
		image.preserveAspect = true;
		image.raycastTarget = false;
		image.rectTransform.anchoredPosition = position;
		return image;
	}

	void Write(string name)
	{
		var label = OverlayFactory.CreateText(card, name, NameSize);
		label.color = HudFrame.Cream;
		label.resizeTextForBestFit = true;
		label.resizeTextMaxSize = NameSize;
		label.horizontalOverflow = HorizontalWrapMode.Wrap;
		label.verticalOverflow = VerticalWrapMode.Truncate;
		Place(label.rectTransform, new Vector2(NameWidth, 40f), new Vector2(0, NameHeight));
	}

	static void Place(RectTransform rect, Vector2 size, Vector2 position)
	{
		rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one / 2f;
		rect.sizeDelta = size;
		rect.anchoredPosition = position;
	}
}
