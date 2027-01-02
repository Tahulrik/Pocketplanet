#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class AlienVisitTests : TownTest
    {
        static void Protect(bool on) => GameType("GodMode").GetProperty("ProtectCity", Members).SetValue(null, on);

        [TearDown]
        public void ResetProtection() => Protect(false);

        static Component Raid()
        {
            Assert.IsTrue((bool)Call(GameType("BuildingArrival"), "TryArrive", Get<object>(GameType("ArrivalGroup"), "Raid")));
            return Object.FindObjectsByType(GameType("Buildings.AlienShip")).Cast<Component>().Single(one => Get<bool>(one, "Hostile"));
        }

        [UnityTest]
        public IEnumerator TheBeamRechecksProtectionBeforeRemovingAnyone()
        {
            Component person = null;
            yield return Outside(Middle(Here), one => person = one);
            yield return Until(() => person.transform.GetChild(0).gameObject.activeInHierarchy, 10);
            var ship = Raid();
            yield return null;
            Put(person, ArcOf(ship));
            var raid = Get<object>(ship, "raid");
            Call(raid, "Advance", 6f);
            Assert.AreSame(person, Get<Component>(raid, "person"));
            Protect(true);
            Call(raid, "Advance", 3f);
            Assert.IsTrue(((IList)Get<object>(Home, "Inhabitants")).Contains(person.gameObject));
            Assert.IsTrue(Get<bool>(ship, "IsThreat"));
            Call(ship, "Repel", 16f);
            Assert.IsFalse(Get<bool>(ship, "IsThreat"));
        }

        [UnityTest]
        public IEnumerator AShotDoesDamageAndRunsOutOfAmmunition()
        {
            var ship = Raid();
            yield return null;
            var raid = Get<object>(ship, "raid");
            Set(raid, "shots", 3);
            Set(raid, "aimed", true);
            Set(raid, "building", Home);
            float before = Get<float>(Home, "Health");
            Call(raid, "Advance", 10f);
            Assert.Less(Get<float>(Home, "Health"), before);
            Call(raid, "Advance", 10f);
            Assert.AreEqual(4, Get<int>(raid, "shots"));
        }

        [UnityTest]
        public IEnumerator TheNoticeAndMenuTrackTheFlyingSaucer()
        {
            yield return Build("AlienShip", Middle(Here) + 2f);
            var camera = Get<object>(GameType("CameraRig"), "Controller");
            Call(GameType("ArrivalNotice"), "VisitBuilding", Made);
            var facade = Get<SpriteRenderer>(Made, "Facade");
            Assert.IsTrue((bool)Call(camera, "WatchingNow", facade.transform));
            var stand = Make("MenuStand", Made.gameObject, Frame);
            Assert.AreEqual("Circle", Get<object>(stand, "Shape").ToString());
            Assert.AreEqual((Vector2)Get<Vector3>(Made, "Centre"), Get<Vector2>(stand, "Anchor"));
        }

        [UnityTest]
        public IEnumerator TheShipStopsForBothBeamDirectionsAndCarriesItsPassengers()
        {
            Assert.IsTrue((bool)Call(GameType("BuildingArrival"), "TryArrive", Get<object>(GameType("ArrivalGroup"), "Aliens")));
            var ship = (Component)Object.FindAnyObjectByType(GameType("Buildings.AlienShip"));
            yield return Until(() => People("Citizen_Guest").Length == 4, 5);
            var flight = Get<object>(ship, "Flight");
            Assert.IsTrue(Get<bool>(flight, "Hovering"));
            float start = ArcOf(ship);
            Call(flight, "Advance", 1f);
            Assert.AreEqual(start, ArcOf(ship), .001f);
            yield return Until(() => !Get<bool>(flight, "Hovering"), 4);
            foreach (var explorer in People("Citizen_Guest"))
                Hold(explorer);
            var guest = People("Citizen_Guest").First();
            float destination = Middle(There);
            Put(guest, destination);
            var visit = SetAction(guest, "HomeStay", guest, ship, 30f);
            Call(visit, "ExecuteAction");
            Assert.IsFalse(Get<bool>(guest, "inBuilding"));
            Call(flight, "Advance", Frame.Circumference);
            Assert.Less(ArcRange.Distance(destination, ArcOf(ship), Frame.Circumference), .001f);
            Call(visit, "ExecuteAction");
            Assert.IsTrue(Get<bool>(guest, "inBuilding"));
            Assert.IsTrue(Get<bool>(flight, "Hovering"));
            Call(flight, "Advance", 1f);
            Assert.Less(ArcRange.Distance(destination, ArcOf(ship), Frame.Circumference), .001f);
            yield return Until(() => !Get<bool>(flight, "Hovering"), 4);
            Call(flight, "Advance", 1f);
            Assert.Greater(ArcRange.Distance(destination, ArcOf(ship), Frame.Circumference), 1f);
            Assert.Less(Vector3.Distance(guest.transform.position, Get<Vector3>(ship, "Centre")), .001f);
            Call(flight, "FlyTo", Shores(Here)[1] + .11f);
            Set(visit, "timer", 31f);
            Call(visit, "ExecuteAction");
            Assert.IsTrue(Get<bool>(guest, "inBuilding"));
            Call(flight, "FlyTo", Middle(Here));
            Call(visit, "ExecuteAction");
            Assert.IsTrue(Get<bool>(flight, "Hovering"));
            Assert.IsFalse(Get<bool>(guest, "inBuilding"));
            Assert.IsTrue(OnLand(guest, Here));
        }

        [UnityTest]
        public IEnumerator AMeteorDestroysTheAirborneHomeAndSparesTheStreetBelow()
        {
            yield return Build("AlienShip", ArcOf(Home));
            var ship = Made;
            yield return Until(() => People("Citizen_Guest").Length == 4, 5);
            float health = Get<float>(Home, "Health");
            var centre = Get<Vector3>(ship, "Centre");
            var meteor = Get<GameObject>(Get<Component>(Game, "MeteorHandler"), "meteor");
            var incoming = Object.Instantiate(meteor, centre + ship.transform.up, Quaternion.identity);
            incoming.GetComponent<Rigidbody2D>().linearVelocity = -ship.transform.up * 4f;
            yield return Until(() => ship == null, 3);
            yield return null;
            Assert.AreEqual(health, Get<float>(Home, "Health"));
            Assert.IsFalse(People("Citizen_Guest").Any(guest => guest.name.StartsWith("Alien_")));
        }

        [UnityTest]
        public IEnumerator BlockmanDrivesAwayOnlyTheRaider()
        {
            yield return Build("AlienShip", Middle(Here) + 2);
            var friendly = Made;
            var ship = Raid();
            TestTown.FlyOut(ship.transform.position);
            yield return Until(() => ship == null, 15);
            Assert.IsTrue(friendly != null);
            Assert.IsFalse(Get<bool>(friendly, "IsThreat"));
            Assert.IsFalse(Get<bool>(friendly, "CanMove"));
        }

    }
}
#endif
