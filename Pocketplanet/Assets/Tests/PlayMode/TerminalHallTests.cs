#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class TerminalHallTests : TownTest
	{
		static WaitingRoom HallOf(Component terminal) => Get<WaitingRoom>(terminal, "WaitingRoom");
		static bool Riding(Component person) => Get<bool>(Get<object>(person, "Travel"), "Riding");

		float PlaceFor(string kind, int land) => kind == "Harbor" ? Shores(land)[1] - .5f : Middle(land) - 1;

		[UnityTest]
		public IEnumerator Hall_HoldsTwoFullLoads_EvenWithoutAPartner(
			[ValueSource(nameof(Kinds))] (string Kind, int Places) terminal)
		{
			yield return Build(terminal.Kind, PlaceFor(terminal.Kind, Here));
			Assert.AreEqual(terminal.Places, HallOf(Made).Places);
			Assert.IsTrue((bool)Call(GameType("HouseInterior"), "Supports", Made));
		}

		static readonly (string, int)[] Kinds = { ("Harbor", 8), ("Airport", 10) };

		[UnityTest]
		public IEnumerator InsideHarbor_ShowsTheFerryHallWithASeatForEachPlace()
		{
			yield return Build("Harbor", PlaceFor("Harbor", Here));
			Assert.IsTrue((bool)Call(GameType("CityInterior"), "Open", Made.gameObject));
			var room = GameObject.Find("Building Interior/Cutaway/Rooms/Waiting room");
			Assert.IsNotNull(room);
			var art = room.transform.Find("Furniture").GetComponent("RawImage");
			Assert.AreEqual("HarborHall", Get<Texture>(art, "texture").name);
			Assert.AreEqual(HallOf(Made).Places, room.GetComponentsInChildren<RectTransform>().Count(t => t.name == "Seat back"));
		}

		[UnityTest]
		public IEnumerator TravellerAtAFullHall_StaysOut_AndWithRoomSitsInside([Values("Harbor", "Airport")] string kind)
		{
			yield return Build(kind, PlaceFor(kind, Here));
			var here = Made;
			yield return Build(kind, PlaceFor(kind, There));
			yield return Until(() => Call(District("Transit"), "RouteOf", here) != null, 2);
			var hall = HallOf(here);
			hall.Enter(hall.Places);
			yield return Build(Shop, Middle(There) + 1.5f);
			Component person = null;
			yield return Outside(ArcOf(here), one => person = one);
			var errand = SetAction(person, "BuyFromStore", person, Made);
			yield return Until(() => ActionOf(person) != errand, 60, "A full hall let them in");
			Assert.IsFalse(Riding(person));
			hall.Leave(hall.Places);
			yield return Outside(ArcOf(here), one => person = one);
			SetAction(person, "BuyFromStore", person, Made);
			yield return Until(() => Get<IReadOnlyList<GameObject>>(here, "Occupants").Contains(person.gameObject), 60, "They never sat down");
			Assert.AreEqual(1, hall.Taken);
		}
	}
}
#endif
