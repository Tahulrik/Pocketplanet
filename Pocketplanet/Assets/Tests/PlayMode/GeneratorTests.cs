#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class GeneratorTests : TownTest
	{
		static object Yard => District("Generators");
		static Component WorkerAt(Component place)
		{
			var post = Get<IEnumerable>(Get<object>(place, "Staff"), "Posts").Cast<object>().First();
			return Get<Component>(Get<object>(post, "Worker"), "Person");
		}

		static bool Works(Component building) => Get<bool>(building, "IsOperational");
		static float Fuel(Component generator) => Get<float>(generator, "Fuel");
		Component BuildGenerator(float arc) => (Component)Call(Yard, "Build", arc);

		static void Lose(string service)
		{
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
				if (Get<object>(plant, "Service").ToString() == service)
					Call(plant, "Kill");
		}

		// The far home is out of reach, near the middle of its continent.
		IEnumerator PlaceFarHome()
		{
			float far = Arcs().First(arc => Mathf.Abs(Mathf.DeltaAngle(arc / Frame.Circumference * 360, ArcOf(Home) / Frame.Circumference * 360)) > 60
				&& Mathf.Abs(arc - Middle(Land.LandAt(arc))) < .2f);
			yield return PlaceHome(far);
		}

		[UnityTest]
		public IEnumerator WithoutAPlant_OnlyBuildingsInReachWork_FromTheSameFrame()
		{
			yield return PlaceFarHome();
			var far = Made;
			var generator = BuildGenerator(ArcOf(Home));
			Lose("Power");
			Assert.IsTrue(Works(Home));
			Assert.IsFalse(Works(far));
			Call(generator, "TakeDamage", 1000f);
			Assert.IsFalse(Works(Home), "A collapsed generator gives nothing");
		}

		[UnityTest]
		public IEnumerator Fuel_RunsOut_AndComesBackWithAPlant()
		{
			var generator = BuildGenerator(ArcOf(Home));
			float full = Fuel(generator);
			Call(generator, "AddFuel", -10f);
			yield return new WaitForSeconds(4);
			Assert.That(Fuel(generator), Is.InRange(full - 9, full - 6), "Refuels at half speed");
			Lose("Power");
			Call(generator, "AddFuel", 3 - Fuel(generator));
			yield return Until(() => !Works(Home), 10);
			Assert.AreEqual(0, Fuel(generator));
		}

		[UnityTest]
		public IEnumerator WithoutWater_NothingWorks_AndNoFuelIsUsed()
		{
			var generator = BuildGenerator(ArcOf(Home));
			Lose("Power");
			Lose("Water");
			float fuel = Fuel(generator);
			Assert.IsFalse(Works(Home));
			yield return new WaitForSeconds(3);
			Assert.AreEqual(fuel, Fuel(generator));
		}

		[UnityTest]
		public IEnumerator SomeoneFromADarkHome_GoesToALitWorkplace()
		{
			MovePlantsOutOfReach();
			StaffingOffDuringTests.Switch(true);
			try
			{
				var shores = Shores(Here);
				Object.Destroy(Home.gameObject);
				foreach (var resident in People("CitizenBehaviour"))
					Object.Destroy(resident.gameObject);
				yield return null;
				yield return PlaceHome(shores[0] + .7f);
				Home = Made;
				yield return Build(Shop, shores[0] + 3);
				var place = Made;
				var ground = District("Ground");
				BuildGenerator(Enumerable.Range(5, 20).Select(i => shores[1] - i * .1f).First(arc => (bool)Call(ground, "Vacant", arc)));
				Lose("Power");
				Assert.IsFalse(Works(Home));
				Assert.IsTrue(Works(place));
				yield return Until(() => Get<bool>(place, "Trading"), 120, "Nobody came to work");
				Assert.AreSame(Home, Get<Component>(WorkerAt(place), "HomeBuilding"));
			}
			finally
			{
				StaffingOffDuringTests.Switch(false);
			}
		}

		[UnityTest]
		public IEnumerator TheCard_DigsAGenerator()
		{
			var card = Resources.LoadAll<GameObject>("Buildings").First(prefab => prefab.name == "Generator");
			var made = (Component)Call(Get<object>(GameType("PlanetDistricts"), "Current"), "Dig", card.GetComponent(GameType("Generator")), Middle(Here));
			Assert.AreEqual("Generator", made.GetType().Name);
			Assert.IsNull(Call(District("Vaults"), "Build", Middle(Here) + .5f));
			yield return null;
		}
	}
}
#endif
