using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// Finds a new home for residents who lost theirs. They walk or ride there, or appear there once nobody can see them.
	internal sealed class Rehousing : MonoBehaviour
	{
		const float Interval = .5f;
		readonly List<HomeSeeker> seekers = new();
		readonly Dictionary<Building_Normal_Residence, int> openings = new();
		float elapsed;

		internal static Rehousing Current { get; private set; }

		void Awake() => Current = this;

		void OnDestroy()
		{
			if (Current == this)
				Current = null;
		}

		/// <summary>This person has just lost their home.</summary>
		public void Displace(Citizen_Civilian person)
		{
			person.mood.Suffer(HappinessRules.LostHome);
			FindHomeFor(person);
		}

		void FindHomeFor(Citizen_Civilian person)
		{
			person.HomeBuilding = null;
			seekers.RemoveAll(seeker => seeker.Person == person);
			seekers.Add(new HomeSeeker(person));
		}

		/// <summary>For somebody who has a home again by other means.</summary>
		public void Forget(Citizen_Civilian person) => seekers.RemoveAll(seeker => seeker.Person == person);

		/// <summary>The site somebody waits for because their new home is built there.</summary>
		public Building_ConstructionSite AwaitedBy(Citizen_Civilian person) => seekers.Find(seeker => seeker.Person == person)?.Site;

		public void LetWait(Citizen_Civilian person, Building_ConstructionSite site)
		{
			FindHomeFor(person);
			seekers[^1].Site = site;
		}

		public void Return(Building_ConstructionSite site, Building_Normal_Residence home)
		{
			foreach (var seeker in seekers)
				if (seeker.Site == site)
				{
					seeker.Site = null;
					if (home.Vacancies > 0)
						seeker.Promised = home;
				}
		}

		public void Offer(Building_Normal_Residence home)
		{
			foreach (var seeker in seekers)
				if (home.Vacancies <= 0)
					return;
				else if (seeker.Site == null && !seeker.HasPromise)
					seeker.Promised = home;
		}

		public bool IsPromised(Citizen_Civilian person, Building_Normal_Residence home) =>
			seekers.Exists(seeker => seeker.Person == person && seeker.Promised == home);

		public int PromisedPlaces(Building_Normal_Residence home)
		{
			int places = 0;
			foreach (var seeker in seekers)
				if (seeker.Person != null && seeker.Promised == home)
					places++;
			return places;
		}

		void Update()
		{
			elapsed += Time.deltaTime;
			if (elapsed < Interval)
				return;
			elapsed = 0;
			seekers.RemoveAll(seeker => seeker.Person == null);
			if (seekers.Count > 0 && PlanetHost.Active != null)
				Settle();
		}

		void Settle()
		{
			FindOpenings();
			for (int i = seekers.Count - 1; i >= 0; i--)
				if (seekers[i].Site == null && TryMove(seekers[i]))
					seekers.RemoveAt(i);
		}

		void FindOpenings()
		{
			openings.Clear();
			foreach (var home in Building_Normal_Residence.All)
				if (IsOpen(home) && home.Vacancies is > 0 and var places)
					openings[home] = places;
		}

		bool TryMove(HomeSeeker seeker)
		{
			UpdatePromise(seeker);
			if (!seeker.HasPromise || !IsOpen(seeker.Promised) || !seeker.IsFree)
				return false;
			bool walking = CanTravel(seeker.Person, seeker.Promised);
			if (!walking && (Camera.main == null || seeker.IsVisible(Camera.main)))
				return false;
			seeker.MoveIn(walking);
			return true;
		}

		void UpdatePromise(HomeSeeker seeker)
		{
			if (seeker.HasPromise && !IsOpen(seeker.Promised) && !seeker.Promised.fromConstruction)
				seeker.Promised = null;
			if (openings.Count == 0 || seeker.HasPromise && CanTravel(seeker.Person, seeker.Promised))
				return;
			var home = FindHome(seeker.Person, connectedOnly: seeker.HasPromise);
			if (home == null)
				return;
			seeker.Promised = home;
			if (--openings[home] == 0)
				openings.Remove(home);
		}

		Building_Normal_Residence FindHome(Citizen_Civilian person, bool connectedOnly)
		{
			Building_Normal_Residence best = null;
			bool bestConnected = false;
			float bestDistance = float.PositiveInfinity;
			foreach (var home in openings.Keys)
			{
				bool connected = CanTravel(person, home);
				if (connectedOnly && !connected)
					continue;
				float distance = (home.transform.position - person.transform.position).sqrMagnitude;
				if (best != null && (bestConnected && !connected || bestConnected == connected && distance >= bestDistance))
					continue;
				best = home;
				bestConnected = connected;
				bestDistance = distance;
			}
			return best;
		}

		static bool IsOpen(Building_Normal_Residence home) => home.TakesResidents && !home.IsOnFire;

		static bool CanTravel(Citizen_Civilian person, Building home) =>
			Reach.Connected(person, home);
	}
}
