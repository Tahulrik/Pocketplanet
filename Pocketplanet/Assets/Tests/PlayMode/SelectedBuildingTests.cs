#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class SelectedBuildingTests : TownTest
	{
		static object Selection => Get<object>(Object.FindAnyObjectByType(GameType("WorldTapSelector")), "Selection");

		[UnityTest]
		public IEnumerator ASelectedShopStandsStill_AndOnlyItsSignMovesAfterwards()
		{
			yield return Build(Shop, ArcOf(Home) + 2);
			var guest = new GameObject("Guest");
			Get<List<GameObject>>(Made, "PeopleInside").Add(guest);
			var graphics = Made.transform.Find("Graphics");
			var sign = graphics.Find("Building/Shop sign");
			yield return new WaitForSeconds(2f);

			Call(Selection, "Select", Made.gameObject);
			yield return new WaitForSeconds(.5f);
			var size = graphics.localScale;
			var tilt = sign.localRotation;
			for (float end = Time.time + 2f; Time.time < end;)
			{
				yield return null;
				Assert.AreEqual(size, graphics.localScale);
				Assert.AreEqual(tilt, sign.localRotation);
			}

			Call(Selection, "Clear");
			yield return Until(() => sign.localRotation != tilt, 5);
			Assert.AreEqual(size, graphics.localScale);
			Object.Destroy(guest);
		}
	}
}
#endif
