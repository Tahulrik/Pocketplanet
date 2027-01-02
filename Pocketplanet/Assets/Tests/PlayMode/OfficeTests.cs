#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class OfficeTests : TownTest
	{
		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		[UnityTest]
		public IEnumerator AnOfficeOnlyGivesWork_AndMoreOfItWhenItGrows()
		{
			yield return Build("Office", ArcOf(Home) + 1.6f);
			Assert.AreEqual(0, (int)Call(GameType("Buildings.NeighbourNuisance"), "At", Home));
			foreach (int posts in new[] { 3, 5, 8 })
			{
				Assert.AreEqual(posts, Get<int>(Made, "Posts"));
				if (posts < 8)
					Call(Made, "Grow");
			}
		}

		[UnityTest]
		public IEnumerator WhoeverWorksInAnOffice_HasItsLevel()
		{
			yield return Build("Office", ArcOf(Home) + 1.6f);
			StaffingOffDuringTests.Switch(true);
			var worker = People("Citizen_Civilian")[0];
			var wealth = Get<object>(worker, "Wealth");
			((UnityEngine.Behaviour)Game.GetComponent(GameType("Citizens.Jobs.LabourMarket"))).enabled = false;
			Set(worker, "<Job>k__BackingField", null);
			Set(worker, "<LastWorkplace>k__BackingField", Made);
			foreach (int level in new[] { 1, 2, 3 })
			{
				Assert.AreEqual(level, Get<int>(wealth, "Level"));
				if (level < 3)
					Call(Made, "Grow");
			}
			UnityEngine.Object.Destroy(Made.gameObject);
			yield return null;
			Assert.AreEqual(0, Get<int>(wealth, "Level"), "The office is gone");
		}

		[UnityTest]
		public IEnumerator ACleanFactoryBothersNobody()
		{
			yield return Build("CleanFactory", ArcOf(Home) + 1.6f);
			Assert.AreEqual(0, (int)Call(GameType("Buildings.NeighbourNuisance"), "At", Home));
		}
	}
}
#endif
