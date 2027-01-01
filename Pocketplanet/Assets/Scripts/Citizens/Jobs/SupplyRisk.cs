using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;

namespace Citizens.Jobs
{
	/// <summary>Which service the city would lose by a choice of the player. Null when it keeps both.</summary>
	internal sealed class SupplyRisk
	{
		static readonly UtilityKind[] Services = { UtilityKind.Power, UtilityKind.Water };
		readonly JobPost closing;
		readonly Citizen_Civilian kept;
		readonly JobPost keeper;
		readonly Citizen_Civilian replaced;

		SupplyRisk(JobPost closing, Citizen_Civilian kept, JobPost keeper, Citizen_Civilian replaced = null)
		{
			this.closing = closing;
			this.kept = kept;
			this.keeper = keeper;
			this.replaced = replaced;
		}

		public static UtilityKind? OfClosing(JobPost post) =>
			post.IsClosed || post.Place is not UtilityPlant ? null : LostBy(new SupplyRisk(post, null, null));

		/// <summary>Everyone kept elsewhere is one fewer who could step in at a plant. Whoever they replace is one more.</summary>
		public static UtilityKind? OfKeeping(Citizen_Civilian person, JobPost at, Citizen_Civilian replaced) =>
			LostBy(new SupplyRisk(null, person, at, replaced));

		static UtilityKind? LostBy(SupplyRisk choice)
		{
			var before = new SupplyRisk(null, null, null).Lost();
			foreach (var service in choice.Lost())
				if (!before.Contains(service))
					return service;
			return null;
		}

		// Nobody can run two plants, so one person who could go to either is not enough.
		List<UtilityKind> Lost()
		{
			var lost = new List<UtilityKind>();
			var crew = new HashSet<Citizen_Civilian>();
			int supplied = 0;
			foreach (var service in Services)
			{
				if (PlanetUtilities.For(PlanetHost.Active).RunsAlone(service))
					continue;
				var plants = PlantsOf(service);
				if (plants.Count == 0)
					continue;
				if (AddCrew(crew, plants) && crew.Count > supplied)
					supplied++;
				else
					lost.Add(service);
			}
			return lost;
		}

		bool AddCrew(HashSet<Citizen_Civilian> crew, List<UtilityPlant> plants)
		{
			bool anyone = false;
			foreach (var person in WorldObjects.People)
				if (person is Citizen_Civilian resident && VitalPosts.CanCome(resident) && plants.Exists(plant => CouldRun(resident, plant)))
				{
					anyone = true;
					crew.Add(resident);
				}
			return anyone;
		}

		static List<UtilityPlant> PlantsOf(UtilityKind service)
		{
			var plants = new List<UtilityPlant>();
			foreach (var plant in PlanetUtilities.For(PlanetHost.Active).Plants)
				if (plant.Service == service && plant.Ready && plant.Staff is { IsClosed: false })
					plants.Add(plant);
			return plants;
		}

		bool CouldRun(Citizen_Civilian person, UtilityPlant plant)
		{
			if (IsShut(plant))
				return false;
			var post = person == kept ? keeper : person == replaced || person.KeptAt == closing ? null : person.KeptAt;
			return (post == null || post.Place == plant) && LabourMarket.ScoreOf(person, plant) > 0f;
		}

		bool IsShut(UtilityPlant plant)
		{
			foreach (var post in plant.Staff.Posts)
				if (post != closing && !post.IsClosed)
					return false;
			return true;
		}
	}
}
