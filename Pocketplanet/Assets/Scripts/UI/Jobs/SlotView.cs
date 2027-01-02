using System;
using Citizens;
using Citizens.Jobs;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>One place in a work slot: a grey hole that somebody's portrait fills.</summary>
internal sealed class SlotView
{
	const float Pixel = 4;
	const float PersonHeight = 148;
	const float PersonWidth = 96;
	const float NameHeight = 27;
	const float MarkSize = 27;
	readonly Image frame;
	readonly Vector2 size;
	readonly SlotPlace place;
	RectTransform content;
	int drawn;

	public SlotView(Transform parent, SlotPlace place, Rect area, Action press)
	{
		this.place = place;
		size = area.size;
		frame = Frame(parent, $"{place.Shift} shift", area.center.x, area.center.y, size.x, size.y, SlotMarks.Hole, Pixel);
		Click(frame, () => press());
		Draw();
	}

	public void Choose(bool chosen) => frame.sprite = chosen ? SlotMarks.Chosen : SlotMarks.Hole;

	public void Disable(float opacity)
	{
		var group = frame.gameObject.AddComponent<CanvasGroup>();
		group.alpha = opacity;
		group.interactable = group.blocksRaycasts = false;
	}

	public void Refresh()
	{
		if (drawn != Signature())
			Draw();
	}

	int Signature() => HashCode.Combine(place.Person, place.IsKept, place.IsPresent, place.Post.Rule);

	void Draw()
	{
		drawn = Signature();
		if (content != null)
			UnityEngine.Object.Destroy(content.gameObject);
		content = OverlayFactory.CreateRect(frame.transform, "Content");
		if (place.Post.IsClosed)
			Mark(SlotMarks.Closed, Vector2.zero, 2 * MarkSize);
		else if (place.Person is { } person && person != null)
			DrawPerson(person);
		var corner = (size - Vector2.one * MarkSize) / 2;
		if (place.Shift == Shift.Next)
			Mark(SlotMarks.Clock, new Vector2(-corner.x, corner.y), MarkSize);
		else if (place.Post.Rule is SlotRule.First or SlotRule.Last)
			Mark(SlotMarks.Of(place.Post.Rule), new Vector2(-corner.x, corner.y), MarkSize);
		if (place.IsKept)
			Mark(SlotMarks.Keep, corner, MarkSize);
	}

	void DrawPerson(Citizen_Civilian person)
	{
		var figure = new CitizenPortrait(content, person, null).Root;
		figure.localScale = Vector3.one * Mathf.Min((size.y - NameHeight - 3 * Pixel) / PersonHeight, size.x / PersonWidth);
		figure.anchoredPosition = Vector2.up * (NameHeight - Pixel) / 2;
		figure.gameObject.AddComponent<CanvasGroup>().alpha = place.IsPresent ? 1 : .5f;
		ShowName(CharacterNames.Of(person.gameObject).Split(' ')[0]);
	}

	void ShowName(string name)
	{
		var plate = Panel(content, "Name", 0, Pixel + (NameHeight - size.y) / 2, size.x - 2 * Pixel, NameHeight, HudFrame.Ink);
		var text = Label(plate.transform, name, 22, Cream);
		text.rectTransform.offsetMin = new Vector2(3, 0);
		text.rectTransform.offsetMax = new Vector2(-3, 0);
		text.horizontalOverflow = HorizontalWrapMode.Wrap;
		text.resizeTextForBestFit = true;
		text.resizeTextMinSize = 10;
		text.resizeTextMaxSize = 22;
	}

	void Mark(Sprite sprite, Vector2 at, float width) =>
		Panel(content, "Mark", at.x, at.y, width, width, Color.white, sprite).preserveAspect = true;
}
