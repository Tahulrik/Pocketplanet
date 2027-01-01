using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>Knows what there is to see around a person.</summary>
	internal static class Sights
	{
		const float Stroll = 4f;
		const float SunsetChance = .4f;
		const float JustOffshore = .05f;
		const float SightWidth = .1f;

		static readonly List<Attraction> found = new();
		static PlanetHost host;
		static TreeGrove grove;
		static Wildlife wildlife;

		/// <summary>A place to look at something within a short walk, or null.</summary>
		internal static Viewpoint Near(CitizenBehaviour person)
		{
			if (Reach.Land == null)
				return null;
			Refresh();
			var sun = new LowSun(Daylight.For(host), person.transform.position);
			if (sun.IsThere && Random.value < SunsetChance)
				return Viewpoint.Of(sun, person);
			var kinds = new List<System.Action<float>> { AddTrees, AddAnimals, AddShops, AddShores };
			float here = Reach.ArcOf(person);
			// A kind first, so a forest doesn't keep everyone from the sea.
			while (kinds.Count > 0)
			{
				int pick = Random.Range(0, kinds.Count);
				found.Clear();
				kinds[pick](here);
				kinds.RemoveAt(pick);
				if (found.Count > 0 && Viewpoint.Of(found[Random.Range(0, found.Count)], person) is { } view)
					return view;
			}
			return null;
		}

		static void Refresh()
		{
			if (host == PlanetHost.Active && host != null)
				return;
			host = PlanetHost.Active;
			grove = host.GetComponentInChildren<TreeGrove>();
			wildlife = host.GetComponentInChildren<Wildlife>();
		}

		static void Add(Attraction sight, float here, SurfaceRow? row = null)
		{
			if (sight.IsThere && Reach.Land.Walk(here, sight.Arc) <= Stroll && !IsHidden(row, sight.Arc))
				found.Add(sight);
		}

		// Behind a building of a layer further to the front.
		static bool IsHidden(SurfaceRow? row, float arc)
		{
			var spot = ArcRange.Centered(arc, SightWidth, Reach.Frame.Circumference);
			foreach (var nearer in SurfaceRows.FrontToBack)
			{
				if (row == null || nearer == row)
					return false;
				if (!host.Planet.Surface.Row(nearer).IsFree(spot))
					return true;
			}
			return false;
		}

		static void AddTrees(float here)
		{
			if (grove == null)
				return;
			foreach (var (tree, row) in grove.Trees)
				Add(new TreeSight(tree), here, row);
		}

		static void AddAnimals(float here)
		{
			if (wildlife == null || wildlife.Flock == null)
				return;
			foreach (var animal in wildlife.Flock.Critters)
				Add(new AnimalSight(animal), here, animal.Row);
		}

		static void AddShops(float here)
		{
			foreach (var service in GameHandler.Instance.Finances.Services)
				if (service != null && service is Building_Normal_Service_Store or Building_Normal_Service_Restaurant)
					Add(new ShopWindow(service), here);
		}

		static void AddShores(float here)
		{
			var ground = Reach.Land.Within(here, Stroll);
			for (int side = -1; side <= 1; side += 2)
			{
				var sea = new SeaView(ground.Center + side * (ground.Length / 2f + JustOffshore));
				if (sea.IsThere)
					found.Add(sea);
			}
		}
	}
}
