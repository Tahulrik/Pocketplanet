#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class FreeTimeTests : TownTest
	{
		Component person;

		[UnityTest]
		public IEnumerator Stroll_StartsAtOnce_AndFacesTheWayTheyGo()
		{
			yield return Outside(Middle(Here), one => person = one);
			SetAction(person, "IdleMovement", person, 60f);
			float start = ArcOf(person);
			yield return new WaitForSeconds(1);
			float walked = ArcRange.SignedDelta(start, ArcOf(person), Frame.Circumference);
			Assert.Greater(Mathf.Abs(walked), .1f, "They just stand there");
			AssertFaces(walked);
		}

		[UnityTest]
		public IEnumerator Sightseer_StopsAshore_LooksAtTheSea_AndGoesOn([Values(0, 1)] int shoreSide)
		{
			float shore = Shores(Here)[shoreSide];
			int seaward = shoreSide == 0 ? -1 : 1;
			yield return Outside(shore - seaward * 1.5f, one => person = one);
			var tour = Visit(Make("Citizens.Actions.SeaView", shore + seaward * .2f));
			yield return Until(() => Get<bool>(tour, "IsLooking"), 15);
			Assert.IsTrue(OnLand(person, Here));
			AssertFaces(seaward);
			yield return Until(() => ActionOf(person) != tour, 5);
		}

		[UnityTest]
		public IEnumerator SightThatIsGone_EndsTheVisit()
		{
			yield return Build(Shop, Middle(Here) + 1);
			yield return Outside(Middle(Here), one => person = one);
			var tour = Visit(Make("Citizens.Actions.ShopWindow", Made));
			yield return Until(() => Get<bool>(tour, "IsLooking"), 15);
			Object.Destroy(Made.gameObject);
			yield return Until(() => ActionOf(person) != tour, 1);
		}

		[UnityTest]
		public IEnumerator PersonWithNothingToDo_SoonWalksOrLooks_AndHasTimeForAChat()
		{
			yield return Outside(Middle(Here), one => person = one);
			Set(person, "hadTimeOff", false);
			LetGo(person);
			yield return Until(() => GameType("Citizens.Actions.FreeTime").IsInstanceOfType(ActionOf(person)), 3);
			Assert.IsTrue((bool)Call(GameType("Citizens.Actions.TalkPartner"), "IsFree", person));
		}

		object Visit(object sight)
		{
			var view = Call(GameType("Citizens.Actions.Viewpoint"), "Of", sight, person);
			Assert.IsNotNull(view);
			return SetAction(person, "Sightseeing", person, view, 2f);
		}

		void AssertFaces(float direction)
		{
			var ahead = Frame.ToWorld(new PlanetCoord(ArcOf(person) + Mathf.Sign(direction) * .1f, 0));
			Assert.Greater(Vector2.Dot(person.transform.GetChild(0).right, ahead - (Vector2)person.transform.position), 0);
		}
	}
}
#endif
