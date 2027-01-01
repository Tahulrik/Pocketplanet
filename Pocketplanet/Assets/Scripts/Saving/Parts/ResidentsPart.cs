using System.Linq;
using Buildings;
using Citizens;
using Citizens.Jobs;
using PocketPlanet.Planet;
using UnityEngine;

namespace Saving
{
	/// <summary>Everyone who lives in the city. Criminals, crews and monsters come and go, so they are not remembered.</summary>
	internal sealed class ResidentsPart : ISavedPart
	{
		const string LastWorkplace = "lastWork";
		readonly GameHandler game;
		readonly SavedLooks looks;

		public ResidentsPart(GameHandler game)
		{
			this.game = game;
			looks = new SavedLooks(new CitizenWardrobe(CitizenManager.instance));
		}

		public string Name => "Residents";

		public void Save(SavedSection to, SavedLinks links)
		{
			foreach (var person in WorldObjects.People.OfType<Citizen_Civilian>())
			{
				if (person == null)
					continue;
				var record = to.AddRecord();
				links.Name(person, record);
				record.Set("arc", Reach.Land.Shore(Reach.ArcOf(person)));
				links.Refer(record, "home", person.HomeBuilding);
				links.Refer(record, "site", Rehousing.Current.AwaitedBy(person));
				looks.Save(person.GetComponent<Citizen>(), record);
				links.Refer(record, LastWorkplace, person.LastWorkplace);
				SavedJobs.SaveKept(person, record, links);
				SavedJobs.Save(person, record, links);
				person.Save(record);
			}
		}

		public void Place(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			var home = load.Links.Find<Building>(record, "home");
			var body = Object.Instantiate(PersonPrefab);
			var person = body.AddComponent<Citizen_Civilian>();
			person.AwaitsSavedState = true;
			body.transform.position = PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(record.Number("arc"), 0f));
			WorldObjects.People.Add(person);
			WorldObjects.Targets.Add(body);
			load.Links.Remember(person, record);
			if (home != null)
			{
				person.HomeBuilding = home;
				home.Inhabitants.Add(body);
			}
			looks.Load(body.GetComponent<Citizen>(), record);
		});

		public void Restore(SavedSection from, CityLoad load)
		{
			load.Each(from, record => Load(record, load.Links));
			foreach (var record in from.Records.OrderBy(SavedJobs.IsRelief))
				load.Attempt(() => Employ(record, load.Links));
			load.Attempt(KeepLiveMoods);
		}

		static void KeepLiveMoods()
		{
			var bank = Object.FindAnyObjectByType<BankEventHandler>();
			int budget = bank != null ? bank.LastMorale() : 0;
			int orbit = PlanetDistricts.Current?.Orbit.Bonus ?? 0;
			foreach (var person in WorldObjects.People.OfType<Citizen_Civilian>())
				if (person != null)
					person.mood.KeepLiveMoods(budget, orbit);
		}

		static void Load(SavedValues record, SavedLinks links)
		{
			var person = links.Of<Citizen_Civilian>(record);
			if (person == null)
				return;
			person.Load(record);
			person.LastWorkplace = links.Find<Building>(record, LastWorkplace);
			SavedJobs.LoadKept(person, record, links);
			if (person.HomeBuilding == null)
				Rehousing.Current.LetWait(person, links.Find<Building_ConstructionSite>(record, "site"));
		}

		static void Employ(SavedValues record, SavedLinks links)
		{
			var person = links.Of<Citizen_Civilian>(record);
			if (person == null)
				return;
			SavedJobs.Load(person, record, links);
			person.Resume(record);
		}

		GameObject PersonPrefab => game.SmallHouses[0].GetComponent<Building>().personPrefab;
	}
}
