using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>The frame around the lists about work: title, back, close, and a question on top when a choice is risky.</summary>
internal sealed class JobSheet
{
	const float Margin = 34;
	const float HeaderHeight = 138;
	readonly RectTransform frame;
	readonly RectTransform header;
	readonly RectTransform back;
	readonly RectTransform exit;
	readonly RectTransform question;
	readonly Text title;
	readonly Text words;
	UnityAction agreed;

	public JobList List { get; }
	public bool IsAsking => question.gameObject.activeSelf;

	public JobSheet(Transform canvas, UnityAction goBack, UnityAction close)
	{
		var shade = Panel(canvas, "Shade", 0, 0, 0, 0, new Color32(11, 20, 45, 170));
		Stretch(shade.rectTransform);
		BankWidgets.ClickButton(shade, close);
		var sheet = Frame(canvas, "Work", 0, 0, 0, 0, HudFrame.Dark);
		sheet.raycastTarget = true;
		frame = sheet.rectTransform;
		header = OverlayFactory.CreateRect(frame, "Header");
		title = Label(header, "", 46, Cream);
		title.horizontalOverflow = HorizontalWrapMode.Wrap;
		title.resizeTextForBestFit = true;
		title.resizeTextMinSize = 24;
		title.resizeTextMaxSize = 46;
		back = Button(frame, "Back", "<", 94, 94, goBack);
		exit = Button(frame, "Close", "×", 94, 94, close);
		List = new JobList(frame);
		question = CreateQuestion(out words);
	}

	public void Layout(Rect area)
	{
		var size = area.width > area.height * 1.2f ? new Vector2(1320, 1000) : new Vector2(960, 1500);
		frame.sizeDelta = size;
		frame.localScale = Vector3.one * Mathf.Min(area.width / (size.x + 60), area.height / (size.y + 60));
		frame.position = area.center;
		float top = size.y / 2 - HeaderHeight / 2;
		header.sizeDelta = new Vector2(size.x - 270, 94);
		header.anchoredPosition = Vector2.up * top;
		back.anchoredPosition = new Vector2(78 - size.x / 2, top);
		exit.anchoredPosition = new Vector2(size.x / 2 - 78, top);
		List.Place(Vector2.down * (HeaderHeight - Margin) / 2, new Vector2(size.x - 2 * Margin, size.y - HeaderHeight - Margin));
	}

	public void Show(string heading, bool canGoBack)
	{
		title.text = heading;
		back.gameObject.SetActive(canGoBack);
		Dismiss();
	}

	public void Ask(string text, UnityAction yes)
	{
		words.text = text;
		agreed = yes;
		question.gameObject.SetActive(true);
		question.SetAsLastSibling();
	}

	public void Dismiss()
	{
		question.gameObject.SetActive(false);
		agreed = null;
	}

	void Agree()
	{
		var action = agreed;
		Dismiss();
		action?.Invoke();
	}

	RectTransform CreateQuestion(out Text text)
	{
		var cover = Panel(frame, "Question", 0, 0, 0, 0, new Color32(11, 20, 45, 190));
		cover.raycastTarget = true;
		Stretch(cover.rectTransform);
		var paper = Frame(cover.transform, "Paper", 0, 0, 840, 440, HudFrame.Light).transform;
		text = Label(paper, "", 36, Ink);
		text.horizontalOverflow = HorizontalWrapMode.Wrap;
		text.rectTransform.offsetMin = new Vector2(50, 150);
		text.rectTransform.offsetMax = new Vector2(-50, -30);
		Button(paper, "Cancel", "Cancel", 350, 100, Dismiss).anchoredPosition = new Vector2(-190, -132);
		Button(paper, "Do it anyway", "Do it anyway", 350, 100, Agree).anchoredPosition = new Vector2(190, -132);
		cover.gameObject.SetActive(false);
		return cover.rectTransform;
	}

	static RectTransform Button(Transform parent, string name, string label, float width, float height, UnityAction press)
	{
		var button = Frame(parent, name, 0, 0, width, height, HudFrame.Selected);
		Label(button.transform, label, label.Length == 1 ? 60 : 36, Ink, 5);
		BankWidgets.ClickButton(button, press);
		return button.rectTransform;
	}

	static void Stretch(RectTransform rect)
	{
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = Vector2.one;
		rect.offsetMin = rect.offsetMax = Vector2.zero;
	}
}
