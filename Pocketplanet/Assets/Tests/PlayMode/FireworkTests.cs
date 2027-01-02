#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class FireworkTests : TownTest
	{
		const int Cheer = 5;

		static bool IsRunning => Object.FindAnyObjectByType(GameType("FireworkShow")) != null;
		static List<GameObject> Fires => Get<List<GameObject>>(GameType("WorldObjects"), "BuildingsOnFire");
		static object Mood(Component person) => Get<object>(person, "mood");
		static int Joy(Component person) =>
			(int)Call(Get<object>(Mood(person), "Buffs"), "Of", Enum.Parse(GameType("Citizens.BuffKind"), "Fireworks"));

		void Start(float arc, bool goesWrong) => Call(GameType("FireworkShow"), "Begin", Frame, arc, goesWrong);

		static IEnumerator End() => Until(() => !IsRunning, 60, "The show never ended");

		[UnityTest]
		public IEnumerator PeopleInTheArea_AreHappier_AndNothingBurns()
		{
			Component person = null;
			yield return Outside(Middle(Here), found => person = found);
			Start(ArcOf(person), goesWrong: false);
			yield return Until(() => Joy(person) > 0, 10, "Nobody enjoyed it");
			int burning = 0;
			yield return Until(() =>
			{
				burning = Mathf.Max(burning, Fires.Count);
				return !IsRunning;
			}, 60);
			Assert.AreEqual(Cheer, Joy(person));
			Assert.AreEqual(0, burning);
		}

		[UnityTest]
		public IEnumerator ASecondShow_DoesNotAddUp()
		{
			Component person = null;
			yield return Outside(Middle(Here), found => person = found);
			for (int i = 0; i < 2; i++)
			{
				Start(ArcOf(person), goesWrong: false);
				yield return End();
			}
			Assert.AreEqual(Cheer, Joy(person));
		}

		[UnityTest]
		public IEnumerator PeopleFarAway_NoticeNothing()
		{
			Component person = null;
			yield return Outside(Middle(Here), found => person = found);
			Start(ArcOf(person) + Frame.Circumference / 2f, goesWrong: false);
			yield return End();
			Assert.AreEqual(0, Joy(person));
		}

		[UnityTest]
		public IEnumerator ABadShow_SetsTwoBuildingsOnFire_AndStillMakesPeopleHappy()
		{
			yield return PlaceHome(Middle(Here) + 1.5f);
			yield return PlaceHome(Middle(Here) - 1.5f);
			Component person = null;
			yield return Outside(Middle(Here), found => person = found);
			var burned = new HashSet<GameObject>();
			Start(ArcOf(person), goesWrong: true);
			yield return Until(() => Joy(person) > 0, 10, "Nobody enjoyed it");
			yield return Until(() =>
			{
				burned.UnionWith(Fires.Where(fire => fire != null));
				return !IsRunning;
			}, 60);
			Assert.AreEqual(2, burned.Count);
		}
	}
}
#endif
