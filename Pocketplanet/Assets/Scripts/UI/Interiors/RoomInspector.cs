using System;
using System.Linq;
using Buildings;
using Citizens;
using Citizens.Actions;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class RoomInspector
{
	const float WorkRow = 108;
	readonly Building house;
	readonly HousePopup popup;
	readonly RoomTile[] tiles;
	readonly Text heading;
	readonly Text item;
	readonly Text effect;
	readonly Button action;
	readonly PersonButtons personButtons;
	readonly RectTransform guestTag;
	readonly Button work;
	readonly Text workCaption;
	readonly Text caption;
	readonly RoomPickButtons pickButtons;
	readonly Text wallet;
	readonly InsidePersonScreen screen;
	readonly SlotPanel slots;
	CitizenPortrait portrait;
	CitizenBehaviour Person => portrait?.Person;
	int points = -1;
	int secondsLeft;
	int? waiting;
	int level;
	string upgradeLock;
	bool asking;
	bool askingSuite;
	GuestSuite Suite => (Room as WorkplaceRoom)?.Suite;
	int SecondsLeft => Room.IsUnderConstruction ? Mathf.CeilToInt(Room.SecondsLeft)
		: Suite?.Guest is { } guest ? Mathf.CeilToInt(guest.SecondsLeft) : -1;
	bool OffersSuite => house is Resort && GuestSuites.Fits(Room);

	internal InteriorRoom Room { get; private set; }
	RoomTile Tile => tiles[Room.Index];

	public RoomInspector(RectTransform parent, Building house, RoomTile[] tiles, InsidePersonScreen screen)
	{
		this.screen = screen;
		this.house = house;
		this.tiles = tiles;
		popup = new HousePopup(parent, () => Dismiss());
		var root = popup.Body;
		heading = Label(root, "", 32, Teal, 130);
		item = Label(root, "", 48, Ink, 60);
		item.horizontalOverflow = HorizontalWrapMode.Wrap;
		item.resizeTextForBestFit = true;
		item.resizeTextMinSize = 24;
		item.resizeTextMaxSize = 48;
		item.rectTransform.sizeDelta = new Vector2(-32, -310);
		effect = Label(root, "", 32, Ink, -6);
		effect.horizontalOverflow = HorizontalWrapMode.Wrap;
		effect.verticalOverflow = VerticalWrapMode.Truncate;
		effect.resizeTextForBestFit = true;
		effect.resizeTextMinSize = 20;
		effect.resizeTextMaxSize = 32;
		effect.rectTransform.sizeDelta = new Vector2(-48, 66 - HousePopup.BaseHeight);
		wallet = Label(root, "", 32, Ink, -103);
		wallet.rectTransform.anchoredPosition = new Vector2(-196, -103);
		var button = Frame(root, "Room action", 102, -103, 386, 98, HudFrame.Selected);
		action = Click(button, Press);
		DeclinedSound.Attach(action);
		caption = Label(button.transform, "", 36, Ink, 5);
		pickButtons = new RoomPickButtons(root, -103, house.InteriorRooms.OfType<IPickRoom>().FirstOrDefault()?.Choices ?? Array.Empty<RoomPick>(), Pick);
		personButtons = new PersonButtons(root, -103);
		guestTag = GuestTag.Create(root, new Vector2(132, 58), 30, 4);
		guestTag.anchoredPosition = new Vector2(-236, 130);
		var staff = Frame(root, "Workers", 0, -211, 590, 98, HudFrame.Selected);
		work = Click(staff, ConvertToSuite);
		workCaption = Label(staff.transform, "", 36, Ink, 5);
		slots = new SlotPanel(root, house, -HousePopup.BaseHeight / 2 + 6, RefreshSlots);
	}

	public bool Dismiss()
	{
		if (Room == null)
			return false;
		slots.Show(false);
		popup.Root.gameObject.SetActive(false);
		Tile.Refresh(false);
		portrait?.Highlight(false);
		Room = null;
		portrait = null;
		asking = askingSuite = false;
		return true;
	}

	/// <summary>Takes back a question, so the room is shown again. False if nothing was asked.</summary>
	public bool CancelQuestion() => slots.Cancel();

	public void Layout()
	{
		if (Room != null)
			popup.Place(portrait?.Root != null ? portrait.Root : Tile.Bounds);
	}

	public void Select(InteriorRoom room) => Inspect(null, room);

	public void Inspect(CitizenPortrait occupant, InteriorRoom room)
	{
		Dismiss();
		Room = room;
		portrait = occupant;
		portrait?.Highlight(true);
		ShowActions();
		popup.Root.gameObject.SetActive(true);
		Refresh();
		Layout();
	}

	void ShowActions()
	{
		guestTag.gameObject.SetActive(Person is Citizen_Guest);
		personButtons.Hide();
		if (Person == null)
			return;
		screen.Choose(portrait);
		personButtons.Show(CitizenActionProvider.For(Person, screen), screen);
	}

	public void Update()
	{
		if (Room == null)
			return;
		if (portrait != null && (portrait.Root == null || Person == null || !house.Occupants.Contains(Person.gameObject)))
			Dismiss();
		else if (house.WaitingRoom?.Taken != waiting || points != GameHandler.Instance.gamePoints || secondsLeft != SecondsLeft
			|| level != Room.Level || upgradeLock != Room.UpgradeLock)
			Refresh();
		slots.Update();
	}

	void Press()
	{
		if (Room == null || !HouseInterior.Available(house))
			return;
		if (portrait != null)
			return;
		if (slots.Risk != null)
		{
			slots.CloseAnyway();
			return;
		}
		if (asking && Room is not IPickRoom)
		{
			bool bought = Room.TryUpgrade(GameHandler.Instance);
			CityAudio.Current?.Feedback(bought ? CityCue.Accept : CityCue.Reject);
		}
		asking = !asking;
		askingSuite = false;
		Refresh();
	}

	void Pick(RoomPick pick)
	{
		if (Room is not IPickRoom room || !HouseInterior.Available(house))
			return;
		CityAudio.Current?.Feedback(room.TryUpgrade(GameHandler.Instance, pick) ? CityCue.Accept : CityCue.Reject);
		asking = false;
		Refresh();
	}

	static string WealthOf(CitizenBehaviour person) => person is Citizen_Civilian resident ? $"     Wealth level  {resident.Wealth.Level}" : "";

	void Refresh()
	{
		Describe();
		if (slots.Risk is { } service)
			DescribeRisk(service);
	}

	void Describe()
	{
		Tile.Refresh(true);
		pickButtons.Hide();
		var person = Person;
		ShowWork(person);
		points = GameHandler.Instance.gamePoints;
		secondsLeft = SecondsLeft;
		level = Room.Level;
		upgradeLock = Room.UpgradeLock;
		waiting = house.WaitingRoom?.Taken;
		wallet.gameObject.SetActive(person == null && Room.CanUpgrade);
		wallet.text = $"{points} pt{(points == 1 ? "" : "s")}";
		action.gameObject.SetActive(person == null && Room.CanUpgrade);
		if (person != null)
		{
			heading.text = Activity(person);
			if (person is Citizen_Civilian { Crime: { } crime })
				heading.text = $"{crime.Title} · {heading.text}";
			item.text = CharacterNames.Of(person.gameObject);
			effect.text = person is Citizen_Guest visitor ? visitor.Profile.Detail : person.mood != null
				? $"Happiness  {CityScale.Signed(person.mood.Happiness)}{WealthOf(person)}"
				: Room.Name;
			return;
		}
		if (Room.IsPlanned)
		{
			DescribePlan();
			return;
		}
		if (!Room.CanUpgrade)
		{
			DescribeHall();
			return;
		}
		if (Room.LockReason != null)
		{
			heading.text = Room.Name;
			item.text = Room.LockReason;
			effect.text = "Stores extra missiles";
			SetButton("Locked", false);
			return;
		}
		if (Suite != null)
		{
			DescribeSuite();
			return;
		}
		heading.text = Room.Complete ? $"{Room.Name}   ·   Level {Room.Level}" : $"{Room.Name}   ·   Level {Room.Level} → {Room.Level + 1}";
		if (house is Building_Normal { Hideout: { Active: true } site } && site.Room == Room.Index)
			heading.text = $"{site.Name} · {Room.Name}";
		item.text = Room.UpgradeName;
		var benefit = Room.Benefit switch
		{
			RoomBenefit.Happiness => "happiness after a stay",
			RoomBenefit.Visitors => "happiness per customer",
			RoomBenefit.Protection => "% damage reduction",
			RoomBenefit.Durability => "building health",
			RoomBenefit.Capacity => "missiles in stock",
			RoomBenefit.Chairs => PlacesAt(house as Resort),
			RoomBenefit.Guests => "guests",
			RoomBenefit.Stock => "happiness per customer of its shops",
			RoomBenefit.CleanAir => "% less smoke",
			RoomBenefit.Places => house is Building_PublicService_PoliceStation ? "cells" : "beds",
			RoomBenefit.Crew when house is Building_PublicService_PoliceStation && Room.Level >= 2 => "crew · Special operations",
			RoomBenefit.Crew => "crew",
			RoomBenefit.Water => "% stronger water",
			RoomBenefit.Firepower => "% stronger weapons",
			_ => ""
		};
		var change = Room.Complete ? $"+{Room.Bonus}" : $"{Room.Bonus}  →  +{Room.NextBonus}";
		effect.text = Room is IPickRoom picked ? RoomPickReport.Of(picked) : benefit.StartsWith("%") ? change + benefit : $"{change} {benefit}";
		if (Room.IsUnderConstruction)
		{
			SetButton(WorkTimes.Left(Room.SecondsLeft), false);
			return;
		}
		if (upgradeLock != null)
		{
			asking = false;
			SetButton(upgradeLock, false);
			return;
		}
		bool affordable = UpgradePrice.CanPay(GameHandler.Instance, InteriorRoom.Price);
		asking &= affordable && !Room.Complete;
		if (asking)
		{
			heading.text = $"{WorkTimes.Describe(Room.WorkNeeded)} of work";
			item.text = $"{Room.UpgradeName}?";
			if (Room is IPickRoom offer)
			{
				OfferPicks(offer);
				return;
			}
		}
		SetButton(Room.Complete ? "Fully upgraded" : affordable ? $"{(asking ? "Confirm" : "Upgrade")}   ·   {UpgradePrice.Label(InteriorRoom.Price)}" : "Need 1 point",
			!Room.Complete && affordable);
	}

	void OfferPicks(IPickRoom room)
	{
		heading.text += $"   ·   {UpgradePrice.Label(InteriorRoom.Price)}";
		effect.text = RoomPickReport.ChoiceIn(room);
		wallet.gameObject.SetActive(false);
		action.gameObject.SetActive(false);
		pickButtons.Show(room);
	}

	void DescribeSuite()
	{
		heading.text = "Guest suite";
		item.text = Suite.Describe();
		effect.text = Suite.Guest != null ? Suite.Guest.Profile.Detail : "For one special guest or a pair";
		SetButton(SecondsLeft >= 0 ? WorkTimes.Left(SecondsLeft) : "Free", false);
	}

	void ShowWork(CitizenBehaviour person)
	{
		bool shown = person == null && OffersSuite;
		Enable(work, !shown || CanConvert);
		work.gameObject.SetActive(shown);
		float row = shown ? WorkRow : 0;
		slots.Show(person == null && Room.Index == WorkRoom && !Room.IsPlanned, row);
		popup.Fit(HousePopup.BaseHeight + row + slots.Height);
		if (shown)
			workCaption.text = $"{(askingSuite ? "Confirm suite" : "Guest suite")}   ·   {UpgradePrice.Label(GuestSuite.Price)}";
	}

	bool CanConvert => ((Resort)house).Suites.CanConvert(Room, GameHandler.Instance);

	void ConvertToSuite()
	{
		if (askingSuite)
			CityAudio.Current?.Feedback(((Resort)house).Suites.TryConvert(Room, GameHandler.Instance) ? CityCue.Accept : CityCue.Reject);
		askingSuite = !askingSuite;
		asking = false;
		Refresh();
		if (!askingSuite)
			return;
		heading.text = $"{WorkTimes.Describe(GuestSuite.WorkSeconds)} of work, for good";
		item.text = "Make it a suite for a special guest?";
		effect.text = $"{GuestSuite.BedsLost + Room.Bonus} fewer beds for residents";
	}

	// The crew of an emergency station or a space station belongs to the second room. Everywhere else people work in the first.
	int WorkRoom => house is EmergencyStation or Building_PublicService_MissileSilo ? 1 : 0;

	void RefreshSlots()
	{
		if (Room == null)
			return;
		Refresh();
		Layout();
	}

	void DescribeRisk(UtilityKind service)
	{
		asking = false;
		heading.text = "Close this slot anyway?";
		item.text = $"The city loses its {service.ToString().ToLowerInvariant()}";
		effect.text = "Nobody would be left at the plant";
		wallet.gameObject.SetActive(false);
		action.gameObject.SetActive(true);
		SetButton("Close anyway", true);
	}

	void DescribePlan()
	{
		heading.text = Room.Name;
		item.text = Room.IsUnderConstruction ? "Under construction" : "Ready";
		effect.text = Room.IsUnderConstruction ? "" : "Opens with the rest of the building";
		wallet.text = "";
		SetButton(Room.IsUnderConstruction ? WorkTimes.Left(Room.SecondsLeft) : "Ready", false);
	}

	void DescribeHall()
	{
		heading.text = Room.Name;
		if (house.WaitingRoom is not { } hall)
		{
			item.text = "Closed";
			effect.text = "";
			return;
		}
		item.text = $"{hall.Taken} / {hall.Places} places taken";
		effect.text = hall.IsFull ? "Full: others look for another way" : "Fills up until the next departure";
	}

	string Activity(CitizenBehaviour citizen)
	{
		if (citizen.Travel.Riding)
			return "Traveller   ·   Waiting to leave";
		bool local = house.Inhabitants.Contains(citizen.gameObject);
		return citizen.CurrentAction switch
		{
			RobStoreAction => "Robbery in progress",
			ExtortBuildingAction => "Extortion in progress",
			CatchCriminal => local ? "Officer   ·   At station" : "Officer   ·   Responding",
			BoardPlane { Job: not null } => "Crew   ·   Waiting for the spaceplane",
			BoardPlane => "Traveller   ·   Waiting to leave",
			HealPerson => "Paramedic   ·   On duty",
			BuyFromStore { Product: Goods.Food } => "Customer   ·   Buying food",
			BuyFromStore { Product: Goods.Cars } => "Customer   ·   Buying a car",
			BuyFromStore => $"Customer   ·   {Room.Activity}",
			_ when citizen is Citizen_Guest => Room.Name,
			AttractionTrip => $"Visitor   ·   {Room.Name}",
			WorkVisit when house is not EmergencyStation => $"At work   ·   {Room.Name}",
			ResortVisit => $"Visitor   ·   {Room.Activity}",
			HomeVisit => $"{(local ? "Resident" : "Visitor")}   ·   {Room.Activity}",
			_ when citizen.stats.CurrentStatus == Status.Arrested => "Prisoner   ·   Serving time",
			_ when citizen.stats.CurrentStatus == Status.Incapacitated => "Patient   ·   Recovering",
			_ when local && house is Building_PublicService => "Staff   ·   On call",
			_ => "Inside   ·   " + Room.Name
		};
	}

	static string PlacesAt(Resort resort) => resort?.Kind switch
	{
		ResortKind.Ski => "places on the lift",
		ResortKind.Country or ResortKind.Desert => "seats by the fire",
		_ => "sun chairs"
	};

	void SetButton(string text, bool enabled)
	{
		Enable(action, enabled);
		caption.text = text;
	}
}
