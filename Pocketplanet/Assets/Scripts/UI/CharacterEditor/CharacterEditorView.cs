using System;
using Citizens;
using UnityEngine;
using UnityEngine.UI;
using static BankWidgets;
using static HouseWidgets;

/// <summary>Lays out the edit screen: the person on the left or on top, what can be changed about them next to it.</summary>
internal sealed class CharacterEditorView
{
	const float Margin = 22;
	const float HeaderHeight = 118;
	const float FigureHeight = 152;

	readonly Citizen person;
	readonly CitizenStyle style;
	readonly RectTransform root;
	readonly CharacterStage stage;
	readonly CharacterFigure figure;
	readonly NameField name;
	readonly AgeRow age;
	readonly RectTransform undo;
	readonly RectTransform done;
	readonly WardrobePanel panel;

	public bool IsTyping => name.IsTyping;
	public void CommitName() => name.Commit();

	public CharacterEditorView(Transform canvas, Citizen person, CharacterWardrobe wardrobe, Action changed, Action<string> rename,
		Action restore, Action close, Action dressLikeHome)
	{
		this.person = person;
		style = CitizenStyle.Of(person);
		root = OverlayFactory.CreateRect(canvas, "Edit screen");
		stage = new CharacterStage(canvas, root);
		figure = new CharacterFigure(root, person);
		name = new NameField(root, rename);
		age = new AgeRow(root, years =>
		{
			style.Age = years;
			changed();
		});
		undo = HeaderButton("Undo all", HudFrame.Light, restore);
		done = HeaderButton("Done", HudFrame.Selected, close);
		panel = new WardrobePanel(root, person, wardrobe, changed, dressLikeHome);
	}

	RectTransform HeaderButton(string title, Sprite frame, Action press)
	{
		var button = Frame(root, title, 0, 0, 226, 90, frame);
		Label(button.transform, title, 36, Ink, 5);
		ClickButton(button, () => press());
		return button.rectTransform;
	}

	public void Layout(Rect area)
	{
		bool wide = area.width > area.height * 1.1f;
		float scale = wide ? Mathf.Min(area.width / 1860, area.height / 1060) : Mathf.Min(area.width / 1080, area.height / 1640);
		root.localScale = Vector3.one * scale;
		root.position = area.center;
		var size = area.size / scale;
		float top = size.y / 2, side = size.x / 2;
		undo.anchoredPosition = new Vector2(Margin + 113 - side, top - 66);
		done.anchoredPosition = new Vector2(side - Margin - 113, top - 66);
		name.Root.anchoredPosition = new Vector2(0, top - 66);
		var panelSize = wide ? new Vector2(Mathf.Min(1040, size.x * .55f), size.y - HeaderHeight - 2 * Margin) : new Vector2(size.x - 2 * Margin, size.y * .47f);
		panel.Layout(new Vector2(side - Margin - panelSize.x / 2, Margin - top + panelSize.y / 2), panelSize);
		float left = -side, right = wide ? side - 2 * Margin - panelSize.x : side;
		float bottom = wide ? Margin - top : 2 * Margin - top + panelSize.y;
		PlacePerson(Rect.MinMaxRect(left, bottom, right, top - HeaderHeight));
	}

	void PlacePerson(Rect room)
	{
		float middle = room.center.x;
		age.Root.localScale = Vector3.one * Mathf.Min(1, (room.width - 2 * Margin) / age.Root.sizeDelta.x);
		age.Root.anchoredPosition = new Vector2(middle, room.yMin + 54);
		float floor = room.yMin + 150;
		float scale = Mathf.Min((room.yMax - floor - 20) / FigureHeight, room.width * .6f / 92);
		figure.Root.localScale = Vector3.one * scale;
		figure.Root.anchoredPosition = new Vector2(middle, floor + FigureHeight * scale / 2);
		stage.Place(new Vector2(middle, floor), Mathf.Max(room.width * 1.2f, 1100));
	}

	public void Refresh()
	{
		figure.Draw();
		if (!name.IsTyping)
			name.Show(CharacterNames.Ordinary(person.gameObject));
		age.Show(style.Age);
		panel.Refresh();
	}

	public void Animate() => figure.Blink();
}
