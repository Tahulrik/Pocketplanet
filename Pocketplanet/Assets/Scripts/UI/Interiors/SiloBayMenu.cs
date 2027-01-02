using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;
using Silo = Building_PublicService_MissileSilo;

internal sealed class SiloBayMenu
{
	readonly Transform stage;
	readonly Silo silo;
	readonly RectTransform toggle;
	readonly Text toggleText;
	readonly Text[] captions = new Text[SiloSlots.Capacity];
	Text heading;
	bool busy;
	int wallet;
	int displayedPrice;
	RectTransform modal;
	RectTransform sheet;
	Button confirm;
	SiloUpgrade choice;
	int bay;
	int quote;
	float next;

	internal SiloBayMenu(Transform stage, Silo silo, System.Action dismiss)
	{
		this.stage = stage;
		this.silo = silo;
		var button = Frame(stage, "Bays", 0, 0, 190, 90, HudFrame.Light);
		toggle = button.rectTransform;
		toggleText = Label(toggle, "Bays", 32, Ink);
		Click(button, () => { dismiss(); Open(); });
	}

	internal void Layout(Vector2 edge) => toggle.anchoredPosition = new Vector2(347 - edge.x, edge.y - 78);

	internal bool Close()
	{
		if (!modal)
			return false;
		modal.gameObject.SetActive(false);
		Object.Destroy(modal.gameObject);
		modal = null;
		confirm = null;
		return true;
	}

	void Begin(string title)
	{
		Close();
		var shade = Panel(stage, "Silo bays", 0, 0, 12000, 12000, new Color(.03f, .08f, .16f, .8f));
		modal = shade.rectTransform;
		Click(shade, () => Close());
		var panel = Frame(modal, "Bay choices", 0, 0, 974, 1008, HudFrame.Dark);
		panel.raycastTarget = true;
		sheet = panel.rectTransform;
		heading = Label(sheet, title, 42, Cream, 424);
		Action("Close", -426, () => Close(), 340);
	}

	Button Action(string text, int y, System.Action action, int width = 810)
	{
		var button = Frame(sheet, text, 0, y, width, 98, HudFrame.Light);
		Label(button.transform, text, 32, Ink);
		return Click(button, () => action());
	}

	void Open()
	{
		wallet = GameHandler.Instance.gamePoints;
		busy = silo.IsUnderWork;
		displayedPrice = silo.Slots.CanExpand ? silo.CoreUpgradeCost : 0;
		Begin($"Missile silo    •    {PointSign.Amount(wallet)}");
		for (int i = 0; i < SiloSlots.Capacity; i++)
			Card(i);
		if (busy)
		{
			Label(sheet, "Work in progress", 35, Gold, -74);
			Label(sheet, GodMode.Enabled ? "Finishing construction" : "Return to the city to finish", 32, Cream, -157);
			return;
		}
		int y = 25;
		void Offer(SiloUpgrade upgrade, string title)
		{
			Action($"{title}    •    {UpgradePrice.Label(Price(upgrade))}", y, () => Ask(upgrade, title));
			y -= 109;
		}
		if (silo.CanInstall)
		{
			int slot = silo.Slots.Parts.Count + 1;
			Offer(SiloUpgrade.Missiles, $"Bay {slot}    /    Missile launcher");
			Offer(SiloUpgrade.RocketPad, $"Bay {slot}    /    Rocket pad");
		}
		if (silo.CanUpgradeCore)
			Offer(silo.NextBay, $"Unlock bay {silo.Slots.Bays + 1}");
		if (silo.CanFitSpaceplane)
			Offer(SiloUpgrade.Spaceplane, $"Bay {silo.Rockets.FreePad + 1}    /    Spaceplane");
		if (y == 25)
			Label(sheet, "No upgrades available", 34, Cream, -100);
	}

