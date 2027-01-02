using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

namespace Saving
{
	/// <summary>Every finished building on the surface.</summary>
	internal sealed class BuildingsPart : ISavedPart
	{
		readonly GameHandler game;
		readonly BuildingCatalog catalog;

		public BuildingsPart(GameHandler game, BuildingCatalog catalog)
		{
			this.game = game;
			this.catalog = catalog;
		}

		public string Name => "Buildings";

		public void Save(SavedSection to, SavedLinks links)
		{
			foreach (var building in Object.FindObjectsByType<Building>())
			{
				// Without ground it is only a ruin, or the old house behind an upgrade.
				if (!building.TryGetComponent<PlanetOccupant>(out var occupant) || !occupant.IsReserved)
					continue;
				var record = to.AddRecord();
				links.Name(building, record);
				record.Set("prefab", BuildingCatalog.NameOf(building.gameObject));
				PlotReservations.Save(occupant, record);
				building.Save(record);
			}
		}

		public void Place(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			string name = record.Text("prefab");
			var prefab = catalog.Find(name == "AlienShip" && record.Has("hull") ? "Raider" : name);
			if (prefab == null)
			{
				load.Report($"there is no building called {record.Text("prefab")}.");
				return;
			}
			var building = Object.Instantiate(prefab).GetComponent<Building>();
			building.Prepare(record);
			load.Links.Remember(building, record);
			load.Plots.Claim(PlanetOccupant.On(building.gameObject, OccupantKind.Building), FootprintOf(prefab, record), record);
			WorldObjects.Targets.Add(building.gameObject);
		});

		// A house that is being made bigger already has the plot for it.
		Footprint FootprintOf(GameObject prefab, SavedValues record)
		{
			var now = PlanetFootprint.For(prefab);
			if (!record.Has("renovation") || catalog.Find(record.Text("renovation")) is not { } plan)
				return now;
			var later = PlanetFootprint.For(plan);
			return later.Width > now.Width ? later : now;
		}

		public void Restore(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			var building = load.Links.Of<Building>(record);
			if (building != null)
				building.Load(record, game);
		});
	}
}
