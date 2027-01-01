#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class WealthLookTests : TownTest
	{
		static readonly string[] Levels = { "Abysmal", "Poor", "Modest", "Comfortable", "Wealthy" };
		const string Looks = "GraphicsParent/Graphics/Close/";

		static void Enrich(Component building, string level) =>
			Call(Get<object>(building, "Wealth"), "Set", 40f * Array.IndexOf(Levels, level) - 80);

		static int DetailsOn(Component building) =>
			building.GetComponentsInChildren<MeshFilter>().Single(part => part.name == "Wealth").sharedMesh.vertexCount;

		static SpriteRenderer Layer(Component person, string name) => person.transform.Find(Looks + name).GetComponent<SpriteRenderer>();

		[UnityTest]
		public IEnumerator ABuilding_IsPlainInTheMiddle_AndDecoratedAtBothEnds()
		{
			Enrich(Home, "Modest");
			yield return null;
			int plain = DetailsOn(Home);
			foreach (string level in new[] { "Poor", "Abysmal", "Comfortable", "Wealthy" })
			{
				Enrich(Home, level);
				yield return null;
				Assert.Greater(DetailsOn(Home), plain, level);
			}
		}

		[UnityTest]
		public IEnumerator AnAbandonedBuilding_ShowsNoWealth()
		{
			Enrich(Home, "Wealthy");
			yield return null;
			Assert.IsTrue((bool)Call(Home, "TryAbandon"));
			yield return null;
			yield return null;
			Assert.IsFalse(Home.GetComponentsInChildren<MeshFilter>().Any(part => part.name == "Wealth"));
		}

		[Test]
		public void WallPieces_LeaveTheOpeningsFree()
		{
			var openings = new[] { new Rect(.1f, .2f, .1f, .1f), new Rect(.3f, .2f, .1f, .1f), new Rect(.2f, 0, .1f, .15f) };
			var pieces = ((IEnumerable<Rect>)Call(GameType("Buildings.WallCuts"), "Around", new Vector2(.5f, .5f), openings)).ToArray();
			Assert.IsFalse(pieces.Any(piece => openings.Any(opening => Overlap(piece, opening) > .0001f)));
			Assert.AreEqual(.25f, pieces.Sum(Area) + openings.Sum(Area), .0001f);
		}

		static float Overlap(Rect a, Rect b) =>
			Mathf.Min(a.xMax - b.xMin, b.xMax - a.xMin, a.yMax - b.yMin, b.yMax - a.yMin);

		static float Area(Rect piece) => piece.width * piece.height;

		[UnityTest]
		public IEnumerator SpecialCharacters_KeepTheirOwnLook()
		{
			Component person = null;
			yield return Outside(ArcOf(Home) + 1, found => person = found);
			var known = Get<List<GameObject>>(Get<object>(GameType("CitizenManager"), "instance"), "spawnedBonusCitizens");
			known.Add(person.gameObject);
			Enrich(Home, "Wealthy");
			yield return new WaitForSeconds(1.2f);
			known.Remove(person.gameObject);
			Assert.IsFalse(Layer(person, "Wealth outfit").enabled);
			Assert.IsFalse(Layer(person, "Wealth hat").enabled);
		}

		[UnityTest]
		public IEnumerator Residents_DressLikeTheirHome_ExceptInUniform()
		{
			Component person = null;
			yield return Outside(ArcOf(Home) + 1, found => person = found);
			var outfits = new HashSet<Sprite>();
			foreach (string level in new[] { "Abysmal", "Wealthy" })
			{
				Enrich(Home, level);
				yield return new WaitForSeconds(1.2f);
				Assert.IsTrue(Layer(person, "Wealth outfit").enabled, level);
				outfits.Add(Layer(person, "Wealth outfit").sprite);
			}
			Assert.AreEqual(2, outfits.Count(outfit => outfit != null));

			if (!person.TryGetComponent(GameType("Citizens.WorkUniform"), out var uniform))
				uniform = person.gameObject.AddComponent(GameType("Citizens.WorkUniform"));
			Call(uniform, "Wear", Enum.Parse(GameType("Special").GetNestedType("SpecialType"), "Police"));
			yield return new WaitForSeconds(1.2f);
			Assert.IsFalse(Layer(person, "Wealth outfit").enabled, "On duty");
			Call(uniform, "TakeOff");
			yield return null;
			yield return null;
			Assert.IsTrue(Layer(person, "Wealth outfit").enabled, "After work");

			Enrich(Home, "Modest");
			yield return new WaitForSeconds(1.2f);
			Assert.IsNull(Layer(person, "Wealth outfit").sprite);
		}
	}
}
#endif