	void Card(int i)
	{
		var slots = silo.Slots;
		bool locked = i >= slots.Bays;
		var card = Frame(sheet, $"Bay {i + 1}", (i - 1) * 296, 207, 284, 236, locked ? HudFrame.Disabled : HudFrame.Light);
		Label(card.transform, $"Bay {i + 1}", 27, Ink, 82);
		string caption = locked ? "Locked" : "Available";
		Sprite icon = locked ? Resources.Load<Sprite>("Parks/Locked") : SiloParts.Art("Bay");
		if (i < slots.Parts.Count)
		{
			var part = slots.Parts[i];
			icon = SiloParts.Icon(part);
			caption = part switch
			{
				SiloPart.Missiles => "Missiles",
				SiloPart.SpaceplanePad => "Spaceplane",
				_ => silo.Rockets.ProgressAt(i) is { } p ? $"Rocket  {p:P0}" : "Rocket pad"
			};
		}
		Panel(card.transform, "Module", 0, 0, 188, 114, Color.white, icon).preserveAspect = true;
		captions[i] = Label(card.transform, caption, 27, Ink, -80);
	}

	int Price(SiloUpgrade item) => item switch
	{
		SiloUpgrade.Spaceplane => Silo.SpaceplaneCost,
		SiloUpgrade.SecondBay or SiloUpgrade.ThirdBay => silo.CoreUpgradeCost,
		_ => Silo.PartCost
	};

	int Target(SiloUpgrade item) => item switch
	{
		SiloUpgrade.Spaceplane => silo.Rockets.FreePad,
		SiloUpgrade.SecondBay or SiloUpgrade.ThirdBay => silo.Slots.Bays,
		_ => silo.Slots.Parts.Count
	};

	void Ask(SiloUpgrade upgrade, string title)
	{
		choice = upgrade;
		bay = Target(choice);
		quote = Price(choice);
		Begin(title);
		string detail = choice switch
		{
			SiloUpgrade.Missiles => $"Adds storage for {MissileStock.PerLauncher} missiles",
			SiloUpgrade.RocketPad => "Room for one rocket",
			SiloUpgrade.Spaceplane => "Permanently replaces the empty rocket pad",
			_ => "Room for a launcher or a rocket pad"
		};
		Label(sheet, detail, 36, Cream, 210);
		Label(sheet, $"Permanent upgrade    •    {WorkTimes.Describe(Silo.SecondsFor(choice))}", 31, Gold, 106);
		Label(sheet, GodMode.Enabled ? "Back to the city when complete" : "Return to the city to finish construction", 31, Cream, 12);
		confirm = Action($"Build    •    {UpgradePrice.Label(quote)}", -128, Pay);
		Action("Back", -242, Open, 340);
		next = 0;
		Refresh();
	}

	void Pay()
	{
		if (!confirm || !confirm.interactable)
			return;
		if (quote == Price(choice) && bay == Target(choice) && !Saving.CitySaver.IsLoading && StartWork())
		{
			CityAudio.Current?.Feedback(CityCue.Place);
			Close();
		}
		else
			Open();
	}

	bool StartWork() => choice switch
	{
		SiloUpgrade.Spaceplane => silo.TryFitSpaceplane(GameHandler.Instance),
		SiloUpgrade.SecondBay or SiloUpgrade.ThirdBay => silo.TryUpgradeCore(GameHandler.Instance),
		SiloUpgrade.Missiles => silo.TryInstall(SiloPart.Missiles, GameHandler.Instance),
		_ => silo.TryInstall(SiloPart.RocketPad, GameHandler.Instance)
	};

	void RefreshList()
	{
		if (busy != silo.IsUnderWork || silo.Slots.CanExpand && displayedPrice != silo.CoreUpgradeCost)
		{
			Open();
			return;
		}
		if (wallet != GameHandler.Instance.gamePoints)
		{
			wallet = GameHandler.Instance.gamePoints;
			heading.text = $"Missile silo    •    {PointSign.Amount(wallet)}";
		}
		for (int i = 0; i < silo.Slots.Parts.Count; i++)
			if (silo.Slots.Parts[i] == SiloPart.RocketPad && silo.Rockets.ProgressAt(i) is { } p)
				captions[i].text = $"Rocket  {p:P0}";
	}

	internal void Refresh()
	{
		if (Time.unscaledTime < next)
			return;
		next = Time.unscaledTime + .5f;
		toggleText.text = silo.Work is { } work ? $"Bays {work.Progress:P0}" : "Bays";
		if (!modal)
			return;
		if (!confirm)
		{
			RefreshList();
			return;
		}
		if (quote != Price(choice) || bay != Target(choice))
			Open();
		else
			Enable(confirm, UpgradePrice.CanPay(GameHandler.Instance, quote));
	}
}
