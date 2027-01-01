#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.UI;
using static BankWidgets;
using static HouseWidgets;

internal sealed class ReplayReadout
{
	readonly BankEventHandler handler;
	readonly RectTransform root;
	readonly InputField number;
	readonly Button simulate;
	readonly System.Action close;

	public ReplayReadout(Transform parent, BankEventHandler source, System.Action dismiss)
	{
		handler = source;
		close = dismiss;
		root = Frame(parent, "Day simulator", 0, 76, 900, 128, HudFrame.Light).rectTransform;
		root.anchorMin = root.anchorMax = new Vector2(.5f, 0);
		Label(Panel(root, "Mock day", -340, 0, 206, 90, Color.clear).transform, "Mock day", 36, Ink);
		Step("Previous day", -183, -1);
		Step("Next day", 165, 1);
		var box = Frame(root, "Day number", -9, 3, 214, 90, HudFrame.Dark);
		box.raycastTarget = true;
		number = box.gameObject.AddComponent<InputField>();
		number.targetGraphic = box;
		number.textComponent = Label(box.transform, "", 42, Cream, 5);
		number.contentType = InputField.ContentType.IntegerNumber;
		number.characterLimit = handler.DayCount.ToString().Length;
		var run = Frame(root, "Simulate day", 332, 3, 200, 90, HudFrame.Selected);
		Label(run.transform, "Simulate", 38, Ink, 5);
		simulate = ClickButton(run, Run);
		number.onValueChanged.AddListener(value => Enable(simulate, ValidDay(value, out _)));
		number.text = handler.DayNumber.ToString();
		root.gameObject.SetActive(false);
	}

	public void Show(bool visible) => root.gameObject.SetActive(visible);

	bool ValidDay(string value, out int day) =>
		int.TryParse(value, out day) && day >= 1 && day <= handler.DayCount;

	void Step(string title, float x, int direction)
	{
		var button = Frame(root, title, x, 3, 102, 90, HudFrame.Selected);
		Label(button.transform, direction < 0 ? "−" : "+", 54, Ink, 5);
		ClickButton(button, () =>
		{
			if (!ValidDay(number.text, out int day))
				day = handler.DayNumber;
			number.text = ((day - 1 + direction + handler.DayCount) % handler.DayCount + 1).ToString();
		});
	}

	void Run()
	{
		if (ValidDay(number.text, out int day) && handler.SimulateDay(day))
			close();
	}
}
#endif
