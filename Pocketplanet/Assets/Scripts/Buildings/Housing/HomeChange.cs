using System.Collections.Generic;
using System.Linq;
using Citizens;
using Citizens.Actions;

namespace Buildings
{
	/// <summary>Moves a resident to another home that the player chose. Whoever has to make room looks for another one.</summary>
	internal static class HomeChange
	{
		/// <summary>Every home they could move to.</summary>
		internal static IEnumerable<Building_Normal_Residence> ChoicesFor(Citizen_Civilian person) =>
			Building_Normal_Residence.All.Where(home => IsOpenTo(person, home));

		internal static bool IsOpenTo(Citizen_Civilian person, Building_Normal_Residence home) =>
			MayLiveIn(person, home) && (PlacesFor(person, home) > 0 || ResidentsOf(home).Any());

		/// <summary>Free places, with the one that is already kept for them.</summary>
		internal static int PlacesFor(Citizen_Civilian person, Building_Normal_Residence home) =>
			home.Vacancies + (Rehousing.Current != null && Rehousing.Current.IsPromised(person, home) ? 1 : 0);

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
			if (replaced is null ? PlacesFor(person, home) <= 0 : !TryMoveOut(replaced, home))
				return false;
			Settle(person, home);
			return true;
		}

		static bool MayLiveIn(Citizen_Civilian person, Building_Normal_Residence home) =>
			home != null && home != person.HomeBuilding && home.TakesResidents && !home.IsOnFire && Reach.Connected(person, home);

		static bool TryMoveOut(Citizen_Civilian resident, Building_Normal_Residence home)
		{
			if (resident == null || Rehousing.Current == null || !home.Inhabitants.Remove(resident.gameObject))
				return false;
			Rehousing.Current.Displace(resident);
			if (IsInside(resident, home))
				resident.CurrentAction.StopAction();
			return true;
		}

		static void Settle(Citizen_Civilian person, Building_Normal_Residence home)
		{
			if (Rehousing.Current != null)
				Rehousing.Current.Forget(person);
			var old = person.HomeBuilding;
			if (old != null)
				old.Inhabitants.Remove(person.gameObject);
			person.HomeBuilding = home;
			home.Inhabitants.Add(person.gameObject);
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
