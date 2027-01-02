using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static BankWidgets;
using static HouseWidgets;

internal sealed class BankEventStrip
{
	readonly BankEventHandler bank;
	readonly RectTransform root;
	readonly Text source, score;
	readonly Image logout;

	internal BankEventStrip(Transform parent, BankEventHandler bank, UnityAction logOut)
	{
		this.bank = bank;
		root = OverlayFactory.CreateRect(parent, "Daily events");
		root.sizeDelta = new Vector2(900, 118);
		root.anchorMin = root.anchorMax = new Vector2(.5f, 0);
		source = Label(root, "", 34, Gold, 24);
		score = Label(root, "", 32, Cream, -22);
		logout = Frame(root, "Log out", 314, 0, 230, 98, HudFrame.Selected);
		Label(logout.transform, "Log out", 36, Ink, 5);
		ClickButton(logout, logOut);
	}

	internal float Layout(float bottom, Text accountTitle)
	{
		bool visible = bank != null && bank.Current != null && !bank.Simulating;
		root.gameObject.SetActive(visible);
		accountTitle.text = visible && !bank.Events.LoggedIn ? "Log in to mock bank" : "Personal";
		if (!visible)
			return 0;
		root.anchoredPosition = Vector2.up * (bottom + 68);
		var day = bank.Events;
		logout.gameObject.SetActive(day.LoggedIn);
		float x = day.LoggedIn ? -120 : 0;
		source.rectTransform.anchoredPosition = new Vector2(x, 24);
		score.rectTransform.anchoredPosition = new Vector2(x, -22);
		source.text = day.LoggedIn ? $"Mock savings  {Kroner(bank.Current.Remaining)}" : "Random events";
		score.text = $"{day.Mood} day   •   Score left  +{day.PositiveLeft} / −{day.NegativeLeft}";
		return 128;
	}
}
