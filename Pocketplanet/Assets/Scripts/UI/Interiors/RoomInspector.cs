using Buildings;
using Citizens;
using Citizens.Actions;
using Citizens.Jobs;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class RoomInspector
{
	readonly Building house;
	readonly HousePopup popup;
	readonly RoomTile[] tiles;
	readonly Text heading;
	readonly Text item;
	readonly Text effect;
	readonly Button action;
	readonly Button viewRoom;
	readonly Text caption;
	readonly Text wallet;
	readonly Button work;
	readonly Text workCaption;
	CitizenPortrait portrait;
	CitizenBehaviour Person => portrait?.Person;
	int points = -1;
	int secondsLeft;
	int? staffed;
	int level;
	string upgradeLock;
	bool asking;
	int SecondsLeft => Room.IsUnderConstruction ? Mathf.CeilToInt(Room.SecondsLeft) : -1;

	InteriorRoom Room { get; set; }
	RoomTile Tile => tiles[Room.Index];

	public RoomInspector(RectTransform parent, Building house, RoomTile[] tiles)
	{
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
		wallet = Label(root, "", 32, Ink, -103);
		wallet.rectTransform.anchoredPosition = new Vector2(-196, -103);
		var button = Frame(root, "Room action", 102, -103, 386, 98, HudFrame.Selected);
		action = Click(button, Press);
		caption = Label(button.transform, "", 36, Ink, 5);
		var view = Frame(root, "View room", 0, -103, 386, 98, HudFrame.Selected);
		viewRoom = Click(view, () => Select(Room));
		Label(view.transform, "View room", 36, Ink, 5);
		var staff = Frame(root, "Workers", 0, -211, 590, 98, HudFrame.Selected);
		work = Click(staff, OpenWork);
		workCaption = Label(staff.transform, "", 36, Ink, 5);
	}

	public bool Dismiss()
	{
		if (Room == null)
			return false;
		popup.Root.gameObject.SetActive(false);
		Tile.Refresh(false);
		portrait?.Highlight(false);
		Room = null;
		portrait = null;
		asking = false;
		return true;
	}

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
		popup.Root.gameObject.SetActive(true);
		Refresh();
		Layout();
	}

	public void Update()
	{
		if (Room == null)
			return;
		if (portrait != null && (portrait.Root == null || Person == null || !house.PeopleInside.Contains(Person.gameObject)))
			Dismiss();
		else if (house.Staff?.Present != staffed || points != GameHandler.Instance.gamePoints || secondsLeft != SecondsLeft
			|| level != Room.Level || upgradeLock != Room.UpgradeLock)
			Refresh();
	}

	void Press()
	{
		if (Room == null || !HouseInterior.Available(house))
			return;
		if (portrait != null)
			return;
		if (asking)
			Room.TryUpgrade(GameHandler.Instance);
		asking = !asking;
		Refresh();
	}

	void Refresh()
	{
		Tile.Refresh(true);
		var person = Person;
		ShowWork(person);
		staffed = house.Staff?.Present;
		points = GameHandler.Instance.gamePoints;
		secondsLeft = SecondsLeft;
		level = Room.Level;
		upgradeLock = Room.UpgradeLock;
		wallet.gameObject.SetActive(person == null);
		wallet.text = $"{points} pt{(points == 1 ? "" : "s")}";
		viewRoom.gameObject.SetActive(person != null);
		action.gameObject.SetActive(person == null);
		if (person != null)
		{
			heading.text = Activity(person);
			item.text = CharacterNames.Of(person.gameObject);
			effect.text = person.mood != null
				? $"Comfort  +{person.mood.Comfort}     Happiness  {CityScale.Signed(person.mood.Happiness)}"
				: Room.Name;
			return;
		}
		if (Room.IsPlanned)
		{
			DescribePlan();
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
		heading.text = Room.Complete ? $"{Room.Name}   ·   Level {Room.Level}" : $"{Room.Name}   ·   Level {Room.Level} → {Room.Level + 1}";
		item.text = Room.UpgradeName;
		var benefit = Room.Benefit switch
		{
			RoomBenefit.Comfort => "comfort while here",
			RoomBenefit.Happiness => house is Resort ? "happiness after a stay" : "happiness per visit",
			RoomBenefit.Sales => "% sale value",
			RoomBenefit.Reserves => "% reserve recovery",
			RoomBenefit.Protection => "% damage reduction",
			RoomBenefit.Durability => "building health",
			RoomBenefit.Capacity => "missiles in stock",
			RoomBenefit.Chairs => PlacesAt(house as Resort),
			RoomBenefit.Guests => "guests",
			RoomBenefit.Stock => "% for stocked shops",
			RoomBenefit.CleanAir => "% less smoke",
			RoomBenefit.Places => house is Building_PublicService_PoliceStation ? "cells" : "beds",
			RoomBenefit.Crew => "crew",
			RoomBenefit.Water => "% stronger water",
			RoomBenefit.Firepower => "% stronger weapons",
			_ => ""
		};
		var change = Room.Complete ? $"+{Room.Bonus}" : $"{Room.Bonus}  →  +{Room.NextBonus}";
		effect.text = benefit.StartsWith("%") ? change + benefit : $"{change} {benefit}";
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
		bool affordable = points >= InteriorRoom.Price;
		asking &= affordable && !Room.Complete;
		if (asking)
		{
			heading.text = $"{WorkTimes.Describe(Room.WorkNeeded)} of work";
			item.text = $"{Room.UpgradeName}?";
		}
		SetButton(Room.Complete ? "Fully upgraded" : affordable ? $"{(asking ? "Confirm" : "Upgrade")}   ·   {InteriorRoom.Price} pt" : "Need 1 point",
			!Room.Complete && affordable);
	}

	string Activity(CitizenBehaviour citizen)
	{
		bool local = house.Inhabitants.Contains(citizen.gameObject);
		return citizen.CurrentAction switch
		{
			RobStoreAction => "Robbery in progress",
			ExtortBuildingAction => "Extortion in progress",
			CatchCriminal => local ? "Officer   ·   At station" : "Officer   ·   Responding",
			HealPerson => "Paramedic   ·   On duty",
			BuyFromStore { Product: Goods.Food } => "Customer   ·   Buying food",
			BuyFromStore { Product: Goods.Cars } => "Customer   ·   Buying a car",
			BuyFromStore => $"Customer   ·   {Room.Activity}",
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
		ResortKind.Country => "seats by the fire",
		_ => "sun chairs"
	};

	bool HasSlots => Room.Index == WorkRoom && !Room.IsPlanned && Workplaces.HasSlots(house);

	// A station's crew waits in its second room. Everywhere else people work in the first.
	int WorkRoom => house is EmergencyStation ? 1 : 0;

	void ShowWork(CitizenBehaviour person)
	{
		bool shown = person != null ? JobActions.ResidentBehind(person) != null : HasSlots;
		work.gameObject.SetActive(shown);
		popup.Extend(shown);
		if (shown)
			workCaption.text = person != null ? "Change job" : $"Workers   ·   {house.Staff.Present} / {house.Staff.Posts.Count}";
	}

	void OpenWork()
	{
		if (Person == null)
			JobWindow.Open(house);
		else if (JobActions.ResidentBehind(Person) is { } resident)
			JobWindow.Open(resident);
	}

	void DescribePlan()
	{
		heading.text = Room.Name;
		item.text = Room.IsUnderConstruction ? "Under construction" : "Ready";
		effect.text = Room.IsUnderConstruction ? "" : "Opens with the rest of the building";
		wallet.text = "";
		SetButton(Room.IsUnderConstruction ? WorkTimes.Left(Room.SecondsLeft) : "Ready", false);
	}

	void SetButton(string text, bool enabled)
	{
		Enable(action, enabled);
		caption.text = text;
	}
}
