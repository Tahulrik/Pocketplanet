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
	public abstract class SiloFixture
	{
		protected const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
		protected const int PartCost = 3;
		protected const int CoreUpgradeCost = 25;
		protected static GameObject Prefab => Resources.Load<GameObject>("Buildings/Special/Special_Building_Missile_Silo");
		protected Component game;
		protected Component silo;

		[UnitySetUp]
		public IEnumerator StartTown()
		{
			yield return TestTown.Load();
			yield return null;
			yield return null;
			game = (Component)Object.FindAnyObjectByType(GameType("GameHandler"));
			Call(game, "AddGamePoints", 50 + CoreUpgradeCost);
			yield return Build(made => silo = made);
			Assert.IsTrue(Finished("TryUpgradeCore", silo, game));
		}

		protected static object Orbit => Get<object>(GameType("PlanetDistricts").GetProperty("Current", Members).GetValue(null), "Orbit");
		protected int Points => Get<int>(game, "gamePoints");
		protected bool Install(SiloPart part) => InstallAt(silo, part);
		protected bool InstallAt(Component place, SiloPart part) => Finished("TryInstall", place, part, game);

		/// <summary>Starts an upgrade and skips the time it takes.</summary>
		protected static bool Finished(string upgrade, Component place, params object[] arguments)
		{
			if (!(bool)Call(place, upgrade, arguments))
				return false;
			Call(Get<object>(place, "Work"), "End", true);
			return true;
		}
		protected object LaunchBay() => ((IEnumerable)Get<object>(silo, "InteriorRooms")).Cast<object>().First();
		protected string Contents() => (string)GameType("BuildingActionProvider").GetMethod("Contents", Members)
			.Invoke(null, new[] { Get<object>(silo, "Slots") });
		protected static Component[] Missiles() => Object.FindObjectsByType(GameType("MissileBehaviour")).Cast<Component>().ToArray();

		protected static IEnumerator Build(Action<Component> ready)
		{
			var made = Object.Instantiate(Prefab).GetComponent("Building_PublicService_MissileSilo");
			yield return null;
			yield return null;
			Assert.IsTrue(Get<bool>(made, "IsOperational"));
			ready(made);
		}

		protected Component SpawnMeteor(bool announce = true)
		{
			var handler = Get<Component>(game, "MeteorHandler");
			var known = new HashSet<Object>(Object.FindObjectsByType(GameType("MeteorImpact")));
			if (announce)
				Call(handler, "SpawnMeteor", (Vector2)silo.transform.position);
			else
				Object.Instantiate(Get<GameObject>(handler, "meteor"), silo.transform.position.normalized * 35, Quaternion.identity);
			return (Component)Object.FindObjectsByType(GameType("MeteorImpact")).Single(meteor => !known.Contains(meteor));
		}

		protected static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
		protected static T Get<T>(object target, string name) => (T)(target.GetType().GetProperty(name, Members)?.GetValue(target)
			?? target.GetType().GetField(name, Members)?.GetValue(target));
		protected static object Call(object target, string name, params object[] arguments) =>
			target.GetType().GetMethod(name, Members).Invoke(target, arguments);
	}
}
#endif
