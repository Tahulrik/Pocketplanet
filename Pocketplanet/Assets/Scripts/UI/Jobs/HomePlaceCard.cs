using System;
using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;

/// <summary>The places in the picked home, to choose which one somebody takes.</summary>
internal sealed class HomePlaceCard : IJobCard
{
	readonly Citizen_Civilian person;
	readonly Building_Normal_Residence home;
	readonly JobMenu menu;
	readonly Action chosen;
	int page;

	public HomePlaceCard(Citizen_Civilian person, Building_Normal_Residence home, JobMenu menu, Action chosen)
	{
		this.person = person;
		this.home = home;
		this.menu = menu;
		this.chosen = chosen;
	}

	public bool Exists => person != null && HomeChange.IsOpenTo(person, home);

	public int Version
	{
		get
		{
			var state = new HashCode();
			state.Add(HomeChange.PlacesFor(person, home));
			foreach (var resident in HomeChange.ResidentsOf(home))
				state.Add(resident);
			return state.ToHashCode();
		}
	}

	public void Draw(JobSheet sheet)
	{
		int free = HomeChange.PlacesFor(person, home);
		sheet.Heading($"{SelectionNameplate.BuildingName(home)}   ·   {(free > 0 ? $"{free} free" : "Full")}");
		sheet.Title("Pick a place to live");
		var tiles = new List<JobTile>();
		if (free > 0)
			tiles.Add(new JobTile { Name = "Free place", Detail = "Moves in", Picture = SlotMarks.Hole, Choose = () => Choose(null) });
		tiles.AddRange(HomeChange.ResidentsOf(home).Select(TileOf));
		sheet.Tiles(tiles, page = Math.Min(page, (tiles.Count - 1) / JobSheet.TilesPerPage), TurnTo);
		sheet.Text("Whoever moves out looks for another home");
	}

	JobTile TileOf(Citizen_Civilian resident) => new()
	{
		Name = CharacterNames.Of(resident.gameObject),
		Detail = "Moves out",
		Person = resident,
		Choose = () => Choose(resident)
	};

	void Choose(Citizen_Civilian replaced) => menu.Decide(null, () =>
	{
		if (HomeChange.TryMove(person, home, replaced))
			chosen();
	}, leave: true);

	void TurnTo(int next)
	{
		page = next;
		menu.Redraw();
	}
}
