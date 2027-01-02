#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class HealthArcTests : TownTest
	{
		static float? ShareOf(GameObject target) => (float?)Call(GameType("HealthShare"), "Of", target);

		[UnityTest]
		public IEnumerator ADamagedHomeShowsHowMuchIsLeft_AndTheBankShowsNothing()
		{
			Assert.AreEqual(1f, ShareOf(Home.gameObject));
			Set(Home, "Health", Get<float>(Home, "MaxHealth") * .25f);
			Assert.AreEqual(.25f, ShareOf(Home.gameObject).Value, .001f);
			Assert.IsNull(ShareOf(GameObject.Find("Building_Small_Bank")));
			yield return null;
		}

		[UnityTest]
		public IEnumerator TheMenuOfAHomeHasAHealthBar()
		{
			BuildRowSelection.Active.Select(Home.GetComponent<RowDepthStyle>().Row);
			Call(Get<object>(Game, "CameraController"), "FocusOn", Home.transform);
			yield return new WaitForSeconds(2);
			var selector = (Component)Object.FindAnyObjectByType(GameType("WorldTapSelector"));
			Call(Get<object>(selector, "Selection"), "Select", Home.gameObject);
			yield return new WaitForSeconds(.5f);
			Assert.IsNotNull(selector.GetComponentInChildren(GameType("HealthArc")));
		}
	}
}
#endif
