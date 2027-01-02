using Citizens;
using UnityEngine;

namespace Buildings
{
	/// <summary>Finds another home for residents who lost theirs. Without one they leave the city for good.</summary>
	internal static class Rehousing
	{
		const float Dust = .12f;

		/// <summary>All free places in the city, also those somebody can't get to.</summary>
		internal static int FreePlaces
		{
			get
			{
				int places = 0;
				foreach (var home in Building_Normal_Residence.All)
					if (IsOpen(home))
						places += Mathf.Max(0, home.Vacancies);
				return places;
			}
		}

		/// <summary>This person has just lost their home.</summary>
		internal static void Displace(Citizen_Civilian person)
		{
			if (person.HomeBuilding is Building_Normal_Residence lost)
				person.HomeNeed.NoteLoss(lost);
			person.mood.Suffer(HappinessRules.LostHome);
			FindHomeOrLeave(person);
		}

		internal static void FindHomeOrLeave(Citizen_Civilian person)
		{
			var home = FindHome(person);
			person.HomeBuilding = null;
			if (home == null)
			{
				Leave(person);
				return;
			}
			HomeChange.Settle(person, home);
			person.mood.MoveIntoNewHome();
		}

		/// <summary>A free place they can get to, where they would be content if there is one. Null when they would have to leave.</summary>
		/// <param name="emptied">A home that is about to have a free place.</param>
		internal static Building_Normal_Residence FindHome(Citizen_Civilian person, Building emptied = null)
		{
			Building_Normal_Residence best = null;
			var bestFit = (isContent: false, closeness: float.NegativeInfinity);
			foreach (var home in Building_Normal_Residence.All)
			{
				int places = home.Vacancies + (home == emptied ? 1 : 0);
				if (home == person.HomeBuilding || !IsOpen(home) || places <= 0 || !Reach.Connected(person, home))
					continue;
				var fit = (person.HomeNeed.TroubleIn(home) == HomeTrouble.None, -(home.transform.position - person.transform.position).sqrMagnitude);
				if (best != null && fit.CompareTo(bestFit) <= 0)
					continue;
				best = home;
				bestFit = fit;
			}
			return best;
		}

		static bool IsOpen(Building_Normal_Residence home) => home.Ready && !home.IsOnFire;

		internal static void Abduct(Citizen_Civilian person)
		{
			person.HomeBuilding.Inhabitants.Remove(person.gameObject);
			person.HomeBuilding = null;
			WorldObjects.People.Remove(person);
			person.SetPersonActive(false);
			Leave(person, false);
		}

		static void Leave(Citizen_Civilian person, bool dust = true)
		{
			person.Job?.Quit();
			person.KeptAt?.Release(person);
			if (dust && !person.inBuilding && person.CurrentAction is not SpaceTrip)
				GroundImpact.Play(person.transform, Dust);
			WorldObjects.Targets.Remove(person.gameObject);
			Object.Destroy(person.gameObject);
		}
	}
}
