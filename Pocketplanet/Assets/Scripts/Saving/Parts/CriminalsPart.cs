using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

namespace Saving
{
	internal sealed class CriminalsPart : ISavedPart
	{
		public string Name => "Criminals";

		public void Save(SavedSection to, SavedLinks links)
		{
			foreach (var person in WorldObjects.People)
			{
				if (person == null)
					continue;
				SavedValues record;
				if (person is Citizen_Criminal criminal)
				{
					record = to.AddRecord();
					links.Name(person, record);
					links.Refer(record, "base", person.HomeBuilding);
					record.Set("mafia", criminal is Citizen_Criminal_Mafia);
					record.Set("arc", Reach.Land.Shore(Reach.ArcOf(person)));
					record.Set("rest", criminal.Rest);
					criminal.Offences.Save(record, "crimeUses");
				}
				else if (person is Citizen_Civilian { Crime: not null } &&
					(person.committedCrime || person.stats.CurrentStatus == Status.Arrested))
				{
					record = to.AddRecord();
					links.Refer(record, "resident", person);
				}
				else
					continue;
				record.Set("wanted", person.committedCrime || person.stats.CurrentStatus == Status.Arrested);
				if (person.stats.CurrentStatus == Status.Arrested)
					SaveCell(person, links, record);
			}
		}

		static void SaveCell(CitizenBehaviour person, SavedLinks links, SavedValues record)
		{
			foreach (var station in EmergencyStation.All)
			{
				if (station is not Building_PublicService_PoliceStation police || police == null)
					continue;
				float remaining = police.Guests.TimeLeft(person);
				if (remaining <= 0)
					continue;
				links.Refer(record, "cell", station);
				record.Set("remaining", remaining);
				return;
			}
		}

		public void Place(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			if (record.Has("resident"))
				return;
			var home = load.Links.Find<Building>(record, "base");
			var source = home != null ? home : GameHandler.Instance.SmallHouses[0].GetComponent<Building>();
			Citizen_Criminal criminal = record.Flag("mafia")
				? Citizen_Criminal_Mafia.SpawnAt(source) : Citizen_Criminal_Robber.SpawnAt(source);
			criminal.HomeBuilding = home;
			criminal.transform.position = PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(record.Number("arc"), 0));
			load.Links.Remember(criminal, record);
		});

		public void Restore(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			CitizenBehaviour person = record.Has("resident") ? load.Links.Find<Citizen_Civilian>(record, "resident")
				: load.Links.Of<Citizen_Criminal>(record);
			if (person == null)
				return;
			if (person is Citizen_Criminal)
				person.Offences.Load(record, "crimeUses");
			if (load.Links.Find<Building_PublicService_PoliceStation>(record, "cell") is { } police)
			{
				person.stats.CurrentStatus = Status.Arrested;
				person.transform.position = police.transform.position;
				police.Guests.AdmitFor(person, record.Number("remaining"));
			}
			else if (person is Citizen_Criminal criminal)
				criminal.Resume(record.Number("rest"), record.Flag("wanted"));
			else if (person is Citizen_Civilian resident && resident.Sickness == null)
				ResidentOffence.ResumeChase(resident);
		});
	}
}
