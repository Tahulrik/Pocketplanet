#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class OfficeTests : TownTest
	{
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
		public IEnumerator ACleanFactoryBothersNobody()
		{
			yield return Build("CleanFactory", ArcOf(Home) + 1.6f);
			Assert.AreEqual(0, (int)Call(GameType("Buildings.NeighbourNuisance"), "At", Home));
		}
	}
}
#endif
