using System.Linq;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

namespace Saving
{
	/// <summary>Cities from before the bank was indestructible may have lost it, and it can't be built, so they get a new one.</summary>
	internal sealed class MissingBank
	{
		const string Bank = "Building_Small_Bank";
		readonly BuildingCatalog catalog;

		public MissingBank(BuildingCatalog catalog) => this.catalog = catalog;

		public void Replace()
		{
			if (Object.FindAnyObjectByType<Building_Normal_Service_Bank>() != null || IsBeingBuilt())
				return;
			var ground = Object.FindAnyObjectByType<CityGround>().transform.position;
			var bank = Object.Instantiate(catalog.Find(Bank), ground, Quaternion.identity);
			if (PlanetOccupant.On(bank, OccupantKind.Building).SettleOnNearestValidSpot(PlanetFootprint.For(bank)))
			{
				WorldObjects.Targets.Add(bank);
				return;
			}
			Debug.LogWarning("The city has no bank, and no land for a new one.");
			bank.SetActive(false);
			Object.Destroy(bank);
		}

		static bool IsBeingBuilt() => Object.FindObjectsByType<Building_ConstructionSite>()
			.Any(site => site.IsUnfinished && site.buildingPrefab.TryGetComponent<Building_Normal_Service_Bank>(out _));
	}
}
