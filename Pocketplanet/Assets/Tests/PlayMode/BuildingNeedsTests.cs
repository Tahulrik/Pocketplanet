#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class BuildingNeedsTests : TownTest
	{
		static string NeedsOf(Component building) => string.Join(", ",
			((IEnumerable)Call(GameType("Buildings.BuildingNeeds"), "Of", building)).Cast<object>()
			.Select(need => $"{Get<object>(need, "Kind")} {Get<object>(need, "Level")}"));

		static GameObject PowerPlant => GameObject.Find("PowerPlant");

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		[UnityTest]
		public IEnumerator AHomeNeedsPowerAndWater()
		{
			Assert.AreEqual("Power Supplied, Water Supplied", NeedsOf(Home));
			PowerPlant.SetActive(false);
			yield return null;
			Assert.AreEqual("Power Missing, Water Supplied", NeedsOf(Home));
		}

		[UnityTest]
		public IEnumerator APlantWithoutWorkers_IsShortUntilItStops()
		{
			StaffingOffDuringTests.Switch(true);
			yield return null;
			var plant = PowerPlant.GetComponent(GameType("Buildings.UtilityPlant"));
			if (Get<int>(plant, "Posts") == 0)
				Assert.Ignore("Plants need no workers in this checkout yet.");
			if (Get<object>(plant, "Staff") is { } staff)
				Call(staff, "Resize", 0);
			Assert.AreEqual("Workers Short", NeedsOf(plant));
			StringAssert.StartsWith("Power Short", NeedsOf(Home));
			Set(plant, "reserve", 0f);
			Assert.AreEqual("Workers Missing", NeedsOf(plant));
			StringAssert.StartsWith("Power Missing", NeedsOf(Home));
		}

		[UnityTest]
		public IEnumerator TheMenuShowsOneIconPerNeed()
		{
			var selector = Object.FindAnyObjectByType(GameType("WorldTapSelector")) as Component;
			Call(Get<object>(selector, "Selection"), "Select", Home.gameObject);
			yield return null;
			yield return null;
			var icons = selector.GetComponentsInChildren<UnityEngine.UI.Image>(true).Where(image => image.name == "Need" && image.gameObject.activeSelf);
			Assert.AreEqual(2, icons.Count());
		}
	}
}
#endif
