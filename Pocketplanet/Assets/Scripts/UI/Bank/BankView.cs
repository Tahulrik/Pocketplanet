using System;
using static BankWidgets;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class BankView
{
	readonly RectTransform frame, header, cityTab, accountTab, details;
	readonly Image city, account, branch, exit;
	readonly Text heading, note, forecast, empty;
	readonly BankEventStrip events;
	readonly Text accountTitle;
	readonly BankChart chart;
	bool showSimulator;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
	readonly ReplayReadout simulator;
#endif
	readonly Text[] labels = new Text[3], amounts = new Text[3];

	public BankView(Transform canvas, Sprite sprite, BankEventHandler handler, UnityAction close, UnityAction showCity,
		UnityAction showAccount, UnityAction logOut, UnityAction older, UnityAction newer)
	{
		var shade = Panel(canvas, "Shade", 0, 0, 0, 0, new Color32(11, 20, 45, 170));
		shade.rectTransform.anchorMin = Vector2.zero;
		shade.rectTransform.anchorMax = Vector2.one;
		ClickButton(shade, close);
		frame = OverlayFactory.CreateRect(canvas, "Statement");
		var backdrop = Frame(frame, "Backdrop", 0, 0, 0, 0, HudFrame.Dark);
		backdrop.raycastTarget = true;
		backdrop.rectTransform.anchorMin = Vector2.zero;
		backdrop.rectTransform.anchorMax = Vector2.one;
		backdrop.rectTransform.offsetMin = new Vector2(-12, -24);
		backdrop.rectTransform.offsetMax = new Vector2(12, 12);
		header = OverlayFactory.CreateRect(frame, "Header");
		branch = Panel(header, "Branch", 0, 0, 110, 110, Color.white, sprite);
		branch.preserveAspect = true;
		Label(header, "Planet Bank", 52, Cream);
		exit = Frame(header, "Close bank", 0, 0, 94, 94, HudFrame.Selected);
		Label(exit.transform, "×", 64, Ink, 6);
		ClickButton(exit, close);

		city = Frame(frame, "City tab", 0, 0, 0, 96, HudFrame.Selected);
		account = Frame(frame, "Account tab", 0, 0, 0, 96, HudFrame.Dark);
		cityTab = city.rectTransform;
		accountTab = account.rectTransform;
		Label(cityTab, "My city", 39, Ink, 5);
		accountTitle = Label(accountTab, "Personal", 37, Ink, 5);
		ClickButton(city, showCity);
		ClickButton(account, showAccount);

		chart = new BankChart(frame, older, newer);
		details = Frame(frame, "Breakdown", 0, 0, 900, 530, HudFrame.Light).rectTransform;
		heading = Field(details, -404, 199, 36, Ink, TextAnchor.MiddleLeft);
		for (int i = 0; i < 3; i++)
		{
			float y = 110 - 80 * i;
			Panel(details, "Rule", 0, y + 42, 812, 3, new Color32(225, 214, 187, 255));
			labels[i] = Field(details, -404, y, 34, Slate, TextAnchor.MiddleLeft);
			amounts[i] = Field(details, 404, y, 37, Ink, TextAnchor.MiddleRight);
		}
		var status = Frame(details, "Summary", 0, 0, 0, 0, HudFrame.Dark).rectTransform;
		status.anchorMin = new Vector2(.5f, 0);
		status.offsetMin = new Vector2(-432, 24);
		status.offsetMax = new Vector2(432, -96);
		note = Label(status, "", 31, Gold, 35);
		forecast = Label(status, "", 35, Cream, -20);
		forecast.resizeTextForBestFit = true;
		forecast.resizeTextMinSize = 21;
		forecast.resizeTextMaxSize = 35;
		forecast.horizontalOverflow = HorizontalWrapMode.Wrap;
		forecast.rectTransform.sizeDelta = new Vector2(-60, -74);
		empty = Label(frame, "No mock transactions available", 38, Cream, -100);
		events = new BankEventStrip(frame, handler, logOut);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
		if (handler != null && handler.DayCount > 0)
			simulator = new ReplayReadout(frame, handler, close.Invoke);
#endif
	}

	public void Layout(Rect area)
	{
		bool wide = area.width > area.height * 1.25f;
		float width = wide ? 1828 : 924;
		float simulatorHeight = showSimulator ? 148 : 0;
		float extra = simulatorHeight + events.Layout(simulatorHeight, accountTitle);
		float height = (wide ? 806 : 1336) + extra;
		frame.sizeDelta = new Vector2(width, height);
		frame.localScale = Vector3.one * Mathf.Min(area.width / (width + 60), area.height / (height + 60));
		frame.position = area.center;
		header.anchoredPosition = Vector2.up * (height / 2 - 64);
		branch.rectTransform.anchoredPosition = Vector2.left * (width / 2 - 84);
		exit.rectTransform.anchoredPosition = Vector2.right * (width / 2 - 78);
		float half = (width - 32) / 2;
		cityTab.sizeDelta = accountTab.sizeDelta = new Vector2(half, 96);
		cityTab.anchoredPosition = new Vector2(-half / 2 - 4, height / 2 - 176);
		accountTab.anchoredPosition = new Vector2(half / 2 + 4, height / 2 - 176);
		chart.Root.anchoredPosition = new Vector2(wide ? -452 : 0, height / 2 - 510);
		details.sizeDelta = new Vector2(900, wide ? 556 : 530);
		details.anchoredPosition = new Vector2(wide ? 452 : 0, (wide ? -107 : -395) + extra / 2);
	}

	public void ShowCity(CityFinances data, int points)
	{
		Select(false);
		chart.ShowCity(data);
		var history = data.Wealth;
		heading.text = "How wealthy are the people?";
		Row(0, "Wealth level 3", $"{data.PeopleAt(3)}", Ink);
		Row(1, "Wealth level 2", $"{data.PeopleAt(2)}", Ink);
		Row(2, "Wealth level 1  •  No job", $"{data.PeopleAt(1)}  •  {data.PeopleAt(0)}", Ink);
		note.text = $"Population  {data.Population}   •   Build points  {PointSign.Amount(points)}";
		forecast.text = $"Change in the last minute   {CityScale.Signed((float)(history[^1] - history[0]))}";
	}

	public void ShowMonth(AccountMonth month, int index, int count, BankEventHandler handler)
	{
		Select(true);
		var current = handler.Current;
		int first = current.NumberFor(month.FirstDay);
		int last = current.NumberFor(month.LastDay);
		chart.ShowMonth(month, index, count, first, last);
		heading.text = $"{month.Count} transactions";
		Row(0, "Money in", Kroner(month.Incoming), Teal);
		Row(1, "Money out", Kroner(-month.Outgoing), Rust);
		Row(2, "Net change", Kroner(month.Net), month.Net < 0 ? Rust : Teal);
		bool latest = index == count - 1;
		string title = handler.Simulating ? "Simulation" : "Today";
		note.text = latest ? $"{title}  •  Day {current.DayNumber} of {current.DayCount}" : "Previous statement";
		forecast.text = latest ? handler.Outcome : $"Closing balance   {Kroner(month.Closing)}";
	}

	public void ShowEmpty() => Select(true, true);

	void Select(bool mock, bool missing = false)
	{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
		showSimulator = simulator != null && mock && !missing;
		simulator?.Show(showSimulator);
#endif
		Light(city, !mock);
		Light(account, mock);
		empty.gameObject.SetActive(missing);
		chart.Root.gameObject.SetActive(!missing);
		details.gameObject.SetActive(!missing);
	}

	static void Light(Image tab, bool active)
	{
		tab.sprite = active ? HudFrame.Selected : HudFrame.Dark;
		tab.GetComponentInChildren<Text>().color = active ? Ink : Cream;
	}

	void Row(int index, string title, string value, Color color)
	{
		labels[index].text = title;
		amounts[index].text = value;
		amounts[index].color = color;
	}
}
