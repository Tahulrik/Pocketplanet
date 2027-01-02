using System.Collections.Generic;
using System.Linq;
using Citizens;
using Citizens.Actions;
using Citizens.Jobs;
using UnityEngine;

/// <summary>The work slots of the space stations whose crew flies from here.</summary>
public partial class Building_PublicService_MissileSilo
{
	readonly List<SpaceStation> crewed = new();

	internal override int Posts => crewed.Count * SpaceStation.Posts;
	internal IReadOnlyList<SpaceStation> Crewed => crewed;
	internal override IEnumerable<GameObject> Hidden => base.Hidden.Union(Travellers().Select(trip => trip.Self.gameObject));

	internal void TakeOn(SpaceStation station)
	{
		if (!crewed.Contains(station))
			crewed.Add(station);
		station.Base = this;
		RefreshCondition();
	}

	/// <summary>Only the posts of this station go, so the other one keeps its crew.</summary>
	internal void GiveUp(SpaceStation station)
	{
		int index = crewed.IndexOf(station);
		if (index < 0)
			return;
		Staff?.Remove(index * SpaceStation.Posts, SpaceStation.Posts);
		crewed.RemoveAt(index);
		station.Base = null;
		RefreshCondition();
	}

	/// <summary>The station somebody with this job works on.</summary>
	internal SpaceStation StationOf(Job job)
	{
		int index = Staff?.IndexOf(job.Post) ?? -1;
		return index < 0 || index >= Posts ? null : crewed[index / SpaceStation.Posts];
	}

	internal bool HasCrewFor(SpaceStation station)
	{
		int first = crewed.IndexOf(station) * SpaceStation.Posts;
		if (first < 0 || Staff == null)
			return false;
		for (int i = first; i < first + SpaceStation.Posts && i < Staff.Posts.Count; i++)
			if (Staff.Posts[i].Worker != null)
				return true;
		return false;
	}

	internal override CitizenAction CommuteFor(Job job) => Lounge != null && Lounge.AcceptsCrew(job) ? Lounge.Book(job.Person, job) : null;

	internal override void ResumeDuty(Job job)
	{
		if (StationOf(job) is { Exists: true } station)
			station.Receive(new SpaceTrip(job.Person, this, job));
		else
			base.ResumeDuty(job);
	}

	void LoseCrew()
	{
		for (int i = crewed.Count - 1; i >= 0; i--)
			GiveUp(crewed[i]);
		PlanetDistricts.Current?.Orbit.BringHome(this);
	}

	IEnumerable<SpaceTrip> Travellers()
	{
		foreach (var port in ports)
			if (port != null)
				foreach (var trip in port.Passengers)
					if (trip.Exists)
						yield return trip;
		if (PlanetDistricts.Current is not { } districts)
			yield break;
		foreach (var station in districts.Orbit.Stations.All)
			foreach (var trip in station.Cabin.Aboard)
				if (trip.Silo == this && trip.Exists)
					yield return trip;
	}
}
