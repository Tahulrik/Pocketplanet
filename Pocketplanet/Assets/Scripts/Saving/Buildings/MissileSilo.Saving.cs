using System.Collections.Generic;
using System.Linq;
using Buildings;
using PocketPlanet.Planet;
using Saving;

public partial class Building_PublicService_MissileSilo
{
	private protected override void SaveUpgrades(SavedValues to)
	{
		to.Set("core", Slots.IsExpanded);
		to.Set("bays", Slots.Bays);
		to.Set("parts", Slots.Parts.Select(part => (int)part));
		to.Set("rockets", Enumerable.Range(0, SiloSlots.Capacity).Select(slot => Rockets.ProgressAt(slot) ?? -1f));
		to.Set("missiles", Missiles.Count);
		if (PlanetDistricts.Current is { } districts)
			to.Set("crewed", crewed.Select(station => IndexOf(districts.Orbit.Stations.All, station)));
		if (work == null)
			return;
		to.Set("pending", underway.ToString());
		to.Set("bay", bayUnderWork);
		to.Set("work", work.Progress);
	}

	private protected override void LoadUpgrades(SavedValues from)
	{
		// Older saves only know whether the second bay is open.
		int bays = from.Whole("bays", from.Flag("core") ? 2 : 1);
		while (Slots.Bays < bays && Slots.CanExpand)
			OpenNextBay();
		var parts = from.Wholes("parts");
		for (int slot = 0; slot < parts.Length; slot++)
			Restore((SiloPart)parts[slot], slot);
		var rockets = from.Numbers("rockets");
		for (int slot = 0; slot < rockets.Length; slot++)
			if (rockets[slot] >= 0f)
				Pads.Resume(slot, rockets[slot]);
		// Before the work slots get their rules back.
		foreach (int station in from.Wholes("crewed"))
			if (Lounge != null && station >= 0 && station < SpaceStations.Limit)
				TakeOn(PlanetDistricts.Current.Orbit.Stations.All[station]);
	}

	static int IndexOf(IReadOnlyList<SpaceStation> stations, SpaceStation station)
	{
		for (int i = 0; i < stations.Count; i++)
			if (stations[i] == station)
				return i;
		return -1;
	}

	// The launch bay has its level back by now, so the stock fits. Older saves know no stock and get a full one.
	private protected override void ResumeWork(SavedValues from)
	{
		Missiles.Restore(from.Whole("missiles", Missiles.Capacity));
		if (!from.Has("pending"))
			return;
		Begin(from.Choice("pending", SiloUpgrade.Missiles), from.Whole("bay", 0));
		work.Resume(from.Number("work"));
	}

	// A spaceplane stands on what was a rocket pad.
	void Restore(SiloPart part, int slot)
	{
		bool plane = part == SiloPart.SpaceplanePad;
		Install(plane ? SiloPart.RocketPad : part);
		if (plane)
			FitSpaceplane(slot);
	}
}
