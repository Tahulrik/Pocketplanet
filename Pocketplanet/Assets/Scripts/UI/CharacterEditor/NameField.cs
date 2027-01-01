using System;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>The name, which the player can tap and type over.</summary>
internal sealed class NameField
{
	const int Longest = 28;
	readonly InputField field;
	readonly Action<string> rename;
	string shown;

	public RectTransform Root { get; }
	public bool IsTyping => field.isFocused;

	public NameField(Transform parent, Action<string> rename)
	{
		this.rename = rename;
		var frame = Frame(parent, "Name", 0, 0, 540, 90, HudFrame.Dark);
		frame.raycastTarget = true;
		Root = frame.rectTransform;
		var text = Label(Root, "", 38, Cream);
		text.supportRichText = false;
		text.rectTransform.offsetMin = new Vector2(24, 12);
		text.rectTransform.offsetMax = new Vector2(-82, -2);
		text.resizeTextForBestFit = true;
		text.resizeTextMinSize = 20;
		text.resizeTextMaxSize = 38;
		text.horizontalOverflow = HorizontalWrapMode.Wrap;
		Panel(Root, "Pencil", 224, 4, 46, 46, Color.white, ActionIcons.Edit);
		field = frame.gameObject.AddComponent<InputField>();
		field.textComponent = text;
		field.lineType = InputField.LineType.SingleLine;
		field.characterLimit = Longest;
		field.transition = Selectable.Transition.None;
		field.navigation = new Navigation { mode = Navigation.Mode.None };
		field.customCaretColor = true;
		field.caretColor = Gold;
		field.caretWidth = 3;
		field.onEndEdit.AddListener(_ => Commit());
	}

	public void Show(string name)
	{
		field.SetTextWithoutNotify(name);
		shown = field.text;
	}

	/// <summary>Passes on what was typed. A name nobody touched stays as it is, even one too long for the field.</summary>
	public void Commit()
	{
		if (field.text != shown)
			rename(field.text);
	}
}
