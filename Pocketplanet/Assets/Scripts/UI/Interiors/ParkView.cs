using Buildings;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class ParkView
{
	readonly ParkBuilding park;
	readonly RectTransform root;
	readonly RectTransform map;
	readonly RectTransform woodland;
	readonly RectTransform toggle;
	readonly Text toggleText;
	readonly Text status;
	readonly ParkVisitors visitors;
	readonly ParkPicker picker;
	readonly ParkPlot[] plots = new ParkPlot[ParkPlan.Capacity];
	int revision = -1;
	float next;

	internal bool Visible => root.gameObject.activeSelf;

	internal ParkView(Transform stage, ParkBuilding park, System.Action dismiss)
	{
		this.park = park;
		root = OverlayFactory.CreateRect(stage, "Park grounds");
		var background = Panel(root, "Woodland", 0, 0, 0, 0, Color.white, Resources.Load<Sprite>("Parks/Woodland"));
		background.raycastTarget = true;
		background.type = Image.Type.Tiled;
		woodland = background.rectTransform;
		woodland.localScale = Vector3.one * 4;
		map = OverlayFactory.CreateRect(root, "Paths");
		Panel(map, "Garden", 0, 0, 1040, 1192, Color.white, Resources.Load<Sprite>("Parks/Grounds"));
		for (int i = 0; i < plots.Length; i++)
			plots[i] = new ParkPlot(map, i, Open);
		visitors = new ParkVisitors(map, park);
		status = Label(Frame(map, "Park status", 0, 647, 1024, 90, HudFrame.Dark).transform, "", 32, Cream);
		var legend = Frame(root, "Featured key", 0, 0, 485, 88, HudFrame.Dark);
		Legend = legend.rectTransform;
		Panel(Legend, "Star", -193, 0, 55, 52, Color.white, BuildingIcons.Load("Attraction")).preserveAspect = true;
		Label(Legend, "      Shown in the city", 32, Cream);
		var expand = Frame(map, "Expand park", 0, -654, 1024, 98, HudFrame.Light);
		ExpandText = Label(expand.transform, "", 31, Ink);
		Click(expand, () => { if (park.Growth.CanGrow) picker.OfferGrowth(); });
		picker = new ParkPicker(map, park);
		var button = Frame(stage, "Switch park view", 0, 0, 215, 90, HudFrame.Light);
		toggle = button.rectTransform;
		toggleText = Label(toggle, "Rooms", 32, Ink);
		Click(button, () => { dismiss(); Show(!Visible); });
		Show(true);
	}

	RectTransform Legend { get; }
	Text ExpandText { get; }

	internal void Layout(Vector2 edge)
	{
		woodland.sizeDelta = edge * .5f + Vector2.one * 160;
		Legend.anchoredPosition = new Vector2(edge.x - 267, edge.y - 78);
		toggle.anchoredPosition = new Vector2(365 - edge.x, edge.y - 78);
		map.localScale = Vector3.one * Mathf.Min(1, (2 * edge.y - 190) / 1420);
		map.anchoredPosition = new Vector2(0, -65);
	}

	void Show(bool visible)
	{
		picker.Close();
		root.gameObject.SetActive(visible);
		toggleText.text = visible ? "Rooms" : "Park";
		next = 0;
	}

	void Open(int index)
	{
		if (!park.Editable)
			return;
		if (index >= park.Plan.Count)
			picker.OfferGrowth();
		else
			picker.Open(index);
	}

	internal bool Back() => Visible && picker.Close();

	internal void Tick()
	{
		if (!Visible)
			return;
		if (revision != park.Plan.Revision)
		{
			revision = park.Plan.Revision;
			for (int i = 0; i < plots.Length; i++)
				plots[i].Draw(park.Plan, i);
			next = 0;
		}
		if (Time.unscaledTime >= next)
		{
			next = Time.unscaledTime + .5f;
			visitors.Refresh();
			var growth = park.Growth;
			status.text = $"{park.Title}   /   Level {growth.Level}    •    {visitors.Count} visiting    •    {PointSign.Amount(GameHandler.Instance.gamePoints)}";
			ExpandText.text = growth.Work is { } work
				? work.Progress >= 1 ? GodMode.Enabled ? "Finishing expansion" : "Return to the city to finish the expansion" : $"Expanding   {work.Progress:P0}"
				: park.Work is { } job ? $"Work in progress   {job.Progress:P0}"
				: growth.CanGrow ? $"Expand to {park.Plan.Count + 2} slots     •     {UpgradePrice.Label(growth.NextPrice)}"
				: $"All slots unlocked     •     +{park.Fun} happiness per visit";
			picker.Refresh();
		}
		foreach (var plot in plots)
			plot.Animate(park);
		visitors.Walk();
	}
}
