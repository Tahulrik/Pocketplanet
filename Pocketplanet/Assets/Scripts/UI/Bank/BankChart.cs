using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static BankWidgets;
using static HouseWidgets;

internal sealed class BankChart
{
	readonly Text balance, caption, period, start, end, high, low;
	readonly Button previous, next;
	readonly BalanceGraph graph;
	public RectTransform Root { get; }

	public BankChart(Transform frame, UnityAction older, UnityAction newer)
	{
		Root = Panel(frame, "History", 0, 0, 900, 556, Paper).rectTransform;
		caption = Label(Root, "", 31, Slate, 223);
		balance = Label(Root, "", 68, Ink, 155);
		period = Label(Root, "", 34, Ink, 59);
		previous = Arrow(-366, "Previous month", older);
		next = Arrow(366, "Next month", newer);
		for (int i = 0; i < 3; i++)
			Panel(Root, "Grid", 94, -15 - i * 87, 624, 3, new Color32(214, 218, 210, 255));
		high = Field(Root, -253, -15, 27, Slate, TextAnchor.MiddleRight);
		low = Field(Root, -253, -189, 27, Slate, TextAnchor.MiddleRight);
		start = Field(Root, -218, -237, 29, Slate, TextAnchor.MiddleLeft);
		end = Field(Root, 406, -237, 29, Slate, TextAnchor.MiddleRight);
		var plot = OverlayFactory.CreateRect(Root, "Balance graph");
		plot.anchoredPosition = new Vector2(94, -102);
		plot.sizeDelta = new Vector2(624, 174);
		graph = plot.gameObject.AddComponent<BalanceGraph>();
		graph.raycastTarget = false;
	}

	public void ShowCity(CityFinances data)
	{
		var history = data.Balances;
		caption.text = "Money in circulation";
		balance.text = Coins(history[^1]);
		period.text = "Live city balance";
		previous.gameObject.SetActive(false);
		next.gameObject.SetActive(false);
		start.text = history.Count > 1 ? $"{history.Count - 1} sec ago" : "";
		end.text = "Now";
		graph.Plot(history, Teal, high, low, Coins);
	}

	public void ShowMonth(AccountMonth month, int index, int count, int first, int last)
	{
		bool older = index > 0, newer = index < count - 1;
		caption.text = "Mock balance  •  DKK";
		balance.text = Kroner(month.Closing);
		period.text = $"Month {index + 1}";
		previous.gameObject.SetActive(true);
		next.gameObject.SetActive(true);
		previous.targetGraphic.color = older ? Gold : Cream;
		next.targetGraphic.color = newer ? Gold : Cream;
		previous.interactable = older;
		next.interactable = newer;
		start.text = $"Day {first}";
		end.text = first == last ? "" : $"Day {last}";
		graph.Plot(month.Balances, month.Net < 0 ? Rust : Teal, high, low, DanishAmount);
	}

	Button Arrow(float x, string name, UnityAction action)
	{
		var image = Panel(Root, name, x, 59, 104, 85, Gold);
		Panel(image.transform, "Arrow", 0, 0, 37, 31, Ink, UiShapes.Arrow).transform.localRotation =
			Quaternion.Euler(0, 0, x < 0 ? 90 : -90);
		return ClickButton(image, action);
	}
}
