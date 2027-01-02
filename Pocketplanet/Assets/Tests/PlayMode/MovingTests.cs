#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	/// <summary>A building goes to another plot and stays the same building.</summary>
	public class MovingTests : TownTest
	{
		static PlacementValidator Placement => PlanetHost.Active.Planet.Placement;

		static PlacementResult? PlotOf(Component building) => Get<PlacementResult?>(building, "Plot");
		static object MoveOf(Component building) => Get<object>(building, "Move");
		static int Stands => Object.FindObjectsByType(GameType("Buildings.MoveStand")).Length;

		static Footprint FootprintOf(Component building) => (Footprint)Call(GameType("Buildings.MoveRules"), "FootprintOf", building);

		PlacementResult FreePlotFor(Component building, float near) =>
			Placement.FindAnywhere(FootprintOf(building), ArcRange.Wrap(near, Frame.Circumference)).Value;

		bool Move(Component building, PlacementResult plot)
		{
			Call(Game, "AddGamePoints", 10);
			return (bool)Call(building, "TryMove", plot, Game);
		}

		static IEnumerator Arrive(Component building)
		{
			Set(MoveOf(building), "worked", 1000f);
			yield return Until(() => MoveOf(building) == null, 5, "It never arrived");
			yield return null;
			yield return null;
		}

		IEnumerator MoveTo(Component building, PlacementResult plot)
		{
			Assert.IsTrue(Move(building, plot));
			yield return Arrive(building);
			Assert.AreEqual(plot.Range.Center, ArcOf(building), .01f);
		}

		[UnityTest]
		public IEnumerator AHomeMoves_WithItsResidentsRoomsAndHealth()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			Call(Home, "TakeDamage", 5f);
			foreach (var room in Get<IEnumerable>(Home, "InteriorRooms"))
				Call(room, "RaiseTo", 2);
			yield return Until(() => Get<int>(Home, "Vacancies") == 0, 5, "Nobody took the place the better bedroom adds");
			float health = Get<float>(Home, "Health");
			var residents = Get<List<GameObject>>(Home, "Inhabitants").ToArray();
			var old = PlotOf(Home).Value;
			var plot = FreePlotFor(Home, old.Range.Center + 4f);
			Assert.IsTrue(Move(Home, plot));
			yield return null;
			Assert.AreEqual(2, Stands, "Both places need scaffolding");
			Assert.IsTrue(Get<bool>(Home, "IsOperational"), "It keeps working while it waits");
			Assert.AreEqual(old.Range.Center, ArcOf(Home), .01f);
			Assert.IsFalse(Placement.Check(FootprintOf(Home), old.Range.Center, old.Row).IsValid, "The old plot was given away");
			Assert.IsFalse(Placement.Check(FootprintOf(Home), plot.Range.Center, plot.Row).IsValid, "The new plot isn't kept free");
			yield return Arrive(Home);
			Assert.AreEqual(plot.Range.Center, ArcOf(Home), .01f);
			Assert.AreEqual(health, Get<float>(Home, "Health"), .01f);
			CollectionAssert.AreEqual(residents, Get<List<GameObject>>(Home, "Inhabitants"));
			Assert.IsTrue(Get<IEnumerable>(Home, "InteriorRooms").Cast<object>().All(room => Get<int>(room, "Level") == 2));
			Assert.IsTrue(Get<bool>(Home, "IsOperational"));
			Assert.IsTrue(Placement.Check(FootprintOf(Home), old.Range.Center, old.Row).IsValid, "The old plot is still taken");
			yield return Until(() => Stands == 0, 20, "The scaffolding never came down");
		}

		[UnityTest]
		public IEnumerator ABuilding_GoesToAnotherLayer()
		{
			var style = Home.GetComponent<RowDepthStyle>();
			var back = style.Row == SurfaceRow.Back ? SurfaceRow.Middle : SurfaceRow.Back;
			var footprint = FootprintOf(Home);
			var plot = Enumerable.Range(0, 400).Select(i => ArcRange.Wrap(ArcOf(Home) + i * .2f, Frame.Circumference))
				.Select(arc => Placement.CheckPointedAt(footprint, arc, back)).First(one => one.IsValid && one.Row == back);
			yield return MoveTo(Home, plot);
			Assert.AreEqual(back, style.Row);
			Assert.AreEqual(back, PlotOf(Home).Value.Row);
		}

		[UnityTest]
		public IEnumerator PeopleInside_MoveAlongOnTheGround()
		{
			yield return Until(() => Get<List<GameObject>>(Home, "PeopleInside").Count > 0, 90);
			var inside = Get<List<GameObject>>(Home, "PeopleInside").ToArray();
			yield return MoveTo(Home, FreePlotFor(Home, ArcOf(Home) + 4f));
			foreach (var person in inside.Where(one => one != null && Get<List<GameObject>>(Home, "PeopleInside").Contains(one)))
			{
				Assert.AreEqual(0f, HeightOf(person.transform), .05f);
				Assert.Less(ArcRange.Distance(ArcOf(person.transform), ArcOf(Home), Frame.Circumference), .5f);
			}
		}

		[UnityTest]
		public IEnumerator ARestingCrew_MovesAlong()
		{
			yield return Build(FireStation, Middle(Here) - 3f);
			var station = Made;
			var member = (GameObject)Call(station, "Recruit");
			Get<List<GameObject>>(station, "Resting").Add(member);
			yield return MoveTo(station, FreePlotFor(station, ArcOf(station) + 4f));
			Assert.AreEqual(ArcOf(station), ArcOf(member.transform), .5f);
		}

		[UnityTest]
		public IEnumerator ABuildingLostHalfway_FreesItsNewPlot()
		{
			var plot = FreePlotFor(Home, ArcOf(Home) + 4f);
			var footprint = FootprintOf(Home);
			Assert.IsTrue(Move(Home, plot));
			yield return null;
			Call(Home, "Kill");
			yield return null;
			Assert.IsTrue(Placement.Check(footprint, plot.Range.Center, plot.Row).IsValid, "The new plot is still taken");
			var saved = Call(Call(Make("Saving.CityArchive", Game), "Collect"), "Find", "Moves");
			Assert.IsTrue(saved == null || Get<IList>(saved, "records").Count == 0, "The lost move is saved");
			yield return Until(() => Stands == 0, 5, "The scaffolding stays behind");
		}

		[UnityTest]
		public IEnumerator NothingMoves_OntoTakenGroundOrWhileItBurnsOrMovesAlready()
		{
			var taken = Placement.Check(FootprintOf(Home), ArcOf(Home), PlotOf(Home).Value.Row);
			Assert.IsFalse(Move(Home, taken));
			var plot = FreePlotFor(Home, ArcOf(Home) + 4f);
			Call(Home, "StartFire");
			Assert.IsFalse(Move(Home, plot));
			Call(Home, "StopFire");
			Assert.IsTrue(Move(Home, plot));
			Assert.IsFalse(Move(Home, FreePlotFor(Home, ArcOf(Home) - 4f)));
			yield return null;
		}

		[UnityTest]
		public IEnumerator TheBank_StaysTheTreasurysBank()
		{
			Component Treasurer() => Get<Component>(Get<object>(Game, "Treasury"), "Bank");
			if (Treasurer() == null)
				yield return Build("Building_Small_Bank", Middle(Here) + 1.5f);
			var bank = Treasurer();
			Assert.IsTrue(Move(bank, FreePlotFor(bank, ArcOf(bank) + 4f)));
			Assert.AreSame(bank, Treasurer());
			yield return Arrive(bank);
			Assert.AreSame(bank, Treasurer());
		}

		[UnityTest]
		public IEnumerator ASubwayStation_ServesItsNewPlace()
		{
			yield return Build("SubwayStation", Middle(Here) - 2);
			var station = Made;
			var network = Get<TransitNetwork>(District("Subway"), "Network");
			yield return Until(() => network.Stops.Count == 1, 2);
			yield return MoveTo(station, FreePlotFor(station, ArcOf(station) + 3f));
			yield return Until(() => network.Stops.Count == 1, 2);
			Assert.AreEqual(ArcOf(station), network.Stops[0].Street, .01f);
		}

		[UnityTest]
		public IEnumerator AHarbor_SailsFromItsNewPlace()
		{
			yield return Build("Harbor", Shores(Here)[1] - .5f);
			var harbor = Made;
			yield return Build("Harbor", Shores(There)[1] - .5f);
			object Route() => Call(District("Transit"), "RouteOf", harbor);
			yield return Until(() => Route() != null, 2);
			yield return MoveTo(harbor, FreePlotFor(harbor, Shores(Here)[0] + .5f));
			yield return Until(() => Route() is { } route && Call(route, "StopOf", harbor) is TransitStop stop
				&& Mathf.Abs(stop.Street - ArcOf(harbor)) < .01f, 240, "No ship comes to the new place");
		}

		[UnityTest]
		public IEnumerator ABridge_ClosesTheOldSeaAndCrossesTheNewOne()
		{
			yield return Place(Prefab("Bridge"), ArcRange.Wrap(Shores(Here)[1] + 2f, Frame.Circumference));
			var bridge = Made;
			var roads = Get<LandMap>(GameType("Citizens.Reach"), "Roads");
			float here = Shores(Here)[1];
			float before = Shores(Here)[0];
			Assert.IsTrue(roads.SameLand(here, Far(here, 1f)));
			yield return MoveTo(bridge, Placement.Check(FootprintOf(bridge), ArcRange.Wrap(before - 1f, Frame.Circumference)));
			Assert.IsFalse(roads.SameLand(here, Far(here, 1f)), "The old sea is still crossed");
			Assert.IsTrue(roads.SameLand(before, Far(before, -1f)), "The new sea isn't crossed");
		}

		// The land behind the sea that starts at this shore.
		float Far(float shore, float step)
		{
			float arc = ArcRange.Wrap(shore + step * .2f, Frame.Circumference);
			while (Land.IsSea(arc))
				arc = ArcRange.Wrap(arc + step * .1f, Frame.Circumference);
			return ArcRange.Wrap(arc + step * .2f, Frame.Circumference);
		}

		[UnityTest]
		public IEnumerator AResort_KeepsItsKindAndOpensItsNewGrounds()
		{
			var prefab = Resources.Load<GameObject>("Buildings/Landmarks/Resort");
			yield return Place(prefab, Shores(Here)[1] - .5f);
			var resort = Made;
			if (Get<object>(resort, "Kind").ToString() != "Beach")
				Assert.Ignore("A mountain stands at this shore");
			var inland = Enumerable.Range(0, 400).Select(i => i * .2f).Where(arc => arc < Frame.Circumference)
				.Select(arc => Placement.Check(FootprintOf(resort), arc))
				.First(plot => plot.IsValid && plot.OnMountain);
			Assert.IsFalse(Move(resort, inland), "It would become another resort");
			int parts = resort.GetComponentsInChildren<SpriteRenderer>().Length;
			var beach = Placement.Check(FootprintOf(resort), Shores(Here)[0] + .5f);
			if (!beach.IsValid || beach.OnMountain)
				Assert.Ignore("The other shore is no beach");
			yield return MoveTo(resort, beach);
			Assert.IsTrue(Get<bool>(resort, "Open"));
			Assert.AreEqual(parts, resort.GetComponentsInChildren<SpriteRenderer>().Length);
		}

		[UnityTest]
		public IEnumerator AnEntrance_MayMoveOutOfReachOfItsBunker_AndBack()
		{
			var city = Get<object>(GameType("PlanetDistricts"), "Current");
			Assert.IsNotNull(Call(city, "Dig", Prefab("Bunker").GetComponent(GameType("BuriedBuilding")), Middle(Here)));
			yield return Build("BunkerEntrance", Middle(Here) + 1.5f);
			yield return MoveTo(Made, FreePlotFor(Made, Middle(There)));
			Assert.AreEqual(0, ((ICollection)Call(District("Entrances"), "ReachedFrom", Made)).Count);
			yield return MoveTo(Made, FreePlotFor(Made, Middle(Here) - 1.5f));
			Assert.AreEqual(1, ((ICollection)Call(District("Entrances"), "ReachedFrom", Made)).Count);
		}
	}
}
#endif
