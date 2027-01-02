#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	/// <summary>Buildings never bob, bounce, stretch or breathe. Ulrik asked for that more than once.
	/// He decided that only the alien ship keeps hovering, because it is a special building.</summary>
	public class StillBuildingTests : TownTest
	{
		const float Seconds = 3f;
		readonly List<GameObject> guests = new();

		[UnityTest]
		public IEnumerator EveryBuildingStandsStill_WithPeopleInside()
		{
			yield return LoadEveryBuilding();
			yield return StaysStill(Buildings(), "Idle");
		}

		[UnityTest]
		public IEnumerator ASelectedBuildingStandsStill()
		{
			yield return LoadEveryBuilding();
			var selector = Object.FindAnyObjectByType(GameType("WorldTapSelector"));
			var selection = Get<object>(selector, "Selection");
			foreach (var kind in Buildings().GroupBy(building => building.GetType()))
			{
				var building = kind.First();
				Call(selection, "Select", building.gameObject);
				yield return StaysStill(new[] { building }, "Selected", 1f);
			}
		}

		[TearDown]
		public void SendGuestsAway()
		{
			foreach (var guest in guests)
				Object.Destroy(guest);
			guests.Clear();
		}

		IEnumerator LoadEveryBuilding()
		{
			yield return TestTown.Load("Every Building");
			Time.timeScale = 1;
			yield return new WaitForSeconds(2f);
			var resort = GameType("Buildings.Resort");
			foreach (var building in Buildings().Where(one => !resort.IsInstanceOfType(one)))
			{
				var guest = new GameObject("Guest");
				guests.Add(guest);
				Get<List<GameObject>>(building, "PeopleInside").Add(guest);
			}
			yield return new WaitForSeconds(2f);
		}

		static Component[] Buildings() => Object.FindObjectsByType(GameType("Buildings.Building")).Cast<Component>()
			.Where(building => building.GetType() != GameType("Buildings.AlienShip")).ToArray();

		static IEnumerator StaysStill(Component[] buildings, string when, float seconds = Seconds)
		{
			var parts = buildings.SelectMany(Parts).ToArray();
			Assert.IsNotEmpty(parts);
			var rest = parts.Select(part => part.localToWorldMatrix).ToArray();
			for (float end = Time.time + seconds; Time.time < end;)
			{
				yield return null;
				for (int i = 0; i < parts.Length; i++)
					if (parts[i] != null)
						Assert.Less(Difference(rest[i], parts[i].localToWorldMatrix), .0005f, $"{when}: {parts[i].root.name}/{parts[i].name}");
			}
		}

		static IEnumerable<Transform> Parts(Component building) =>
			new[] { building.transform, building.transform.Find("Graphics"), Get<SpriteRenderer>(building, "Facade")?.transform }
				.Where(part => part != null);

		static float Difference(Matrix4x4 before, Matrix4x4 now) =>
			Enumerable.Range(0, 16).Max(i => Mathf.Abs(before[i] - now[i]));
	}
}
#endif
