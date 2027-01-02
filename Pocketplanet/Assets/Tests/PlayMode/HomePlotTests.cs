#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	/// <summary>A home keeps the plot it was built on, whatever it becomes.</summary>
	public class HomePlotTests : TownTest
	{
		static readonly (string First, int Rooms, int[] Residents)[] Plots =
		{
			("Building_Small_001", 4, new[] { 1, 3, 5 }),
			("House_Medium_1", 6, new[] { 2, 4, 7 }),
			("House_Wide_1", 8, new[] { 3, 6, 10 })
		};

		static Component Above(Component home) => (Component)Call(GameType("Buildings.HomeCatalog"), "Above", home);

		static string PlotOf(Component home) => Call(GameType("Buildings.PlotRules"), "SizeOf", home).ToString();

		static Component[] LooksOf(Component home) => Resources.LoadAll<GameObject>("Buildings")
			.Select(prefab => prefab.GetComponent(GameType("Buildings.Building_Normal_Residence")))
			.Where(other => other != null && PlotOf(other) == PlotOf(home) && Level(other) == Level(home)).ToArray();

		static string Level(Component home) => Get<object>(home, "buildingSize").ToString();

		bool Renovate(Component home, Component plan) =>
			(bool)Call(Get<object>(Game, "ConstructionHandler"), "UpgradeSelectedBuilding", home, plan.gameObject);

		IEnumerator Become(Component home, Component plan)
		{
			Assert.IsTrue(Renovate(home, plan), plan.name);
			FinishWork(home);
			yield return null;
			yield return null;
			Assert.AreEqual(plan.name, home.name);
		}

		[UnityTest]
		public IEnumerator EveryHomeGrowsTwiceOnTheSamePlot()
		{
			foreach (var (first, rooms, residents) in Plots)
			{
				yield return Build(first, Middle(There));
				var home = Made;
				var occupant = home.GetComponent<PlanetOccupant>();
				var plot = occupant.Placement.Value.Range;
				string size = PlotOf(home);
				foreach (int places in residents)
				{
					Assert.AreEqual(places, Get<int>(home, "MaxInhabitants"), home.name);
					Assert.AreEqual(Level(home) == "Small" ? 2 : rooms, Get<IEnumerable>(Get<object>(home, "Rooms"), "All").Cast<object>().Count(), home.name);
					Assert.AreEqual(size, PlotOf(home));
					Assert.AreEqual(plot.Start, occupant.Placement.Value.Range.Start, .0001f);
					Assert.AreEqual(plot.Length, occupant.Placement.Value.Range.Length, .0001f);
					if (Above(home) is { } bigger)
						yield return Become(home, bigger);
				}
				Assert.AreEqual("Large", Level(home));
				Object.Destroy(home.gameObject);
				yield return null;
			}
		}

		[UnityTest]
		public IEnumerator ANewLookChangesNothingElse()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			var resident = People("Citizen_Civilian")[0];
			Call(Home, "TakeDamage", 20f);
			float health = Get<float>(Home, "Health");
			foreach (var look in LooksOf(Home).Where(look => look.name != Home.name).ToArray())
			{
				yield return Become(Home, look);
				Assert.AreEqual(health, Get<float>(Home, "Health"), .01f, "Another look is no repair");
				Assert.AreEqual(Home, Get<Component>(resident, "HomeBuilding"));
				Assert.AreEqual(1, People("Citizen_Civilian").Length, "Nobody else moves in");
			}
		}

		[UnityTest]
		public IEnumerator ANewHomeDoesNotCopyTheOneNextToIt()
		{
			yield return null;
			var place = Home.GetComponent<PlanetOccupant>().Placement.Value;
			var vary = GameType("Buildings.StreetLook");
			var same = Prefab(Home.name.Replace("(Clone)", ""));
			for (int i = 0; i < 10; i++)
			{
				var chosen = (GameObject)Call(vary, "Vary", same, place);
				Assert.AreNotEqual(same, chosen);
				Assert.AreEqual(PlotOf(Home), PlotOf(chosen.GetComponent(GameType("Buildings.Building_Normal_Residence"))));
			}
			var shop = Prefab("Shop_Small");
			Assert.AreEqual(shop, Call(vary, "Vary", shop, place));
		}

		[UnityTest]
		public IEnumerator AHomeCannotTakeTheFormOfAnotherPlot()
		{
			yield return null;
			Assert.IsFalse(Renovate(Home, Prefab("House_Wide_1").GetComponent(GameType("Buildings.Building_Normal_Residence"))));
			Assert.IsFalse(Renovate(Home, Prefab("Building_Big_001").GetComponent(GameType("Buildings.Building_Normal_Residence"))));
		}

		[UnityTest]
		public IEnumerator EveryPlotHasSeveralLooksAtEveryLevel()
		{
			yield return null;
			foreach (var (first, _, _) in Plots)
				for (var home = Prefab(first).GetComponent(GameType("Buildings.Building_Normal_Residence")); home != null; home = Above(home))
					Assert.GreaterOrEqual(LooksOf(home).Length, 2, home.name);
		}
	}
}
#endif
