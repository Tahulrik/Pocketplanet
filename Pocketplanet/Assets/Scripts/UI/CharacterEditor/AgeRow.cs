using System;
using Citizens;
using UnityEngine;
using UnityEngine.UI;
using static BankWidgets;
using static HouseWidgets;

/// <summary>Shows the age and lets the player slide it up and down.</summary>
internal sealed class AgeRow
{
	const float Width = 860;
	readonly Text label;
	readonly Slider slider;

	public RectTransform Root { get; }

	public AgeRow(Transform parent, Action<int> change)
	{
		Root = Frame(parent, "Age", 0, 0, Width, 96, HudFrame.Dark).rectTransform;
		label = Label(Root, "", 36, Cream, 5);
		label.rectTransform.anchorMax = new Vector2(.22f, 1);
		slider = CreateSlider();
		slider.onValueChanged.AddListener(value =>
		{
			label.text = "Age " + value;
			change((int)value);
		});
		Step("−", -1, -198);
		Step("+", 1, 378);
	}

	public void Show(int age)
	{
		slider.SetValueWithoutNotify(age);
		label.text = "Age " + age;
	}

	void Step(string sign, int years, float x)
	{
		var button = Frame(Root, sign, x, 4, 72, 72, HudFrame.Selected, 4);
		Label(button.transform, sign, 48, Ink, 5);
		ClickButton(button, () => slider.value += years);
	}

	Slider CreateSlider()
	{
		var area = Panel(Root, "Slider", 90, 4, 440, 76, Color.clear);
		area.raycastTarget = true;
		Frame(area.transform, "Track", 0, 0, 440, 30, HudFrame.Light, 3);
		var travel = OverlayFactory.CreateRect(area.transform, "Travel");
		travel.sizeDelta = new Vector2(388, 0);
		var handle = Frame(travel, "Handle", 0, 0, 52, 72, HudFrame.Selected, 4);
		handle.raycastTarget = true;
		var made = area.gameObject.AddComponent<Slider>();
		made.handleRect = handle.rectTransform;
		made.targetGraphic = handle;
		made.wholeNumbers = true;
		made.minValue = AgeLook.Youngest;
		made.maxValue = AgeLook.Oldest;
		made.navigation = new Navigation { mode = Navigation.Mode.None };
		handle.rectTransform.sizeDelta = new Vector2(52, 72);
		return made;
	}
}
