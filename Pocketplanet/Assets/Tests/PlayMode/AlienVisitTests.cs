#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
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
            return (Component)Object.FindAnyObjectByType(GameType("Buildings.AlienShip"));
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
        public IEnumerator BlockmanDrivesAwayOnlyTheRaider()
        {
            yield return Build("AlienShip", Middle(Here) + 2);
            var friendly = Made;
            var ship = RaidBeside(friendly);
            Call(GameType("EventHandler"), "TriggerBlockman", System.Enum.Parse(GameType("EventCategory"), "BlockMan"),
                (Vector2)ship.transform.position, Resources.Load<GameObject>("Events/Blockman"), true);
            yield return Until(() => ship == null, 15);
            Assert.IsTrue(friendly != null);
            Assert.IsFalse(Get<bool>(friendly, "IsThreat"));
            Assert.IsFalse(Get<bool>(friendly, "CanMove"));
        }

        static Component RaidBeside(Component friendly)
        {
            Raid();
            return Object.FindObjectsByType(GameType("Buildings.AlienShip")).Cast<Component>().Single(one => one != friendly);
        }
    }
}
#endif
