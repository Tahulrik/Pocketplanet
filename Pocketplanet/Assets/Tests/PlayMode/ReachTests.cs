#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class ReachTests : TownTest
	{
		[UnityTest]
		public IEnumerator FireOverseas_NobodyComes_AndALocalFireIsStillFought()
		{
			yield return Build(FireStation, Middle(Here) + 1);
			yield return Build(Shop, Middle(There));
			var overseas = Made;
			Call(overseas, "StartFire");
			yield return new WaitForSeconds(4);
			Assert.IsEmpty(People("Citizen_PublicServant_FireFighter"));
			yield return Build(Shop, Middle(Here) - 1);
			Call(Made, "StartFire");
			yield return Until(() => !Get<bool>(Made, "IsOnFire"), 60, "The local fire was not fought");
			Assert.IsTrue(People("Citizen_PublicServant_FireFighter").All(one => OnLand(one, Here)));
		}

		[UnityTest]
		public IEnumerator NearestStationOverseas_DoesNotBlockTheReachableOne()
		{
			var gap = Sea();
			yield return Build(FireStation, gap.here);
			yield return Build(FireStation, gap.there + 2.2f);
			var own = Made;
			yield return Build(Shop, gap.there);
			Call(Made, "StartFire");
			yield return Until(() => People("Citizen_PublicServant_FireFighter").Any(), 5);
			Assert.AreSame(own, Get<Component>(People("Citizen_PublicServant_FireFighter")[0], "HomeBuilding"));
			yield return Until(() => !Get<bool>(Made, "IsOnFire"), 90);
		}

		[UnityTest]
		public IEnumerator NothingWithinReach_StillTalksOrStrolls()
		{
			yield return Build("Building_Small_Bank", Middle(There));
			var bank = Made;
			yield return Build(Shop, Middle(There) + 3);
			var shop = Made;
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			foreach (float money in new[] { 0f, 500f })
			{
				Set(Stats(person), "MoneyAmount", money);
				int busy = 0;
				for (int i = 0; i < 40; i++)
				{
					Set(person, "CurrentAction", null);
					Set(person, "CurrentState", System.Enum.Parse(GameType("Citizens.ActionState"), "Idle"));
					Call(person, "GetNewTask");
					var target = ActionOf(person) == null ? null : Get<GameObject>(ActionOf(person), "CurrentActionTarget");
					Assert.IsFalse(target == bank.gameObject || target == shop.gameObject);
					busy += ActionOf(person) != null ? 1 : 0;
				}
				Assert.Greater(busy, 10);
			}
		}

		[UnityTest]
		public IEnumerator Drill_WithTheFirstCitizenOverseas_SheltersTheOthers()
		{
			yield return PlaceHome(Middle(Here) + 2);
			yield return PlaceHome(Middle(Here) + 4);
			Component overseas = null;
			yield return Outside(Middle(There), one => overseas = one);
			var people = (IList)Get<object>(GameType("WorldObjects"), "People");
			people.Remove(overseas);
			people.Insert(0, overseas);
			Set(overseas, "CurrentAction", null);
			var bunker = Call(District("Network"), "Build", Middle(Here) - 2);
			Assert.IsNotNull(bunker);
			yield return Build("BunkerEntrance", Middle(Here) - 2);
			Call(District("Emergency"), "CallDrill", bunker);
			Assert.AreNotEqual("SeekShelter", ActionOf(overseas)?.GetType().Name);
			Assert.IsTrue(People("Citizen_Civilian").Any(one => ActionOf(one)?.GetType().Name == "SeekShelter"),
				string.Join(", ", People("Citizen_Civilian").Select(one => ActionOf(one)?.GetType().Name)));
		}

		[UnityTest]
		public IEnumerator HomeJustDestroyed_NextTaskIsStillFound()
		{
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			yield return PlaceHome(Middle(Here) + 3);
			Set(person, "HomeBuilding", Made);
			Object.DestroyImmediate(Made.gameObject);
			LetGo(person);
			for (int i = 0; i < 4; i++)
				Assert.DoesNotThrow(() => Call(person, "GetNewTask"));
		}

		[UnityTest]
		public IEnumerator Passage_CannotRunUnderTheSea()
		{
			var network = District("Network");
			var gap = Sea();
			var a = Call(network, "Build", gap.here);
			var b = Call(network, "Build", gap.there);
			var arguments = new[] { a, b, null };
			Assert.IsFalse((bool)network.GetType().GetMethod("CanLink", Members).Invoke(network, arguments));
			var c = Call(network, "Build", gap.here + gap.inland * 2);
			Assert.IsTrue((bool)network.GetType().GetMethod("CanLink", Members).Invoke(network, new[] { a, c, null }));
			yield break;
		}

		[UnityTest]
		public IEnumerator ShelteredResident_WaitsForTheWayOut_AndPrefersAHomeOnTheSameLand()
		{
			yield return PlaceHome(Middle(There));
			Set(Made, "MaxInhabitants", 50);
			var bunker = Call(District("Network"), "Build", Middle(Here) - 2);
			var person = People("Citizen_Civilian").First(one => Get<Component>(one, "HomeBuilding") == Home);
			Put(person, Middle(Here) - 2);
			yield return Build("BunkerEntrance", Middle(Here) - 2);
			Call(District("Emergency"), "Alert", 999f);
			Call(ActionOf(person), "StopAction");
			var visit = Make("SeekShelter", person, District("Entrances"), Frame, Made, bunker);
			Set(person, "CurrentAction", visit);
			yield return Until(() => Get<bool>(visit, "Inside"), 10);
			Call(Home, "RemoveCitizens");
			Object.Destroy(Home.gameObject);
			yield return new WaitForSeconds(3);
			Assert.IsTrue(Get<bool>(visit, "Inside"));
			Assert.IsTrue(Get<Component>(person, "HomeBuilding") == null);
			yield return PlaceHome(Middle(Here) + 3);
			var near = Made;
			Set(near, "MaxInhabitants", 50);
			yield return new WaitForSeconds(3);
			Call(District("Emergency"), "AllClear");
			yield return Until(() => Get<Component>(person, "HomeBuilding") != null, 60);
			Assert.AreSame(near, Get<Component>(person, "HomeBuilding"));
		}

		[UnityTest]
		public IEnumerator MobsterWithNoTarget_LeavesWithoutAnError()
		{
			foreach (var resident in People("Citizen_Civilian"))
				Object.Destroy(resident.gameObject);
			yield return null;
			var mobster = (Component)Call(GameType("Citizens.Citizen_Criminal_Mafia"), "SpawnAt", Home);
			yield return Until(() => mobster == null, 10);
		}

		[UnityTest]
		public IEnumerator BudgetRobbery_StartsWhereTheShopCanBeReached()
		{
			yield return Build(Shop, Middle(There));
			var shop = Made;
			Set(shop, "moneyAmount", 200f);
			Assert.AreNotEqual("Robber arrived", Call(GameType("CrimeEvents"), "StartShopRobbery", Get<object>(Game, "Finances")));
			yield return PlaceHome(Middle(There) + 3);
			Assert.AreEqual("Robber arrived", Call(GameType("CrimeEvents"), "StartShopRobbery", Get<object>(Game, "Finances")));
			Assert.AreSame(Made, Get<Component>(People("Citizen_Criminal_Robber")[0], "HomeBuilding"));
		}

		[UnityTest]
		public IEnumerator BonusHome_GoesWhereThereIsFoodAndABank()
		{
			yield return Build("Shop_Small", Middle(There) - 2);
			var shop = Made;
			SellFood(shop);
			yield return Build("Building_Small_Bank", Middle(There) + 3);
			var builder = Get<object>(Game, "ConstructionHandler");
			for (int i = 0; i < 4; i++)
				Assert.IsTrue((bool)Call(builder, "TryBuildAtRandom", Get<GameObject[]>(Game, "SmallHouses")[0]));
			yield return null;
			var sites = Object.FindObjectsByType(GameType("Buildings.Building_ConstructionSite")).Cast<Component>().ToArray();
			Assert.AreEqual(4, sites.Length);
			Assert.IsTrue(sites.All(site => OnLand(site, There)));
			Assert.IsTrue(sites.All(site => (bool)Call(shop, "Serves", ArcOf(site))), "A home has no food shop in range");
		}

		// The two sides of the narrowest sea between two continents, a bit inland.
		(float here, float there, float inland) Sea()
		{
			var best = (here: 0f, there: 0f, inland: 0f);
			float narrowest = float.PositiveInfinity;
			foreach (int land in Arcs().Select(Land.LandAt).Distinct())
			{
				float end = Shores(land)[1], width = 0;
				while (Land.IsSea(end + .11f + width))
					width += .1f;
				if (width >= narrowest)
					continue;
				narrowest = width;
				best = (end - 1.2f, end + width + 1.2f, -1.2f);
			}
			There = Land.LandAt(best.there);
			return best;
		}
	}
}
#endif
