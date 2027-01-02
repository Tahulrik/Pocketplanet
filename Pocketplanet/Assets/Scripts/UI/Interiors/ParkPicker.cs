using System;
using Buildings;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class ParkPicker
{
	readonly Transform parent;
	readonly ParkBuilding park;
	RectTransform modal;
	RectTransform panel;
	Button buy;
	int cost;
	int slot;
	bool expansion;

	internal ParkPicker(Transform parent, ParkBuilding park)
	{
		this.parent = parent;
		this.park = park;
	}

	internal bool Close()
	{
		if (!modal)
			return false;
		modal.gameObject.SetActive(false);
		UnityEngine.Object.Destroy(modal.gameObject);
		modal = null;
		buy = null;
		return true;
	}

	void Begin(string title, float height)
	{
		Close();
		expansion = false;
		var shade = Panel(parent, "Dismiss", 0, 0, 8000, 8000, new Color(.03f, .08f, .16f, .76f));
		modal = shade.rectTransform;
		Click(shade, () => Close());
		var sheet = Frame(modal, "Attractions", 0, 0, 990, height, HudFrame.Dark);
		sheet.raycastTarget = true;
		panel = sheet.rectTransform;
		Label(panel, title, 42, Cream, height / 2 - 74);
		ActionButton("Cancel", 0, 85 - height / 2, 360, () => Close());
	}

	Button ActionButton(string caption, float x, float y, float width, Action action)
	{
		var button = Frame(panel, caption, x, y, width, 103, HudFrame.Light);
		Label(button.transform, caption, 33, Ink);
		return Click(button, () => action());
	}

	internal void Open(int index)
	{
		slot = index;
		var plan = park.Plan;
		var current = plan[index];
		if (current == Exhibit.Empty)
		{
			Choose();
			return;
		}
		Begin($"{ExhibitArt.Title(current)}    •    Rank {plan.Rank(index)} / {ParkPlan.MaxRank}", 890);
		Panel(panel, "Preview", 0, 164, 360, 300, Color.white, ExhibitArt.Load(current)[2]);
		bool featured = index < plan.Featured;
		Label(panel, featured ? "Shown outside" : "In the park", 31, Gold, -32);
		cost = plan.Price(slot, current);
		if (cost > 0)
			Purchase($"Upgrade   +{ParkBuilding.SecondsPerRank:0.#}s per guest visit    •    {UpgradePrice.Label(cost)}", -125, () => park.Buy(slot, current, GameHandler.Instance));
		else
			Label(panel, "Fully upgraded", 34, Cream, -125);
		ActionButton("Replace", featured ? 0 : -216, -247, 396, Choose);
		if (!featured)
			ActionButton("Show outside", 216, -247, 398, PickFront);
	}

	void PickFront()
	{
		Begin("Which one moves inside?", 790);
		for (int i = 0; i < park.Plan.Featured; i++)
		{
			int outside = i;
			ActionButton(ExhibitArt.Title(park.Plan[i]), 0, 157 - i * 143, 760, () =>
			{
				park.Feature(slot, outside);
				Close();
			});
		}
	}

	void Choose()
	{
		Begin(park is Zoo ? "Choose a habitat" : "Choose a ride", 1310);
		var plan = park.Plan;
		for (int i = 0; i < 8; i++)
		{
			var choice = plan.First + i;
			int price = plan.Contains(choice) ? 0 : plan.Price(slot, choice);
			var card = Frame(panel, ExhibitArt.Title(choice), i % 2 == 0 ? -229 : 229, 380 - i / 2 * 253,
				430, 236, price == 0 ? HudFrame.Disabled : HudFrame.Light);
			Panel(card.transform, "Preview", 0, 28, 180, 150, Color.white, ExhibitArt.Load(choice)[2]);
			string detail = price > 0 ? UpgradePrice.Label(price) : plan.Contains(choice) ? "Built" : "Level 2";
			Label(card.transform, $"{ExhibitArt.Title(choice)}   •   {detail}", 28, Ink, -71);
			if (price > 0)
				Click(card, () => Confirm(choice));
		}
	}

	void Confirm(Exhibit choice)
	{
		bool replacing = park.Plan[slot] != Exhibit.Empty;
		Begin(ExhibitArt.Title(choice), 770);
		Panel(panel, "Preview", 0, 106, 300, 250, Color.white, ExhibitArt.Load(choice)[2]);
		Label(panel, replacing ? $"Replaces {ExhibitArt.Title(park.Plan[slot])} and resets its rank" : $"+{ParkBuilding.SecondsPerRank:0.#}s per guest visit", 33, Cream, -65);
		cost = park.Plan.Price(slot, choice);
		Purchase($"{(replacing ? "Replace" : "Build")}   •   {UpgradePrice.Label(cost)}", -176, () => park.Buy(slot, choice, GameHandler.Instance));
	}

	internal void OfferGrowth()
	{
		if (!park.Growth.CanGrow)
			return;
		Begin($"Expand {park.Title}", 590);
		Label(panel, park.Benefit, 36, Cream, 65);
		expansion = true;
		cost = park.Growth.NextPrice;
		Purchase($"Start expansion   •   {UpgradePrice.Label(cost)}", -82, () => park.Growth.TryGrow(GameHandler.Instance));
	}

	void Purchase(string caption, float y, Func<bool> pay)
	{
		buy = ActionButton(caption, 0, y, 834, () =>
		{
			if (expansion && cost != park.Growth.NextPrice)
			{
				OfferGrowth();
				return;
			}
			if (park.Editable && pay())
			{
				CityAudio.Current?.Feedback(CityCue.Place);
				Close();
			}
		});
		Refresh();
	}

	internal void Refresh()
	{
		if (!buy)
			return;
		if (expansion && park.Growth.CanGrow && cost != park.Growth.NextPrice)
		{
			cost = park.Growth.NextPrice;
			buy.GetComponentInChildren<Text>().text = $"Start expansion   •   {UpgradePrice.Label(cost)}";
		}
		Enable(buy, park.Editable && UpgradePrice.CanPay(GameHandler.Instance, cost) && (!expansion || park.Growth.CanGrow));
	}
}
