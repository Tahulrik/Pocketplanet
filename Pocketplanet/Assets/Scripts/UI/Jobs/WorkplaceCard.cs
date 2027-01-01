using System;
using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;
using Citizens.Jobs;

/// <summary>Every place where somebody could work, the best for them first.</summary>
internal sealed class WorkplaceCard : IJobCard
{
	enum Offer { Free, Kept, Closed, Full }

	readonly Citizen_Civilian person;
	readonly JobMenu menu;
	readonly List<Building> places;
	int page;

	public WorkplaceCard(Citizen_Civilian person, JobMenu menu)
	{
		this.person = person;
		this.menu = menu;
		places = Workplaces.All().Where(Workplaces.HasSlots)
			.Select(place => (place, score: LabourMarket.ScoreOf(person, place))).Where(one => one.score > 0f)
			.OrderByDescending(one => one.score).Select(one => one.place).ToList();
	}

	public bool Exists => person != null && LabourMarket.StaffNeeded;
	public int Version
	{
		get
		{
			var state = new HashCode();
			state.Add(WorkerStatus.WorkOf(person));
			state.Add(person.KeptAt);
			foreach (var place in places)
				state.Add(Offers(place) ? 1 + (int)StateOf(place) : 0);
			return state.ToHashCode();
		}
	}

	public void Draw(JobSheet sheet)
	{
		sheet.Heading(WorkerStatus.WorkOf(person));
		sheet.Title($"{CharacterNames.Of(person.gameObject)}’s job");
		var tiles = Tiles();
		if (tiles.Count == 0)
			sheet.Text("There is no work they can get to");
		else
			sheet.Tiles(tiles, page, TurnTo);
	}

	List<JobTile> Tiles()
	{
		var tiles = places.Where(Offers).Select(TileOf).ToList();
		if (person.KeptAt != null)
			tiles.Insert(0, new JobTile { Name = "Any job", Detail = "Automatic", Picture = ActionIcons.Job, Choose = SetFree });
		return tiles;
	}

	static bool Offers(Building place) => place != null && Workplaces.HasSlots(place);

	Offer StateOf(Building place) => person.KeptAt?.Place == place ? Offer.Kept
		: Workplaces.PostFor(person, place) != null ? Offer.Free
		: place.Staff.IsClosed ? Offer.Closed : Offer.Full;

	void TurnTo(int next)
	{
		page = next;
		menu.Redraw();
	}

	JobTile TileOf(Building place)
	{
		var state = StateOf(place);
		return new JobTile
		{
			Name = SelectionNameplate.BuildingName(place),
			Detail = state switch { Offer.Kept => "Kept here", Offer.Closed => "Closed", Offer.Full => "Full", _ => $"Pays {JobRules.PayFor(place):0}" },
			Picture = place.Facade != null ? place.Facade.sprite : null,
			Choose = state == Offer.Free ? () => Choose(place) : null
		};
	}

	void SetFree() => menu.Decide(null, () => person.KeptAt?.Release(person), leave: true);

	void Choose(Building place)
	{
		if (FreePost(place) is { } post)
			menu.Decide(SupplyRisk.OfKeeping(person, post), () => FreePost(place)?.TryKeep(person), leave: true);
	}

	// Asked again after a question, since the place may be gone by then.
	JobPost FreePost(Building place) => Offers(place) ? Workplaces.PostFor(person, place) : null;
}
