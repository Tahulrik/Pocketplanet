using UnityEngine;

namespace Saving
{
	/// <summary>Bunkers, vaults, generators and the tunnels between bunkers.</summary>
	internal sealed class UndergroundPart : ISavedPart
	{
		const string Tunnel = "Tunnel";
		readonly BuildingCatalog catalog;

		public UndergroundPart(BuildingCatalog catalog) => this.catalog = catalog;

		public string Name => "Underground";

		// Bunkers come before the tunnels that need them.
		public void Save(SavedSection to, SavedLinks links)
		{
			if (PlanetDistricts.Current is not { } city)
				return;
			foreach (var room in Object.FindObjectsByType<BuriedBuilding>())
			{
				var record = to.AddRecord();
				links.Name(room, record);
				record.Set("kind", room.GetType().Name);
				room.Save(record);
			}
			foreach (var passage in city.Network.Passages)
			{
				var record = to.AddRecord();
				record.Set("kind", Tunnel);
				links.Refer(record, "from", passage.A);
				links.Refer(record, "to", passage.B);
				record.Set("open", passage.Open);
			}
		}

		public void Place(SavedSection from, CityLoad load) { }

		public void Restore(SavedSection from, CityLoad load)
		{
			if (PlanetDistricts.Current is not { } city)
				return;
			load.Each(from, record =>
			{
				if (record.Text("kind") == Tunnel)
					Link(city.Network, record, load);
				else
					Dig(city, record, load);
			});
		}

		void Dig(PlanetDistricts city, SavedValues record, CityLoad load)
		{
			var prefab = catalog.Find(record.Text("kind"));
			var room = prefab != null ? city.Dig(prefab.GetComponent<BuriedBuilding>(), record.Number("arc")) : null;
			if (room == null)
			{
				load.Report($"no room underground for a {record.Text("kind")}.");
				return;
			}
			load.Links.Remember(room, record);
			room.Load(record);
		}

		static void Link(ShelterNetwork network, SavedValues record, CityLoad load)
		{
			var first = load.Links.Find<Bunker>(record, "from");
			var second = load.Links.Find<Bunker>(record, "to");
			if (!network.Link(first, second))
			{
				load.Report("a tunnel no longer fits.");
				return;
			}
			if (!record.Flag("open"))
				network.Tunnels[^1].Toggle();
		}
	}
}
