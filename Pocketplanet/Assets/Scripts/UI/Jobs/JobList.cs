using System;
using System.Collections.Generic;
using Citizens;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>A list of rows that scrolls with a finger. Its texts stay up to date while the rows stay where they are.</summary>
internal sealed class JobList
{
	const float Gap = 12;
	const float PersonHeight = 132;
	const float ButtonHeight = 88;
	const float ButtonWidth = 152;
	const float PictureWidth = 110;
	const float Pixel = 5;
	const int TitleSize = 34;
	const int DetailSize = 27;
	readonly RectTransform viewport;
	readonly RectTransform content;
	readonly ScrollRect scroll;
	readonly List<(RectTransform row, Text text, Func<string> words)> live = new();
	readonly List<(RectTransform row, CitizenBehaviour person)> undrawn = new();
	float end;

	float Width => content.rect.width;

	public JobList(Transform parent)
	{
		var window = Panel(parent, "List", 0, 0, 0, 0, Color.clear);
		window.raycastTarget = true;
		viewport = window.rectTransform;
		viewport.gameObject.AddComponent<RectMask2D>();
		content = OverlayFactory.CreateRect(viewport, "Rows");
		content.anchorMin = new Vector2(0, 1);
		content.anchorMax = content.pivot = Vector2.one;
		content.offsetMin = content.offsetMax = Vector2.zero;
		scroll = viewport.gameObject.AddComponent<ScrollRect>();
		scroll.viewport = viewport;
		scroll.content = content;
		scroll.horizontal = false;
		scroll.scrollSensitivity = 40;
	}

	public void Place(Vector2 centre, Vector2 size)
	{
		viewport.anchoredPosition = centre;
		viewport.sizeDelta = size;
	}

	public void Clear()
	{
		foreach (Transform row in content)
			UnityEngine.Object.Destroy(row.gameObject);
		live.Clear();
		undrawn.Clear();
		end = 0;
	}

	public void Finish(bool toTop)
	{
		content.sizeDelta = new Vector2(0, end);
		scroll.velocity = Vector2.zero;
		float reach = Mathf.Max(0, end - viewport.rect.height);
		content.anchoredPosition = Vector2.up * (toTop ? 0 : Mathf.Clamp(content.anchoredPosition.y, 0, reach));
	}

	public void RefreshTexts()
	{
		foreach (var (row, text, words) in live)
			if (IsVisible(row))
				text.text = words();
	}

	bool IsVisible(RectTransform row)
	{
		float top = -content.anchoredPosition.y;
		float y = row.anchoredPosition.y;
		return y - PersonHeight <= top && y + PersonHeight >= top - viewport.rect.height;
	}

	// A city has a hundred citizens of many layers each, and only a few fit on the screen.
	public void DrawVisible()
	{
		for (int i = undrawn.Count - 1; i >= 0; i--)
		{
			var (row, person) = undrawn[i];
			if (!IsVisible(row))
				continue;
			undrawn.RemoveAt(i);
			if (person == null)
				continue;
			var portrait = new CitizenPortrait(row, person, null).Root;
			portrait.localScale = Vector3.one * .78f;
			portrait.anchoredPosition = new Vector2(PictureWidth / 2 + 8 - Width / 2, 4);
		}
	}

	public void AddHeading(string title, params (string label, bool chosen, UnityAction choose)[] choices)
	{
		if (end > 0)
			end += Gap;
		var row = AddRow("Heading", ButtonHeight, null);
		Write(row, title, 38, Cream, 12, choices.Length * (ButtonWidth + 8), 0);
		for (int i = 0; i < choices.Length; i++)
			AddButton(row, choices.Length - 1 - i, choices[i].label, choices[i].chosen ? HudFrame.Selected : HudFrame.Light, choices[i].choose);
	}

	public void AddNote(string words) => Write(AddRow("Note", 44, null), words, DetailSize, Cream, 12, 12, 0);

