using System.Collections.Generic;
using Citizens;
using UnityEngine;

public class CitizenActionProvider : IContextActionProvider
{
	public bool Handles(GameObject target) => target.GetComponent<CitizenBehaviour>() != null;

	static readonly IPersonScreen city = new CityPersonScreen();

	public IEnumerable<ContextAction> ActionsFor(GameObject target) => For(target.GetComponent<CitizenBehaviour>(), city);

	internal static IEnumerable<ContextAction> For(CitizenBehaviour citizen, IPersonScreen screen)
	{
		if (!Buried.TryFind(citizen.gameObject, out _))
			yield return new ContextAction("Follow", _ => screen.Follow(citizen.transform), icon: ActionIcons.Follow);
		if (CharacterEditor.Editable(citizen) is { } person)
			yield return new ContextAction("Edit", _ => CharacterEditor.Open(person), closesMenu: false, icon: ActionIcons.Edit);
		if (JobActions.ResidentBehind(citizen) is { } resident)
			yield return JobActions.For(resident, screen);
		if (CharacterEditor.Editable(citizen) is { } tenant)
			yield return HomeChangeAction.For(tenant, screen);
		yield return new ContextAction("Info", menu => menu.ShowInfo(Describe(citizen)), closesMenu: false, icon: ActionIcons.Info);
	}

	static string Describe(CitizenBehaviour citizen)
	{
		var role = citizen is Citizen_Blockman ? CharacterNames.Of(citizen.gameObject) : RoleName(citizen);
		if (citizen.stats == null)
			return role;
		if (citizen is Citizen_Civilian civilian)
		{
			string crime = civilian.Crime == null ? "" : $"{civilian.Crime.Title} · {civilian.Offences.Describe()}\n";
			if (civilian.TryGetComponent<SecretIdentity>(out var identity) && identity.Known)
				crime += $"{identity.Title} · {identity.Actions.Describe()}\n";
			return $"{crime}{citizen.stats.CurrentStatus} · {civilian.Wealth.Describe()}\n{citizen.CurrentState} · " +
				$"{ShopReport.Meals(civilian)} · {(civilian.Car is { } car ? $"Car {car.Whereabouts}" : "No car")}\n" +
				$"Happiness {CityScale.Signed(citizen.mood.Happiness)}{HappinessReport.Of(citizen.mood)}{Citizens.Jobs.StaffReport.Of(civilian)}" +
				(citizen.CurrentAction is SeekShelter { Inside: true } stay ? $"\nSheltered{(stay.IsOutOfFood ? " · No food left" : "")}" : "") +
				(citizen.mood.IsBackFromSpace ? "\nBack from space" : "");
		}
		if (citizen is Citizen_Guest guest)
		{
			if (guest.Home.Building is Buildings.AlienShip)
				return $"Alien defender · {guest.stats.CurrentStatus}\n{guest.Profile.Detail}\nLives aboard the UFO";
			return $"Special guest · {citizen.stats.CurrentStatus}\n{guest.Profile.Detail}\n{(guest.IsStaying ? Buildings.WorkTimes.Left(guest.SecondsLeft) : "About to leave")}{Company(guest)}";
		}
		if (citizen is Citizen_Criminal criminal)
			role += $" · {criminal.Offences.Describe()}";
		if (citizen is Citizen_Blockman hero)
			role += $" · {hero.Interventions.Describe()}";
		return $"{role}\n{citizen.stats.CurrentStatus}\n{citizen.CurrentState}";
	}

	static string Company(Citizen_Guest guest) =>
		(guest is { IsStaying: true, MeetingsLeft: { } people } ? $" · {people} more people to meet" : "") +
		(guest.Home.Building is { } home && home != null ? $"\nLives in: {SelectionNameplate.BuildingName(home)}" : "");

	// Class names look like "Citizen_Criminal_Robber"; the last part is the role.
	static string RoleName(CitizenBehaviour citizen)
	{
		var typeName = citizen.GetType().Name;
		return typeName.Substring(typeName.LastIndexOf('_') + 1);
	}
}
