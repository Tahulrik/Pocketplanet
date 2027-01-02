using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

namespace Saving
{
	/// <summary>Buildings on their way to another plot. They are saved where they still stand.</summary>
	internal sealed class MovesPart : ISavedPart
	{
		public string Name => "Moves";

		public void Save(SavedSection to, SavedLinks links)
		{
			foreach (var move in Object.FindObjectsByType<BuildingMove>())
			{
				if (!move.Plot.IsReserved)
					continue;
				var record = to.AddRecord();
				links.Name(move.Destination, record);
				links.Refer(record, "building", move.GetComponent<Building>());
				record.Set("progress", move.Progress);
				PlotReservations.Save(move.Plot, record);
			}
		}

		public void Place(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			var building = load.Links.Find<Building>(record, "building");
			if (building == null)
				return;
			var stand = MoveStand.ForPlotOf(building);
			load.Links.Remember(stand, record);
			load.Plots.Claim(stand.Plot, MoveRules.FootprintOf(building), record);
		});

		public void Restore(SavedSection from, CityLoad load) => load.Each(from, record =>
		{
			var stand = load.Links.Of<MoveStand>(record);
			if (stand == null)
				return;
			var building = load.Links.Find<Building>(record, "building");
			if (building != null && building.Plot != null)
				building.ContinueMove(stand, record.Number("progress"));
			else
				Object.Destroy(stand.gameObject);
		});
	}
}
