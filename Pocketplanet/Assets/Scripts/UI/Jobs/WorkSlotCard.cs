using System;
using Buildings;
using Citizens;
using Citizens.Jobs;

/// <summary>The work slots of the picked building, to choose which one somebody takes.</summary>
internal sealed class WorkSlotCard : IJobCard
{
	readonly Citizen_Civilian person;
	readonly Building place;
	readonly JobMenu menu;
	readonly Action chosen;

	public WorkSlotCard(Citizen_Civilian person, Building place, JobMenu menu, Action chosen)
	{
		this.person = person;
		this.place = place;
		this.menu = menu;
		this.chosen = chosen;
	}

	public bool Exists => person != null && place != null && Workplaces.HasSlots(place);

	public int Version
	{
		get
		{
			var state = new HashCode();
			foreach (var post in place.Staff.Posts)
			{
				state.Add(post.Rule);
				state.Add(new SlotPlace(post, Shift.Now).Person);
				state.Add(new SlotPlace(post, Shift.Next).Person);
			}
			return state.ToHashCode();
		}
	}

	public void Draw(JobSheet sheet)
	{
		sheet.Heading($"{SelectionNameplate.BuildingName(place)}   ·   Wealth level {WorkLevel.Of(place)}");
		sheet.Title("Pick a work slot");
		sheet.Slots(place.Staff.Posts, spot => spot.Post.CanAssign(person, spot.Shift), Choose);
		sheet.Text("Whoever is there goes back to looking for work");
	}

	void Choose(SlotPlace spot)
	{
		if (spot.Post.CanAssign(person, spot.Shift))
			menu.Decide(SupplyRisk.OfKeeping(person, spot.Post, spot.Person), () => Assign(spot), leave: true);
	}

	// The slot may be gone by the time a question is answered.
	void Assign(SlotPlace spot)
	{
		if (Exists && spot.Post.TryAssign(person, spot.Shift))
			chosen();
	}
}
