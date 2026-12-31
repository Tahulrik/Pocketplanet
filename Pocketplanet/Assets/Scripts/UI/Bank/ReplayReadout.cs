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
		root = Panel(parent, "Day simulator", 0, 76, 900, 128, Paper).rectTransform;
		root.anchorMin = root.anchorMax = new Vector2(.5f, 0);
		Label(Panel(root, "Mock day", -340, 0, 206, 90, Paper).transform, "Mock day", 36, Ink);
		Step("Previous day", -183, -1);
		Step("Next day", 165, 1);
		var box = Panel(root, "Day number", -9, 0, 214, 96, Ink);
		box.raycastTarget = true;
		number = box.gameObject.AddComponent<InputField>();
		number.targetGraphic = box;
		number.textComponent = Label(box.transform, "", 42, Cream);
		number.contentType = InputField.ContentType.IntegerNumber;
		number.characterLimit = handler.DayCount.ToString().Length;
		var run = Panel(root, "Simulate day", 335, 0, 211, 96, Gold);
		Label(run.transform, "Simulate", 38, Ink);
		simulate = ClickButton(run, Run);
		number.onValueChanged.AddListener(value => simulate.interactable = ValidDay(value, out _));
		number.text = handler.DayNumber.ToString();
		root.gameObject.SetActive(false);
	}

	public void Show(bool visible) => root.gameObject.SetActive(visible);

	bool ValidDay(string value, out int day) =>
		int.TryParse(value, out day) && day >= 1 && day <= handler.DayCount;

	void Step(string title, float x, int direction)
	{
		var button = Panel(root, title, x, 0, 102, 96, Gold);
		Label(button.transform, direction < 0 ? "−" : "+", 54, Ink);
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
