#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	/// <summary>An empty town on the game's own planet, with buildings and people placed on chosen continents.</summary>
	public abstract class TownTest
	{
		protected const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
		protected const string Shop = "Building_Normal_Store_Donut";
		protected const string Hospital = "Special_Building_Hospital_White";
		protected const string Police = "Special_Building_Politi";
		protected const string FireStation = "Special_Building_BrandStation";

		protected LandMap Land;
		protected PlanetFrame Frame;
		protected Component Game;
		protected Component Made;
		protected Component Home;
		protected int Here;
		protected int There;

		[UnitySetUp]
		public IEnumerator StartTown()
		{
			yield return TestTown.Load();
			yield return null;
			yield return null;
			Frame = PlanetHost.Active.Planet.Frame;
			Land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
			Game = (Component)Object.FindAnyObjectByType(GameType("GameHandler"));
			var bySize = Arcs().GroupBy(Land.LandAt).OrderByDescending(land => land.Count()).Select(land => land.Key).ToArray();
			Here = bySize[0];
			There = bySize[1];
			PutOutFires();
			yield return ClearTown();
			SilencePlants();
			yield return PlaceHome(Middle(Here));
			Home = Made;
			Time.timeScale = 8;
		}

		// Only the power and water plants stay.
		static IEnumerator ClearTown()
		{
			foreach (string type in new[] { "Buildings.Building_Normal_Residence", "Building_Normal_Service" })
				foreach (Component building in Object.FindObjectsByType(GameType(type)))
					Object.Destroy(building.gameObject);
			foreach (var person in People("CitizenBehaviour"))
				Object.Destroy(person.gameObject);
			yield return null;
		}

		// Where they stand should not matter to the mood in a test about something else.
		static void SilencePlants()
		{
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
				Call(GameType("Buildings.NeighbourNuisance"), "Unregister", plant);
		}

		[TearDown]
		public void LeaveTown()
		{
			Time.timeScale = 1;
			PutOutFires();
		}

		// The list of fires outlives the scene, so one test's fire would sound the alarm in the next.
		static void PutOutFires()
		{
			var fires = Get<List<GameObject>>(GameType("WorldObjects"), "BuildingsOnFire");
			foreach (var fire in fires.ToArray())
				if (fire != null)
					fire.SendMessage("StopFire");
			fires.Clear();
		}

		protected IEnumerable<float> Arcs() =>
			Enumerable.Range(0, (int)(Frame.Circumference / .1f)).Select(i => i * .1f).Where(arc => !Land.IsSea(arc));

		protected float[] Shores(int land)
		{
			var arcs = Arcs().Where(arc => Land.LandAt(arc) == land).ToArray();
			var start = arcs.First(arc => Land.IsSea(arc - .11f));
			var end = arcs.First(arc => Land.IsSea(arc + .11f));
			return new[] { start, end };
		}

		protected float Middle(int land)
		{
			var shores = Shores(land);
			return shores[0] + ArcRange.Wrap(shores[1] - shores[0], Frame.Circumference) / 2f;
		}

		protected float ArcOf(Component thing) => Frame.ToCoord(thing.transform.position).Arc;
		protected float HeightOf(Component thing) => Frame.ToCoord(thing.transform.position).Height;
		protected bool OnLand(Component thing, int land) => !Land.IsSea(ArcOf(thing)) && Land.LandAt(ArcOf(thing)) == land;

		// They would take the few people a test has.
		protected void MovePlantsOutOfReach()
		{
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
			{
				Set(plant, "reserve", float.PositiveInfinity);
				plant.transform.position = Frame.ToWorld(new PlanetCoord(Shores(There)[0] + .3f, 0));
			}
		}

		protected IEnumerator PlaceHome(float arc) => Place(Get<GameObject[]>(Game, "SmallHouses")[0], arc);
		/// <summary>Homes so close together that nothing fits between them, and wider than a circus.</summary>
		protected IEnumerator StreetOfHomes()
		{
			for (int i = -2; i <= 2; i++)
				if (i != 0)
					yield return PlaceHome(ArcOf(Home) + i * .65f);
		}

		protected IEnumerator Build(string name, float arc) => Place(Prefab(name), arc);

		protected static GameObject Prefab(string name) => Resources.LoadAll<GameObject>("Buildings").First(prefab => prefab.name == name);

		protected IEnumerator Place(GameObject prefab, float arc)
		{
			Made = Object.Instantiate(prefab, Frame.ToWorld(new PlanetCoord(arc, 0)), Quaternion.identity).GetComponent(GameType("Buildings.Building"));
			yield return null;
			yield return null;
			Assert.IsTrue(Get<bool>(Made, "IsOperational"));
			Assert.AreEqual(Land.LandAt(arc), Land.LandAt(ArcOf(Made)), "The building was pushed to another continent");
		}

		protected IEnumerator Outside(float arc, Action<Component> found)
		{
			Component person = null;
			yield return Until(() => (person = People("Citizen_Civilian").FirstOrDefault(one => !Get<bool>(one, "inBuilding"))) != null, 90);
			Put(person, arc);
			found(person);
		}

		protected void Put(Component person, float arc)
		{
			person.transform.position = Frame.ToWorld(new PlanetCoord(arc, 0));
			Hold(person);
		}

		// An endless wait keeps someone where a test needs them.
		protected static void Hold(Component person) =>
			SetAction(person, "WaitAction", person, person.gameObject, 9999f);

		protected static void LetGo(Component person)
		{
			Set(person, "CurrentAction", null);
			Set(person, "CurrentState", Enum.Parse(GameType("Citizens.ActionState"), "Idle"));
		}

		protected static object SetAction(Component person, string action, params object[] arguments)
		{
			var made = Make("Citizens.Actions." + action, arguments);
			Set(person, "CurrentAction", made);
			return made;
		}

		protected static object Make(string type, params object[] arguments) =>
			Activator.CreateInstance(GameType(type), Members & ~BindingFlags.Static, null, arguments, null);

		protected static object ActionOf(Component person) => Get<object>(person, "CurrentAction");
		protected static Component Stats(Component person) => Get<Component>(person, "stats");
		protected static string StatusOf(Component person) => Get<object>(Stats(person), "CurrentStatus").ToString();
		protected static Component[] People(string type) =>
			Object.FindObjectsByType(GameType("Citizens." + type)).Cast<Component>().ToArray();

		protected static void SellFood(Component shop) => BecomeShop(shop, "Doughnuts");

		protected static void BecomeShop(Component shop, string type) =>
			Call(shop, "ChangeTo", Call(GameType("Buildings.ShopType"), "Named", type));

		/// <summary>Whatever is being built on it is done in the next frame.</summary>
		protected static void FinishWork(Component building) => Set(Get<object>(building, "Work"), "worked", 1000f);

		protected static IEnumerator Until(Func<bool> done, float gameSeconds, string message = "Took too long")
		{
			float limit = Time.time + gameSeconds;
			while (!done())
			{
				Assert.Less(Time.time, limit, message);
				yield return null;
			}
		}

		protected static object District(string name) => Get<object>(Get<object>(GameType("PlanetDistricts"), "Current"), name);
		protected static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);

		protected static T Get<T>(object target, string name)
		{
			for (var type = target as Type ?? target.GetType(); type != null; type = type.BaseType)
			{
				var instance = target is Type ? null : target;
				if (type.GetProperty(name, Members | BindingFlags.DeclaredOnly) is { } property)
					return (T)property.GetValue(instance);
				if (type.GetField(name, Members | BindingFlags.DeclaredOnly) is { } field)
					return (T)field.GetValue(instance);
			}
			throw new MissingMemberException(target.ToString(), name);
		}

		protected static void Set(object target, string name, object value)
		{
			for (var type = target.GetType(); type != null; type = type.BaseType)
				if (type.GetField(name, Members | BindingFlags.DeclaredOnly) is { } field)
				{
					field.SetValue(target, value);
					return;
				}
			throw new MissingMemberException(target.ToString(), name);
		}

		protected static object Call(object target, string name, params object[] arguments)
		{
			for (var type = target as Type ?? target.GetType(); type != null; type = type.BaseType)
				if (type.GetMethods(Members).FirstOrDefault(m => m.Name == name && m.GetParameters().Length == arguments.Length) is { } method)
					return method.Invoke(target is Type ? null : target, arguments);
			throw new MissingMemberException(target.ToString(), name);
		}
	}
}
#endif
