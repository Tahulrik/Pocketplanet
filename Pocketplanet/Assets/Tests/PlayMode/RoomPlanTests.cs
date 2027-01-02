#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.PlayTests
{
	/// <summary>Holds the rooms of every front against the storeys in docs/building-scale.md.</summary>
	public class RoomPlanTests
	{
		const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
		const float Storey = 140;
		const float Doorway = 200;
		const float TallShop = 300;
		const float Narrowest = 150;
		const float OuterWall = 20;
		static readonly string[] Homes = { "Townhouse", "Apartment", "Highrise", "House_", "Flats_", "Tower_" };

		static Type Named(string name) => Type.GetType(name + ", Assembly-CSharp", true);
		static object MapOf(string front) => Named("Buildings.FacadeMap").GetMethod("For").Invoke(null, new object[] { front });
		static T Get<T>(object target, string name) => (T)target.GetType().GetProperty(name, Any).GetValue(target);
		static Rect Pixels(Rect units) => new(units.position * 1000, units.size * 1000);

		static IEnumerable<string> Workplaces => (IEnumerable<string>)Named("RoomPlans").GetProperty("Workplaces").GetValue(null);

		static IEnumerable<string> HomeFronts =>
			((IDictionary)Named("Buildings.FacadeMap").GetField("BySprite", Any).GetValue(null)).Keys.Cast<string>()
			.Where(front => Homes.Any(front.StartsWith));

		static IReadOnlyList<Rect> WorkRooms(string front) =>
			(Rect[])((IDictionary)Named("RoomPlans").GetField("ByFront", Any).GetValue(null))[front];

		static IReadOnlyList<Rect> HomeRooms(string front) => (IReadOnlyList<Rect>)Named("HomePlan").GetMethod("Create")
			.Invoke(null, new[] { MapOf(front), front.Contains("Wide") ? 8 : front.Contains("Medium") || front.StartsWith("Highrise") ? 6 : 4 });

		[Test]
		public void NoRoomOfAWorkplaceCutsThroughItsFront([ValueSource(nameof(Workplaces))] string front) => Check(front, WorkRooms(front));

		[Test]
		public void NoRoomOfAHomeCutsThroughItsFront([ValueSource(nameof(HomeFronts))] string front) => Check(front, HomeRooms(front));

		[Test]
		public void StarterRoomsFitTheirWindows()
		{
			foreach (string front in HomeFronts.Where(name => name.StartsWith("Townhouse") || name.StartsWith("House_")))
			{
				var rooms = (IReadOnlyList<Rect>)Named("HomePlan").GetMethod("Create").Invoke(null, new[] { MapOf(front), 2 });
				Assert.AreEqual(2, rooms.Count);
				Check(front, rooms);
			}
		}

		[Test]
		public void EveryFrontWithRoomsHasAPlanForThem()
		{
			var supports = Named("HouseInterior").GetMethod("Supports", Any);
			var building = Named("Buildings.Building");
			foreach (var prefab in Resources.LoadAll<GameObject>("Buildings").Where(one => one.GetComponent(building) != null))
			{
				var place = prefab.GetComponent(building);
				if (!(bool)supports.Invoke(null, new object[] { place }) || place.GetType().Name is "Building_PublicService_MissileSilo")
					continue;
				var sprite = Get<SpriteRenderer>(place, "Facade").sprite;
				var plan = (IReadOnlyList<Rect>)Named("RoomPlans").GetMethod("For").Invoke(null, new object[] { place, sprite.name });
				Assert.NotNull(plan, $"{prefab.name} {sprite.name}");
				Assert.LessOrEqual(plan.Max(room => room.xMax), sprite.rect.width - OuterWall, sprite.name);
				Assert.Less(plan.Max(room => room.yMax), sprite.rect.height, sprite.name);
			}
		}

		static void Check(string front, IReadOnlyList<Rect> rooms)
		{
			var map = MapOf(front);
			var openings = Get<IReadOnlyList<Rect>>(map, "Windows").Append(Get<Rect>(map, "Door")).Select(Pixels).ToList();
			for (int i = 0; i < rooms.Count; i++)
			{
				var room = rooms[i];
				Assert.GreaterOrEqual(room.xMin, OuterWall, front);
				Assert.GreaterOrEqual(room.width, Narrowest, front);
				Assert.GreaterOrEqual(openings.Count(opening => Holds(room, opening)), 1, $"{front}: room {i} has no window or door");
				foreach (var opening in openings)
					Assert.IsTrue(Holds(room, opening) || !Inset(room).Overlaps(opening), $"{front}: room {i} cuts through {opening}");
				if (!front.StartsWith("Factory"))
					Assert.LessOrEqual(room.height, front == "Hardware" ? TallShop : room.yMin < 100 ? Mathf.Max(Doorway, Pixels(Get<Rect>(map, "Door")).height) : Storey, front);
				for (int other = 0; other < i; other++)
					Assert.IsFalse(Inset(room).Overlaps(rooms[other]), $"{front}: rooms {other} and {i}");
			}
		}

		static bool Holds(Rect room, Rect opening) =>
			opening.xMin > room.xMin - 1 && opening.xMax < room.xMax + 1 && opening.yMin > room.yMin - 1 && opening.yMax < room.yMax + 1;

		static Rect Inset(Rect room) => new(room.x + 1, room.y + 1, room.width - 2, room.height - 2);
	}
}
#endif
