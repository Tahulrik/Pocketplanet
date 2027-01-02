using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;
using Citizens.Actions;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class Household
{
	readonly Building house;
	readonly RoomTile[] tiles;
	readonly System.Action<CitizenPortrait, InteriorRoom> inspect;
	readonly List<GameObject> guests = new List<GameObject>();
	readonly List<GameObject> inside = new();
	readonly HashSet<GameObject> seen = new();
	readonly Dictionary<GameObject, CitizenPortrait> portraits = new();
	readonly Dictionary<GameObject, InteriorRoom> places = new();
	readonly Text summary;
	readonly Image roster;
	const float Width = 810;
	const float RowWidth = 768;
	const float RowPixel = 4;
	const float Padding = 15;
	const float FloorPadding = 24;
	const float RowHeight = 82;
	const float RosterHeight = 860;
	int PageSize => house.WaitingRoom?.Places ?? 4;
	int present;
	int page;
	bool operating;
	int residents = -1;
	int sites;

	public Household(Building house, RoomTile[] tiles, Text summary,
		System.Action<CitizenPortrait, InteriorRoom> inspect)
	{
		this.house = house;
		this.tiles = tiles;
		this.summary = summary;
		this.inspect = inspect;
		roster = Frame(summary.transform.parent, "Residents and visitors", 0, -110, Width, 110, HudFrame.Dark);
		roster.raycastTarget = true;
		roster.gameObject.SetActive(false);
	}

	/// <summary>Draws everybody again, after somebody's looks have changed.</summary>
	public void Redraw()
	{
		foreach (var portrait in portraits.Values)
			Object.Destroy(portrait.Root.gameObject);
		portraits.Clear();
		Refresh(true);
	}

	public void Toggle()
	{
		if (Dismiss())
			return;
		roster.gameObject.SetActive(true);
		BuildRoster();
	}

	public bool Dismiss()
	{
		if (!roster.gameObject.activeSelf)
			return false;
		roster.gameObject.SetActive(false);
		return true;
	}

	void BuildRoster()
	{
		foreach (Transform row in roster.transform)
			Object.Destroy(row.gameObject);
		int index = 0;
		float step = Mathf.Min(RowHeight, RosterHeight / Mathf.Max(1, house.Inhabitants.Union(guests).Count()));
		foreach (var member in house.Inhabitants.Concat(guests).Distinct())
		{
			if (member == null || !member.TryGetComponent<CitizenBehaviour>(out var person))
				continue;
			var room = places.GetValueOrDefault(member);
			var status = room == null ? "Away" : house.Inhabitants.Contains(member) ? room.Name : room is WorkplaceRoom { Art: WorkplaceArt.Hall } ? "Waiting" : person is Citizen_Guest ? "Guest" : "Visiting";
			var row = Frame(roster.transform, "Member", 0, -Padding - step / 2 - index++ * step, RowWidth, step - 4, HudFrame.Light, RowPixel);
			row.enabled = room != null;
			row.rectTransform.anchorMin = row.rectTransform.anchorMax = new Vector2(.5f, 1);
			Label(row.transform, $"{CharacterNames.Of(member)}   ·   {status}", 32, room == null ? Cream : Ink, RowPixel);
			if (room != null)
				Click(row, () => Inspect(person));
		}
		if (index == 0)
			Label(roster.transform, house is Building_Normal_Residence ? "No residents yet" : "Nobody inside", 32, Cream);
		if (house is not Building_Normal_Residence && inside.Count > PageSize)
		{
			int pages = (inside.Count + PageSize - 1) / PageSize;
			var more = Frame(roster.transform, "More guests", 0, -Padding - step / 2 - index++ * step, RowWidth, step - 4, HudFrame.Selected, RowPixel);
			more.rectTransform.anchorMin = more.rectTransform.anchorMax = new Vector2(.5f, 1);
			Label(more.transform, $"Next   ·   {page + 1} of {pages}   >", 32, Ink, RowPixel);
			Click(more, () => { page = (page + 1) % pages; Refresh(true); });
		}
		float height = Mathf.Max(1, index) * step + Padding + FloorPadding;
		roster.rectTransform.sizeDelta = new Vector2(Width, height);
		roster.rectTransform.anchoredPosition = new Vector2((((RectTransform)roster.transform.parent).rect.width - Width) / 2, -50 - height / 2);
	}

	// Nobody stands on a construction site as long as another room is free.
	InteriorRoom RoomOf(CitizenBehaviour citizen, int[] people)
	{
		var chosen = ChosenRoomOf(citizen);
		return chosen.IsUnderConstruction
			? house.InteriorRooms.Where(room => !room.IsUnderConstruction).OrderBy(room => people[room.Index]).FirstOrDefault() ?? chosen
			: chosen;
	}

	int SitesInside()
	{
		int mask = 0;
		foreach (var room in house.InteriorRooms)
			if (room.IsUnderConstruction)
				mask |= 1 << room.Index;
		return mask;
	}

	InteriorRoom ChosenRoomOf(CitizenBehaviour citizen) =>
		house is Building_Normal_Residence home
			? (citizen.CurrentAction as HomeVisit)?.Room ?? (home.Rooms.All.Count > 2 ? home.Rooms[RoomKind.LivingRoom] : home.Rooms.All[0])
			: (citizen.CurrentAction as IRoomVisit)?.Room ?? HallOf(citizen) ?? house.Workplace.All[IsStationStaff(citizen) ? 1 : 0];

	// A silo has other rooms, so its waiting travellers have to be told apart from whoever else is inside.
	InteriorRoom HallOf(CitizenBehaviour citizen) =>
		citizen.CurrentAction is BoardPlane ? house.Workplace.All.FirstOrDefault(room => room.Art == WorkplaceArt.Hall) : null;

	// The first room of a station is for its patients or prisoners.
	bool IsStationStaff(CitizenBehaviour citizen) => house is EmergencyStation
		&& (citizen is Citizen_PublicServant || citizen.CurrentAction is WorkVisit);

	public bool Refresh(bool force = false)
	{
		int total = house.Inhabitants.Count(person => person != null);
		bool homeView = house is Building_Normal_Residence;
		inside.Clear();
		seen.Clear();
		foreach (var member in house.Occupants)
			if (member != null && seen.Add(member))
				inside.Add(member);
		if (page * PageSize >= inside.Count)
			page = 0;
		int offset = page * PageSize;
		int count = homeView ? inside.Count : Mathf.Min(inside.Count - offset, PageSize);
		bool open = house.IsOperational;
		int building = SitesInside();
		if (!force && building == sites && total == residents && operating == open && Matches(inside, offset, count))
			return false;
		residents = total;
		operating = open;
		sites = building;
		present = inside.Count;
		int end = offset + count;
		foreach (var guest in guests)
			if (inside.IndexOf(guest, offset, count) < 0 && portraits.Remove(guest, out var portrait))
				Object.Destroy(portrait.Root.gameObject);
		guests.Clear();
		places.Clear();
		for (int i = offset; i < end; i++)
			guests.Add(inside[i]);
		int home = 0;
		var counts = new int[tiles.Length];
		foreach (var tile in tiles)
			tile.Seats?.Release(guests);
		foreach (var guest in guests)
		{
			if (guest == null || !guest.TryGetComponent<CitizenBehaviour>(out var citizen))
				continue;
			bool resident = house.Inhabitants.Contains(guest);
			if (resident)
				home++;
			var room = places[guest] = RoomOf(citizen, counts);
			var index = room.Index;
			PlacePortrait(tiles[index], citizen, counts[index]++);
		}
		int visitors = portraits.Count - home;
		summary.text = house.InteriorRooms[0].IsPlanned ? "Under construction"
			: house is Building_Normal_Residence
			? $"{home} of {total} home   ·   {visitors} visitor{(visitors == 1 ? "" : "s")}"
			: house.WaitingRoom is { } hall ? $"{hall.Taken} / {hall.Places} waiting   ·   {(hall.IsFull ? "Full" : operating ? "Open" : "Offline")}"
			: $"{inside.Count} inside   ·   {(operating ? "Open" : "Offline")}";
		if (roster.gameObject.activeSelf)
			BuildRoster();
		return true;
	}

	bool Matches(List<GameObject> inside, int offset, int count)
	{
		if (guests.Count != count || present != inside.Count)
			return false;
		for (int i = 0; i < count; i++)
			if (guests[i] != inside[offset + i])
				return false;
		return true;
	}

	void PlacePortrait(RoomTile tile, CitizenBehaviour citizen, int slot)
	{
		float x = slot switch { 0 => -60, 1 => 60, 2 => -176, 3 => 176, _ => 0 };
		if (!portraits.TryGetValue(citizen.gameObject, out var portrait))
		{
			portrait = new CitizenPortrait(tile.Floor, citizen, () => Inspect(citizen));
			portraits.Add(citizen.gameObject, portrait);
		}
		portrait.Root.SetParent(tile.Floor, false);
		if (tile.Seats != null)
		{
			tile.Seats.Seat(portrait.Root, citizen.gameObject);
			return;
		}
		portrait.Root.anchoredPosition = new Vector2(x, -38);
	}

	void Inspect(CitizenBehaviour citizen)
	{
		if (citizen == null || !house.Occupants.Contains(citizen.gameObject) ||
			!portraits.TryGetValue(citizen.gameObject, out var portrait))
			return;
		Dismiss();
		inspect(portrait, places[citizen.gameObject]);
	}
}
