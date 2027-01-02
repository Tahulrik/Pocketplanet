using System.Collections.Generic;
using System.Linq;
using Citizens;
using Citizens.Actions;

namespace Buildings
{
	/// <summary>Moves a resident to another home that the player chose. Whoever has to make room gets another one, or leaves the city.</summary>
	internal static class HomeChange
	{
		/// <summary>Every home they could move to.</summary>
		internal static IEnumerable<Building_Normal_Residence> ChoicesFor(Citizen_Civilian person) =>
			Building_Normal_Residence.All.Where(home => IsOpenTo(person, home));

		internal static bool IsOpenTo(Citizen_Civilian person, Building_Normal_Residence home) =>
			MayLiveIn(person, home) && (home.Vacancies > 0 || ResidentsOf(home).Any());

		internal static IEnumerable<Citizen_Civilian> ResidentsOf(Building_Normal_Residence home)
		{
			foreach (var body in home.Inhabitants)
				if (body != null && body.TryGetComponent<Citizen_Civilian>(out var resident))
					yield return resident;
		}

		/// <param name="replaced">Who makes room. Nobody for a free place.</param>
		internal static bool TryMove(Citizen_Civilian person, Building_Normal_Residence home, Citizen_Civilian replaced = null)
		{
			if (person == null || !MayLiveIn(person, home))
				return false;
			if (replaced is null ? home.Vacancies <= 0 : !home.Inhabitants.Remove(replaced.gameObject))
				return false;
			Settle(person, home);
			if (replaced is not null)
				MoveOut(replaced, home);
			return true;
		}

		static bool MayLiveIn(Citizen_Civilian person, Building_Normal_Residence home) =>
			home != null && home != person.HomeBuilding && home.TakesResidents && !home.IsOnFire && Reach.Connected(person, home);

		static void MoveOut(Citizen_Civilian resident, Building_Normal_Residence home)
		{
			bool wasInside = IsInside(resident, home);
			Rehousing.Displace(resident);
			if (wasInside)
				resident.CurrentAction.StopAction();
		}

		internal static void Settle(Citizen_Civilian person, Building_Normal_Residence home)
		{
			var old = person.HomeBuilding;
			if (old != null)
				old.Inhabitants.Remove(person.gameObject);
			person.HomeBuilding = home;
			home.Inhabitants.Add(person.gameObject);
			home.Hideout?.Recruit(person);
			person.Car?.MoveWith(home);
			if (old != null && IsInside(person, old))
				GoThere(person, home);
		}

		static bool IsInside(Citizen_Civilian person, Building home) =>
			person.CurrentAction is HomeVisit && home.PeopleInside.Contains(person.gameObject);

		static void GoThere(Citizen_Civilian person, Building_Normal_Residence home)
		{
			person.CurrentAction.StopAction();
			if (Reach.CanReach(person, home))
				person.CurrentAction = new HomeVisit(person, home);
		}
	}
}
