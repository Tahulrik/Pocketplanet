using System.Collections;
using System.Collections.Generic;
using PocketPlanet.Planet;

namespace Saving
{
	/// <summary>Turns the running game into a saved city and back. A new system needs one more part in this list.</summary>
	internal sealed class CityArchive
	{
		readonly List<ISavedPart> parts;
		readonly MissingBank missingBank;

		public CityArchive(GameHandler game)
		{
			var catalog = new BuildingCatalog();
			missingBank = new MissingBank(catalog);
			parts = new List<ISavedPart>
			{
				new PointsPart(game),
				new IncomePart(game),
				new ReservePart(game),
				new BuildingsPart(game, catalog),
				new MovesPart(),
				new SitesPart(game, catalog),
				new UndergroundPart(catalog),
				new OrbitPart(),
				new BankDayPart(),
				new ResidentsPart(game),
				new CriminalsPart(),
				new HeroPart(game),
				new GuestsPart(game),
				new TipsPart(game)
			};
		}

		public SavedCity Collect()
		{
			var city = new SavedCity();
			if (PlanetHost.Active != null && PlanetHost.Active.ClimateSeed is { } climate)
				city.AddSection("Landscape").Values.Set("climate", climate);
			var links = new SavedLinks();
			foreach (var part in parts)
				part.Save(city.AddSection(part.Name), links);
			return city;
		}

		/// <summary>Everything is placed at once, and gets its state after it has started.</summary>
		public IEnumerator Restore(SavedCity city, CityLoad load)
		{
			foreach (var part in parts)
				if (city.Find(part.Name) is { } section)
					load.Attempt(() => part.Place(section, load));
			load.Attempt(() => load.Plots.SettleDisplaced(load));
			load.Attempt(missingBank.Replace);
			yield return null;
			foreach (var part in parts)
				if (city.Find(part.Name) is { } section)
					load.Attempt(() => part.Restore(section, load));
		}
	}
}
