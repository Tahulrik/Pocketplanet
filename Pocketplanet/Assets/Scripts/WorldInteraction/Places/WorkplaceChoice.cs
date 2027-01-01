using System;
using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;
using Citizens.Jobs;

/// <summary>Where somebody should work.</summary>
internal sealed class WorkplaceChoice : IPlaceChoice
{
	readonly Citizen_Civilian person;

	public WorkplaceChoice(Citizen_Civilian person) => this.person = person;

	public string Title => $"New job for {CharacterNames.Of(person.gameObject)}";
	public string NoneFits => "There is no work they can get to";
	public bool Exists => person != null && LabourMarket.StaffNeeded;

	public (string label, Action choose)? Shortcut =>
		person.KeptAt != null ? ("Any job", () => person.KeptAt?.Release(person)) : null;

	public IReadOnlyList<Building> FindPlaces() =>
		Workplaces.All().Where(place => Fits(place) && LabourMarket.ScoreOf(person, place) > 0f).ToList();

	public bool Fits(Building place) => place != null && Workplaces.HasSlots(place) && !place.Staff.IsClosed;

	public IJobCard CardFor(Building place, JobMenu menu, Action chosen) => new WorkSlotCard(person, place, menu, chosen);
}
