using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

namespace Saving
{
	/// <summary>Gives everything its old plot back first, and only then finds new land for what no longer fits.</summary>
	internal sealed class PlotReservations
	{
		const float Nearby = 3f;
		readonly List<(PlanetOccupant Occupant, Footprint Footprint, SavedValues Record)> displaced = new();

		public static void Save(PlanetOccupant occupant, SavedValues to)
		{
			if (occupant.Placement is not { } plot)
				return;
			to.Set("row", plot.Row.ToString());
			to.Set("start", plot.Range.Start);
			to.Set("length", plot.Range.Length);
			to.Set("deep", plot.DeepFoundation);
			to.Set("mountain", plot.OnMountain);
			to.Set("overlaps", plot.Overlaps);
			to.Set("terrain", TerrainAt(plot).ToString());
		}

		public void Claim(PlanetOccupant occupant, Footprint footprint, SavedValues from)
		{
			var plot = Read(from);
			if (!SuitsPlanet(plot, from) || !occupant.Settle(plot))
				displaced.Add((occupant, footprint, from));
		}

		public void SettleDisplaced(CityLoad load)
		{
			foreach (var (occupant, footprint, record) in displaced)
			{
				var plot = Read(record);
				var found = Placement.FindNearestValid(footprint, plot.Range.Center, Nearby, plot.Row)
					?? Placement.FindAnywhere(footprint, plot.Range.Center);
				if (found.HasValue && occupant.Settle(found.Value))
					continue;
				load.Report($"no land left for {occupant.name}.");
				occupant.gameObject.SetActive(false);
				Object.Destroy(occupant.gameObject);
			}
			displaced.Clear();
		}

		static PlacementValidator Placement => PlanetHost.Active.Planet.Placement;

		static PlacementResult Read(SavedValues from) => new(PlacementReason.None, from.Choice("row", SurfaceRow.Front),
			new ArcRange(from.Number("start"), from.Number("length"), PlanetHost.Active.Planet.Frame.Circumference),
			from.Flag("deep"), from.Flag("mountain"), from.Flag("overlaps"));

		static bool SuitsPlanet(PlacementResult plot, SavedValues from) => plot.Range.Length > 0f
			&& from.Text("terrain") == TerrainAt(plot).ToString()
			&& (!plot.OnMountain || PlanetHost.Active.Planet.Surface.MountainAt(plot.Row, plot.Range.Center) != null);

		static TerrainKind TerrainAt(PlacementResult plot) =>
			PlanetHost.Active.Planet.Surface.Profile.TerrainAt(plot.Range.Center);
	}
}
