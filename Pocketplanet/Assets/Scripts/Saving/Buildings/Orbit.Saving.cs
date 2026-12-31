using System;
using System.Linq;
using PocketPlanet.Planet;
using Saving;

internal sealed partial class OrbitFleet
{
	internal void Save(SavedValues to)
	{
		var climbingSatellites = climbing.Where(flight => flight.Load == this).Select(flight => flight.Coord.Arc);
		to.Set("satellites", satellites.Select(satellite => frame.ToCoord(satellite.Position).Arc).Concat(climbingSatellites));
		Station.Save(to);
	}

	internal void Load(SavedValues from)
	{
		foreach (float arc in from.Numbers("satellites"))
			satellites.Add(new Satellite(frame, new PlanetCoord(arc, Altitude)));
		Station.Load(from);
	}
}

internal sealed partial class SpaceStation
{
	internal void Save(SavedValues to)
	{
		var docks = plan.TakenDocks();
		to.Set("stationArc", Arc);
		to.Set("docks", docks);
		to.Set("parts", docks.Select(dock => (int)plan.PartAt(dock)));
	}

	internal void Load(SavedValues from)
	{
		var docks = from.Wholes("docks");
		var parts = from.Wholes("parts");
		Arc = from.Number("stationArc");
		for (int i = 0; i < Math.Min(docks.Length, parts.Length); i++)
		{
			plan.Restore(docks[i], (StationPart)parts[i]);
			AddModule(docks[i]);
		}
		if (Exists)
			CoreChanged?.Invoke();
	}
}
