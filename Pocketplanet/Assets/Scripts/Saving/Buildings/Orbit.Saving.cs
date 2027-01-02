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
		Stations.Save(to);
	}

	internal void Load(SavedValues from)
	{
		foreach (float arc in from.Numbers("satellites"))
			satellites.Add(new Satellite(frame, new PlanetCoord(arc, Altitude)));
		Stations.Load(from);
	}
}

internal sealed partial class SpaceStations
{
	internal void Save(SavedValues to)
	{
		for (int i = 0; i < Limit; i++)
			stations[i].Save(to, KeyOf(i));
	}

	internal void Load(SavedValues from)
	{
		for (int i = 0; i < Limit; i++)
			stations[i].Load(from, KeyOf(i));
	}

	// The first keeps the names it had when there was only one.
	static string KeyOf(int station) => station == 0 ? "" : (station + 1).ToString();
}

internal sealed partial class SpaceStation
{
	internal void Save(SavedValues to, string key)
	{
		var docks = plan.TakenDocks();
		to.Set("stationArc" + key, Arc);
		to.Set("docks" + key, docks);
		to.Set("parts" + key, docks.Select(dock => (int)plan.PartAt(dock)));
		to.Set("charges" + key, docks.Select(Modules.ChargeAt));
	}

	internal void Load(SavedValues from, string key)
	{
		var docks = from.Wholes("docks" + key);
		var parts = from.Wholes("parts" + key);
		var charges = from.Numbers("charges" + key);
		Arc = from.Number("stationArc" + key);
		for (int i = 0; i < Math.Min(docks.Length, parts.Length); i++)
		{
			plan.Restore(docks[i], (StationPart)parts[i]);
			AddModule(docks[i], i < charges.Length ? charges[i] : 0f);
		}
		if (Exists)
			CoreChanged?.Invoke();
	}
}
