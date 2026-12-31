using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

namespace Saving
{
	/// <summary>Buildings under construction, new ones and upgraded homes.</summary>
	internal sealed class SitesPart : ISavedPart
	{
		readonly GameHandler game;
		readonly BuildingCatalog catalog;

		public SitesPart(GameHandler game, BuildingCatalog catalog)
		{
			this.game = game;
			this.catalog = catalog;
		}

		public string Name => "Construction sites";

		public void Save(SavedSection to, SavedLinks links)
		{
			foreach (var site in Object.FindObjectsByType<Building_ConstructionSite>())
			{
				if (!site.IsUnfinished || !site.TryGetComponent<PlanetOccupant>(out var occupant) || !occupant.IsReserved)
					continue;
				var record = to.AddRecord();
				links.Name(site, record);
				record.Set("prefab", BuildingCatalog.NameOf(site.buildingPrefab));
				PlotReservations.Save(occupant, record);
				site.Save(record);
			}
		}

		public void Place(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			var prefab = catalog.Find(record.Text("prefab"));
			if (prefab == null)
			{
				load.Report($"there is no building called {record.Text("prefab")}.");
				return;
			}
			var site = game.ConstructionHandler.CreateConstructionSite(prefab);
			site.Load(record, game);
			load.Links.Remember(site, record);
			load.Plots.Claim(PlanetOccupant.On(site.gameObject, OccupantKind.ConstructionSite), PlanetFootprint.For(prefab), record);
		});

		public void Restore(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			var site = load.Links.Of<Building_ConstructionSite>(record);
			if (site != null)
				site.ShowProgress();
		});
	}
}
