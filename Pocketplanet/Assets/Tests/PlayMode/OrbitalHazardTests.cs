#if UNITY_EDITOR
using System.Collections;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class OrbitalHazardTests : SpaceportFixture
    {
        const string Flare = "Solar flare";
        const string Debris = "Space debris";
        static string Status => Get<string>(Get<object>(Orbit, "Hazards"), "Status");
        static int Satellites => Get<int>(Orbit, "Satellites");
        static float SiloArc(Component silo) => PlanetHost.Active.Planet.Frame.ToCoord(silo.transform.position).Arc;

        static void LoadSatellite(float arc)
        {
            var saved = System.Activator.CreateInstance(GameType("Saving.SavedValues"), Members, null, null, null);
            saved.GetType().GetMethod("Set", new[] { typeof(string), typeof(string) })
                .Invoke(saved, new object[] { "satellites", arc.ToString(CultureInfo.InvariantCulture) });
            Call(Orbit, "Load", saved);
        }

        static void HitSatellite()
        {
            var point = (Vector2)GameObject.Find("Communications satellite").transform.position;
            Assert.IsTrue((bool)Call(Orbit, "Intercept", point, point, .1f));
            Assert.AreEqual(0, Satellites);
        }

        static string Summon(string name)
        {
            var cards = (IEnumerable)GameType("GodModeEvent").GetField("All", Members).GetValue(null);
            var card = cards.Cast<object>().Single(item => Get<string>(item, "Name") == name);
            return (string)Call(card, "Start");
        }

        void LaunchSatellite()
        {
            Assert.IsTrue(Install(SiloPart.RocketPad));
            Assert.IsTrue((bool)Call(silo, "TryBuildRocket", game));
            Call(Get<object>(silo, "Pads"), "Advance", RocketYard.BuildSeconds);
            Assert.IsTrue((bool)Call(Orbit, "Launch", silo));
        }

        [UnityTest]
        public IEnumerator SatelliteWreckageCanHitAStationWithoutAnotherHeavyFragment()
        {
            LoadSatellite(SiloArc(silo) - .65f);
            AddPart(StationPart.Core);
            HitSatellite();
            Move(2);
            Assert.IsFalse(Plan.HasCore);
            Assert.AreEqual("falling debris", Get<string>(Orbit, "LossCause"));
            Assert.IsNull(Get<string>(Get<object>(Orbit, "Wreckage"), "Warning"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator AHeavyPieceReachesTheGroundAndBurnsANearbyBuilding()
        {
            LoadSatellite(SiloArc(silo) - 1.4f);
            Physics2D.SyncTransforms();
            float health = Get<float>(silo, "Health");
            HitSatellite();
            Move(1);
            Assert.AreEqual(health, Get<float>(silo, "Health"));
            Move(2);
            Assert.Less(Get<float>(silo, "Health"), health);
            Assert.IsTrue(Get<bool>(silo, "IsOnFire"));
            yield return null;
            Assert.IsNull(GameObject.Find("Hardware fragments"));
        }

        [UnityTest]
        public IEnumerator DebrisLeadsAMovingSatelliteAndClearsOneSlot()
        {
            LaunchSatellite();
            StringAssert.Contains("Launch", Summon(Debris));
            Move(4.1f);
            StringAssert.Contains("station", Summon(Flare));
            Summon(Debris);
            Assert.AreEqual(Debris, Status);
            for (int i = 0; i < 30; i++)
                Move(.1f);
            Assert.AreEqual(1, Satellites);
            for (int i = 0; i < 15; i++)
                Move(.1f);
            Assert.AreEqual(0, Satellites);
            Assert.AreEqual("Satellite lost", Status);
            Assert.AreEqual("space debris", Get<string>(Orbit, "LossCause"));
            Move(1);
            Move(4);
            Assert.IsNull(Status);
            yield return null;
            Assert.IsNull(GameObject.Find("Orbital hazard"));
        }

        [UnityTest]
        public IEnumerator OneFlareUsesOneShieldThenDebrisCanTakeAWing()
        {
            AddPart(StationPart.Core);
            AddPart(StationPart.Shield);
            AddPart(StationPart.Habitation);
            Summon(Flare);
            StringAssert.Contains("in progress", Summon(Debris));
            Move(3.9f);
            Assert.AreEqual(2, Plan.Wings);
            Assert.AreEqual(Flare, Status);
            Move(.2f);
            Assert.AreEqual(1, Plan.Wings);
            Assert.AreEqual("Shield", Get<string>(Orbit, "LastLoss"));
            Assert.IsNull(Get<string>(Get<object>(Orbit, "Wreckage"), "Warning"));
            Assert.AreEqual("a solar flare", Get<string>(Orbit, "LossCause"));
            Move(1);
            Summon(Debris);
            Move(4);
            Assert.AreEqual(0, Plan.Wings);
            Assert.IsTrue(Plan.HasCore);
            Assert.AreEqual("Habitation wing", Get<string>(Orbit, "LastLoss"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator FlareAtAnEmptySiteDoesNotHitAnotherTarget()
        {
            AddPart(StationPart.Core);
            Summon(Flare);
            HitStation();
            Move(4);
            Assert.AreEqual("Flare passed", Status);
            Assert.AreEqual("a meteor", Get<string>(Orbit, "LossCause"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator AFreeLaserStopsDebrisButCannotStopAFlare()
        {
            AddPart(StationPart.Core);
            AddPart(StationPart.Laser);
            var modules = Get<object>(Station, "Modules");
            Move(121);
            Summon(Debris);
            Move(2);
            Assert.AreEqual("Debris cleared", Status);
            Assert.AreEqual(0f, (float)Call(modules, "ChargeAt", 3));
            Assert.AreEqual(1, Plan.Wings);
            Move(121);
            Summon(Flare);
            Move(4);
            Assert.AreEqual(0, Plan.Wings);
            Assert.AreEqual("Defense laser", Get<string>(Orbit, "LastLoss"));
            yield return null;
        }
    }
}
#endif
