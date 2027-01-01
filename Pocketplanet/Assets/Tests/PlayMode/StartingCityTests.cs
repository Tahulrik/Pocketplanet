#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class StartingCityTests
	{
		const float WidestCity = 5f;

		PlanetOccupant[] buildings;

		[UnitySetUp]
		public IEnumerator StartNewGame()
		{
			yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
				new LoadSceneParameters(LoadSceneMode.Single));
			yield return null;
			yield return null;
			buildings = Object.FindObjectsByType(Type.GetType("Buildings.Building, Assembly-CSharp", true)).Cast<Component>()
				.Select(building => building.GetComponent<PlanetOccupant>()).ToArray();
		}

		[Test]
		public void TheCityUsesEveryLayer() =>
			CollectionAssert.AreEquivalent(SurfaceRows.FrontToBack, buildings.Select(building => building.Row).Distinct());

		[Test]
		public void BuildingsGetTheLayerTheSceneAsksFor()
		{
			foreach (var building in buildings)
				if (building.TryGetComponent<PlanetFootprint>(out var footprint))
					Assert.IsTrue(PlacementValidator.Allows(footprint.ToFootprint().Row, building.Row), $"{building.name} stands in {building.Row}");
		}

		[Test]
		public void TheCityStandsCloseTogether()
		{
			var frame = PlanetHost.Active.Planet.Frame;
			var ranges = buildings.Select(building => building.Placement.Value.Range).ToArray();
			float widest = ranges.Max(one => ranges.Max(other =>
				ArcRange.Distance(one.Center, other.Center, frame.Circumference) + (one.Length + other.Length) / 2f));
			Assert.Less(widest, WidestCity);
		}
	}
}
#endif
