using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;

namespace Citizens.Jobs
{
	/// <summary>Every building that employs people.</summary>
	internal static class Workplaces
	{
		public static IEnumerable<Building> All()
		{
			foreach (var service in GameHandler.Instance.Finances.Services)
				if (Employs(service))
					yield return service;
			foreach (var station in EmergencyStation.All)
				if (Employs(station))
					yield return station;
			foreach (var office in Office.All)
				if (Employs(office))
					yield return office;
			foreach (var factory in Factory.ActiveFactories)
				if (Employs(factory))
					yield return factory;
			foreach (var attraction in AttractionBuilding.Active)
				if (Employs(attraction))
					yield return attraction;
			if (PlanetDistricts.Current is { } districts)
				foreach (var silo in districts.Orbit.Silos)
					if (Employs(silo))
						yield return silo;
			foreach (var plant in PlanetUtilities.For(PlanetHost.Active).Plants)
				if (Employs(plant))
					yield return plant;
		}

		/// <summary>Whether the player can decide about the work in this building.</summary>
		public static bool HasSlots(Building place) => LabourMarket.StaffNeeded && Employs(place) && place.Staff is { Posts: { Count: > 0 } };

		/// <summary>The post somebody gets when the player sends them there. Null when none has room.</summary>
		public static JobPost PostFor(Citizen_Civilian person, Building place)
		{
			JobPost best = null;
			foreach (var post in place.Staff.Posts)
				if (post.HasRoom && (best == null || Fit(person, post) > Fit(person, best)))
					best = post;
			return best;
		}

		static int Fit(Citizen_Civilian person, JobPost post) => post.Employs(person) ? 3
			: post.IsOpen && post.Team.Count == 0 ? 2
			: post.Team.Count == 0 ? 1 : 0;

		static bool Employs(Building place) => place != null && !place.IsAbandoned && place.Posts > 0;
	}
}
