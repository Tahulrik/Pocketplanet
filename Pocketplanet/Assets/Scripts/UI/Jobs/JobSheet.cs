using System;
using System.Collections.Generic;
using Citizens.Jobs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>Draws a card from the top down in the pop-up that rooms use as well, which becomes as high as needed.</summary>
internal sealed class JobSheet
{
	public const float Width = 600;
	public const int TilesPerPage = 4;
	const float Margin = 26;
	const float Gap = 10;
	const float ButtonHeight = 92;
	const float TileHeight = 214;
	const float NameHeight = 52;
	const float DetailHeight = 26;
	const float TileFoot = 20;
	const float PictureHeight = 112;
	const float CloseRoom = 84;
	const float HoleHeight = 112;
	const float WidestHole = 100;
	const float HoleGap = 4;
	const float RowName = 84;
	const float Unavailable = .4f;
	readonly HousePopup popup;
	RectTransform content;
	float end;

	static float Inner => Width - 2 * Margin;

	public JobSheet(HousePopup popup) => this.popup = popup;

	public void Begin(UnityAction back)
	{
		if (content != null)
			UnityEngine.Object.Destroy(content.gameObject);
		content = OverlayFactory.CreateRect(popup.Body, "Card");
		content.anchorMin = content.anchorMax = new Vector2(.5f, 1);
		end = Margin;
		if (back != null)
			AddButton("Back", "<", new Vector2(47 - Width / 2, -47), new Vector2(66, 66), false, back);
	}

	public void Finish() => popup.Fit(end + Margin - Gap + FramePixel);

	public void Heading(string words) => Write(words, 27, Teal, 34, CloseRoom);

	public void Title(string words) => Write(words, 40, Ink, 50, CloseRoom);

	public void Text(string words, int lines = 1) => Write(words, 27, Ink, 34 * lines + 6, 0);

	/// <summary>A row of buttons of the same width. One without a label stays empty.</summary>
	public void Buttons(params (string label, bool chosen, UnityAction press)[] buttons)
	{
		float width = (Inner - Gap * (buttons.Length - 1)) / buttons.Length;
		for (int i = 0; i < buttons.Length; i++)
			if (buttons[i].label != null)
				AddButton(buttons[i].label, buttons[i].label, new Vector2(ColumnOf(i, width), -end - ButtonHeight / 2), new Vector2(width, ButtonHeight),
				buttons[i].chosen, buttons[i].press);
		end += ButtonHeight + Gap;
	}

	/// <summary>A row of pictures to choose from, with arrows when there are more.</summary>
	public void Tiles(IReadOnlyList<JobTile> tiles, int page, Action<int> turnTo)
	{
		float width = (Inner - Gap * (TilesPerPage - 1)) / TilesPerPage;
		for (int i = 0; i < TilesPerPage && page * TilesPerPage + i < tiles.Count; i++)
			AddTile(tiles[page * TilesPerPage + i], new Vector2(ColumnOf(i, width), -end - TileHeight / 2), width);
		end += TileHeight + Gap;
		int pages = (tiles.Count + TilesPerPage - 1) / TilesPerPage;
		if (pages < 2)
			return;
		Fit(Label(content, $"{page + 1} / {pages}", 31, Ink), new Rect(0, -end - ButtonHeight / 2, Inner / 3, ButtonHeight), 18);
		Buttons(("<", false, () => turnTo((page + pages - 1) % pages)), (null, false, null), (">", false, () => turnTo((page + 1) % pages)));
	}

	/// <summary>Who works now and who comes next, one column for each work slot.</summary>
	public void Slots(IReadOnlyList<JobPost> posts, Predicate<SlotPlace> available, Action<SlotPlace> choose)
	{
		float width = Mathf.Min(WidestHole, (Inner - RowName) / posts.Count - HoleGap);
		float left = (RowName - posts.Count * (width + HoleGap) + HoleGap) / 2;
		foreach (var shift in new[] { Shift.Now, Shift.Next })
		{
			float middle = -end - HoleHeight / 2;
			Fit(Label(content, shift.ToString(), 27, Teal), new Rect(left - RowName / 2, middle, RowName - 2 * HoleGap, HoleHeight), 16);
			for (int i = 0; i < posts.Count; i++)
			{
				var place = new SlotPlace(posts[i], shift);
				var view = new SlotView(content, place, new Rect(left + i * (width + HoleGap), middle - HoleHeight / 2, width, HoleHeight), () => choose(place));
				if (!available(place))
					view.Disable(Unavailable);
			}
			end += HoleHeight + HoleGap;
		}
		end += Gap;
	}

	static float ColumnOf(int index, float width) => -Inner / 2 + width / 2 + index * (width + Gap);

	void AddTile(JobTile tile, Vector2 at, float width)
	{
		var frame = Frame(content, tile.Name, at.x, at.y, width, TileHeight, tile.Choose == null ? HudFrame.Disabled : HudFrame.Light, 4);
		if (tile.Choose != null)
			Click(frame, tile.Choose);
		float middle = (TileHeight - PictureHeight) / 2 - 8;
		if (tile.Picture != null)
			Panel(frame.transform, "Picture", 0, middle, width - 24, PictureHeight - 8, Color.white, tile.Picture).preserveAspect = true;
		if (tile.Person != null)
			Stand(new CitizenPortrait(frame.transform, tile.Person, null).Root, middle);
		Fit(Label(frame.transform, tile.Name, 24, Ink), new Rect(0, TileFoot + DetailHeight + NameHeight / 2 - TileHeight / 2, width - 16, NameHeight), 15);
		Fit(Label(frame.transform, tile.Detail, 20, HudFrame.Slate), new Rect(0, TileFoot + DetailHeight / 2 - TileHeight / 2, width - 16, DetailHeight), 13);
	}

	static void Stand(RectTransform portrait, float y)
	{
		portrait.anchoredPosition = Vector2.up * y;
		portrait.localScale = Vector3.one * (PictureHeight / portrait.rect.height);
	}

	void AddButton(string name, string label, Vector2 at, Vector2 size, bool chosen, UnityAction press)
	{
		var button = Frame(content, name, at.x, at.y, size.x, size.y, chosen ? HudFrame.Selected : press == null ? HudFrame.Disabled : HudFrame.Light, 5);
		Fit(Label(button.transform, label, label.Length == 1 ? 46 : 31, Ink), new Rect(0, 5, size.x - 20, size.y - 20), 18);
		if (press != null)
			Click(button, press);
	}

	void Write(string words, int size, Color color, float height, float side)
	{
		Fit(Label(content, words, size, color), new Rect(0, -end - height / 2, Inner - 2 * side, height), 16);
		end += height + Gap / 2;
	}

	static void Fit(Text text, Rect area, int smallest)
	{
		var rect = text.rectTransform;
		rect.anchorMin = rect.anchorMax = Vector2.one * .5f;
		rect.sizeDelta = area.size;
		rect.anchoredPosition = area.position;
		text.horizontalOverflow = HorizontalWrapMode.Wrap;
		text.verticalOverflow = VerticalWrapMode.Truncate;
		text.resizeTextForBestFit = true;
		text.resizeTextMinSize = smallest;
		text.resizeTextMaxSize = text.fontSize;
	}
}

/// <summary>Something to choose. Without an action it is grey.</summary>
internal sealed class JobTile
{
	public string Name;
	public string Detail;
	public Sprite Picture;
	public Citizens.CitizenBehaviour Person;
	public UnityAction Choose;
}
