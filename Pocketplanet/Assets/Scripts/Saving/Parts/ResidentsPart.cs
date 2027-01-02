using System.Linq;
using Buildings;
using Citizens;
using Citizens.Jobs;
using PocketPlanet.Planet;
using UnityEngine;

namespace Saving
{
	/// <summary>Residents keep their identities, including any criminal affiliations.</summary>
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
				person.Crime?.Save(record, links);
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
			load.Attempt(KeepOldHappiness);
			load.Attempt(SettleHomeless);
		}

		// Older saves hold people without a home.
		static void SettleHomeless()
		{
			foreach (var person in WorldObjects.People.OfType<Citizen_Civilian>().ToArray())
				if (person != null && person.HomeBuilding == null)
					Rehousing.FindHomeOrLeave(person);
		}

		static void KeepOldHappiness()
		{
			var bank = Object.FindAnyObjectByType<BankEventHandler>();
			int morale = bank != null ? bank.LastMorale() : 0;
			var orbit = PlanetDistricts.Current?.Orbit;
			foreach (var person in WorldObjects.People.OfType<Citizen_Civilian>())
				if (person != null)
					person.mood.KeepOldHappiness(morale, orbit);
		}

		static void Load(SavedValues record, SavedLinks links)
		{
			var person = links.Of<Citizen_Civilian>(record);
			if (person == null)
				return;
			person.Load(record);
			CriminalRecord.Restore(person, record, links);
			person.LastWorkplace = links.Find<Building>(record, LastWorkplace);
			SavedJobs.LoadKept(person, record, links);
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