	public void AddWorker(CitizenBehaviour person, string name, Func<string> status, bool kept, UnityAction keep, UnityAction move)
	{
		var row = AddRow(name, PersonHeight, HudFrame.Light);
		undrawn.Add((row, person));
		Describe(row, name, status, 2 * (ButtonWidth + 8) + 14);
		AddButton(row, 1, kept ? "Kept" : "Keep", kept ? HudFrame.Selected : HudFrame.Light, keep, 14);
		AddButton(row, 0, "Move", HudFrame.Light, move, 14);
	}

	/// <summary>A row that can be chosen as a whole. Without an action it is grey.</summary>
	public void AddChoice(CitizenBehaviour person, string name, Func<string> status, UnityAction choose)
	{
		var row = AddChoiceRow(name, PersonHeight, choose);
		undrawn.Add((row, person));
		Describe(row, name, status, 20);
	}

	public void AddChoice(Sprite picture, string name, Func<string> status, UnityAction choose)
	{
		var row = AddChoiceRow(name, PersonHeight, choose);
		var image = Panel(row, "Picture", PictureWidth / 2 + 16 - Width / 2, 4, PictureWidth, PersonHeight - 36, Color.white, picture);
		image.preserveAspect = true;
		image.enabled = picture != null;
		Describe(row, name, status, 20);
	}

	public void AddButtonRow(string label, UnityAction press)
	{
		var row = AddChoiceRow(label, ButtonHeight, press);
		Label(row, label, TitleSize, Ink, 5);
	}

	RectTransform AddChoiceRow(string name, float height, UnityAction choose)
	{
		var row = AddRow(name, height, choose == null ? HudFrame.Disabled : HudFrame.Light);
		if (choose != null)
			BankWidgets.ClickButton(row.GetComponent<Image>(), choose);
		return row;
	}

	RectTransform AddRow(string name, float height, Sprite frame)
	{
		var image = Panel(content, name, 0, 0, 0, height, Color.clear);
		if (frame != null)
			HudFrame.Apply(image, frame, Pixel);
		var row = image.rectTransform;
		row.anchorMin = new Vector2(0, 1);
		row.anchorMax = Vector2.one;
		row.sizeDelta = new Vector2(0, height);
		row.anchoredPosition = new Vector2(0, -end - height / 2);
		end += height + Gap;
		return row;
	}

	void Describe(RectTransform row, string name, Func<string> status, float right)
	{
		Write(row, name, TitleSize, Ink, PictureWidth + 24, right, 27);
		live.Add((row, Write(row, status(), DetailSize, HudFrame.Slate, PictureWidth + 24, right, -19), status));
	}

	static Text Write(Transform row, string words, int size, Color color, float left, float right, float y)
	{
		var text = Label(row, words, size, color);
		text.alignment = TextAnchor.MiddleLeft;
		text.rectTransform.anchorMin = new Vector2(0, .5f);
		text.rectTransform.anchorMax = new Vector2(1, .5f);
		text.rectTransform.offsetMin = new Vector2(left, y - 24);
		text.rectTransform.offsetMax = new Vector2(-right, y + 24);
		text.horizontalOverflow = HorizontalWrapMode.Wrap;
		text.resizeTextForBestFit = true;
		text.resizeTextMinSize = 18;
		text.resizeTextMaxSize = size;
		return text;
	}

	static void AddButton(RectTransform row, int fromRight, string label, Sprite frame, UnityAction press, float inset = 0)
	{
		var button = Frame(row, label, 0, 0, ButtonWidth, ButtonHeight, press == null ? HudFrame.Disabled : frame, Pixel);
		button.rectTransform.anchorMin = button.rectTransform.anchorMax = new Vector2(1, .5f);
		button.rectTransform.anchoredPosition = new Vector2(-inset - ButtonWidth / 2 - fromRight * (ButtonWidth + 8), 2);
		Label(button.transform, label, 30, Ink, 4);
		if (press != null)
			BankWidgets.ClickButton(button, press);
	}
}
