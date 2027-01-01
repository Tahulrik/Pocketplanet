using System;
using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;

/// <summary>Where somebody should live.</summary>
internal sealed class HomeChoice : IPlaceChoice
{
	readonly Citizen_Civilian person;

	public HomeChoice(Citizen_Civilian person) => this.person = person;

	public string Title => $"New home for {CharacterNames.Of(person.gameObject)}";
	public string NoneFits => "There is no other home they can get to";
	public bool Exists => person != null;
	public (string label, Action choose)? Shortcut => null;

	public IReadOnlyList<Building> FindPlaces() => HomeChange.ChoicesFor(person).ToList<Building>();

	public bool Fits(Building place) => place is Building_Normal_Residence home && HomeChange.IsOpenTo(person, home);

	public IJobCard CardFor(Building place, JobMenu menu, Action chosen) =>
		new HomePlaceCard(person, (Building_Normal_Residence)place, menu, chosen);
}
