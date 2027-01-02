using System;
using System.Collections.Generic;
using Citizens;
using UnityEngine;
using UnityEngine.UI;
using static BankWidgets;
using static HouseWidgets;

/// <summary>Tabs, the slots of the open tab, the pieces that fit in the open slot, and its colors.</summary>
internal sealed class WardrobePanel
{
	const float Inset = 24;
	const float TabHeight = 92;
	const float SlotHeight = 76;
	const float NoteHeight = 66;
	const float SwatchRoom = 100;
	const float TileStep = PieceTile.Size + 10;
	const string ClothesTab = "Clothes";

	readonly Citizen person;
	readonly CitizenStyle style;
	readonly CharacterWardrobe wardrobe;
	readonly Action changed;
	readonly RectTransform root;
	readonly List<Image> tabs = new();
	readonly List<Image> slots = new();
	readonly List<PieceTile> tiles = new();
	readonly SwatchRow swatches;
	readonly RectTransform list;
	readonly RectTransform content;
	readonly ScrollRect scroll;
	readonly Image note;
	readonly Text noteText;
	WardrobeTab tab;
	WardrobeSlot slot;
	Vector2 size;

	public WardrobePanel(Transform parent, Citizen person, CharacterWardrobe wardrobe, Action changed, Action dressLikeHome)
	{
		this.person = person;
		this.wardrobe = wardrobe;
		this.changed = changed;
		style = CitizenStyle.Of(person);
		var frame = Frame(parent, "Wardrobe", 0, 0, 0, 0, HudFrame.Dark);
		frame.raycastTarget = true;
		root = frame.rectTransform;
		foreach (var choice in wardrobe.Tabs)
			tabs.Add(Chip(choice.Title, 38, () => Open(choice)));
		note = Frame(root, "Dress like home", 0, 0, 0, NoteHeight, HudFrame.Light, 4);
		noteText = Label(note.transform, "", 28, Ink, 3);
		ClickButton(note, () => dressLikeHome());
		list = Panel(root, "Pieces", 0, 0, 0, 0, Color.clear).rectTransform;
		list.GetComponent<Image>().raycastTarget = true;
		list.gameObject.AddComponent<RectMask2D>();
		content = OverlayFactory.CreateRect(list, "Content");
		content.anchorMin = content.anchorMax = content.pivot = new Vector2(.5f, 1);
		scroll = list.gameObject.AddComponent<ScrollRect>();
		scroll.content = content;
		scroll.viewport = list;
		scroll.horizontal = false;
		scroll.scrollSensitivity = 40;
		swatches = new SwatchRow(root, changed);
		tab = wardrobe.Tabs[0];
		slot = tab.Slots[0];
	}

	Image Chip(string title, int fontSize, Action press)
	{
		var chip = Frame(root, title, 0, 0, 0, 0, HudFrame.Dark);
		Label(chip.transform, title, fontSize, Cream, 4);
		ClickButton(chip, () => press());
		return chip;
	}

	static void Light(Image chip, bool active)
	{
		chip.sprite = active ? HudFrame.Selected : HudFrame.Dark;
		chip.GetComponentInChildren<Text>().color = active ? Ink : Cream;
	}

	public void Layout(Vector2 position, Vector2 area)
	{
		size = area;
		root.anchoredPosition = position;
		root.sizeDelta = area;
		Spread(tabs, area.y / 2 - Inset - TabHeight / 2, TabHeight);
		Open(tab, slot);
	}

	void Spread(List<Image> chips, float y, float height)
	{
		float step = (size.x - 2 * Inset + 8) / chips.Count;
		for (int i = 0; i < chips.Count; i++)
		{
			chips[i].rectTransform.sizeDelta = new Vector2(step - 8, height);
			chips[i].rectTransform.anchoredPosition = new Vector2(step * (i + .5f) - 4 + Inset - size.x / 2, y);
		}
	}

	void Open(WardrobeTab choice) => Open(choice, choice.Slots[0]);

	void Open(WardrobeTab choice, WardrobeSlot part)
	{
		tab = choice;
		slot = part;
		for (int i = 0; i < tabs.Count; i++)
			Light(tabs[i], wardrobe.Tabs[i] == tab);
		ShowSlots();
		ShowPieces();
		Refresh();
	}

	void ShowSlots()
	{
		foreach (var chip in slots)
			UnityEngine.Object.Destroy(chip.gameObject);
		slots.Clear();
		foreach (var part in tab.Slots)
			slots.Add(Chip(part.Title, 30, () => Open(tab, part)));
		for (int i = 0; i < slots.Count; i++)
			Light(slots[i], tab.Slots[i] == slot);
		Spread(slots, size.y / 2 - Inset - TabHeight - 10 - SlotHeight / 2, SlotHeight);
	}

	void ShowPieces()
	{
		foreach (var tile in tiles)
			UnityEngine.Object.Destroy(tile.Root.gameObject);
		tiles.Clear();
		float top = size.y / 2 - Inset - TabHeight - SlotHeight - 24;
		bool hasNote = tab.Title == ClothesTab;
		note.gameObject.SetActive(hasNote);
		note.rectTransform.sizeDelta = new Vector2(size.x - 2 * Inset, NoteHeight);
		note.rectTransform.anchoredPosition = Vector2.up * (top - NoteHeight / 2);
		if (hasNote)
			top -= NoteHeight + 12;
		float bottom = Inset + 8 - size.y / 2 + (slot.Colours.Count > 0 ? SwatchRoom : 0);
		list.sizeDelta = new Vector2(size.x - 2 * Inset, top - bottom);
		list.anchoredPosition = Vector2.up * ((top + bottom) / 2);
		int columns = Mathf.Max(1, Mathf.FloorToInt((list.sizeDelta.x + 10) / TileStep));
		for (int i = 0; i < slot.Pieces.Count; i++)
			Add(slot.Pieces[i], i % columns - (columns - 1) / 2f, i / columns);
		content.sizeDelta = new Vector2(list.sizeDelta.x, Mathf.Ceil(slot.Pieces.Count / (float)columns) * TileStep);
		content.anchoredPosition = Vector2.zero;
		scroll.velocity = Vector2.zero;
		swatches.Show(slot, size.x - 2 * Inset, Inset + 8 - size.y / 2 + SwatchRoom / 2 - 6);
	}

	void Add(Piece piece, float column, int row)
	{
		var tile = new PieceTile(content, slot, piece, person, () =>
		{
			slot.Wear(piece);
			changed();
		});
		tile.Root.anchorMin = tile.Root.anchorMax = new Vector2(.5f, 1);
		tile.Root.anchoredPosition = new Vector2(column * TileStep, -(row + .5f) * TileStep);
		tiles.Add(tile);
	}

	public void Refresh()
	{
		foreach (var tile in tiles)
			tile.Refresh(person);
		swatches.Refresh();
		note.sprite = style.HasChosenClothes ? HudFrame.Selected : HudFrame.Dark;
		noteText.color = style.HasChosenClothes ? Ink : Cream;
		noteText.text = style.HasChosenClothes ? "Your pick · tap to dress like their home again" : "Dresses like their home until you pick something";
	}
}
