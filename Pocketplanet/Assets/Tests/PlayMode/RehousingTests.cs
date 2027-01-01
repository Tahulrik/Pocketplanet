#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
    public class RehousingTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        const string Small = "SmallHouses/Building_Small_001";
        const string Medium = "MediumHouses/Building_Medium";

        static Type Game(string name) => Type.GetType(name + ", Assembly-CSharp", true);

        static object Get(object target, string name)
        {
            var property = target.GetType().GetProperty(name, Any);
            return property != null ? property.GetValue(target) : target.GetType().GetField(name, Any).GetValue(target);
        }

        static void Set(object target, string name, object value) => target.GetType().GetField(name, Any).SetValue(target, value);

        static object Call(object target, string name, params object[] values) =>
            target.GetType().GetMethod(name, Any).Invoke(target, values);

        static Component Home(string path) => Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path))
            .GetComponent("Building_Normal_Residence");

        static List<GameObject> Residents(Component home) => (List<GameObject>)Get(home, "Inhabitants");
        static Component Person(GameObject resident) => resident.GetComponent("Citizen_Civilian");
        static bool LivesIn(GameObject person, Component home) => ReferenceEquals(Get(Person(person), "HomeBuilding"), home);
        static bool Homeless(GameObject person) => (Object)Get(Person(person), "HomeBuilding") == null;

        static void Free(GameObject person)
        {
            if (Get(Person(person), "CurrentAction") is { } action)
                Call(action, "StopAction");
        }

        static IEnumerator Until(Func<bool> done, string what, float seconds = 20)
        {
            for (float wait = 0; !done() && wait < seconds; wait += Time.unscaledDeltaTime)
                yield return null;
            Assert.IsTrue(done(), what + Waiting());
        }

        static string Waiting()
        {
            var text = "";
            foreach (var seeker in (IEnumerable)Get(Game("Buildings.Rehousing").GetProperty("Current", Any).GetValue(null), "seekers"))
            {
                var person = (Component)Get(seeker, "Person");
                var promised = (Component)Get(seeker, "Promised");
                text += $"\nfree {Get(seeker, "IsFree")}, {Get(person, "CurrentState")}, {Get(person, "CurrentAction")}, stunned {Get(person, "isStunned")}, " +
                    $"inside {Get(person, "inBuilding")}, on screen {Call(seeker, "IsVisible", Camera.main)}, site {Get(seeker, "Site")}, " +
                    $"home {promised}, open {(promised != null ? Get(promised, "IsOperational") : null)}, at {person.transform.position}, home at {(promised != null ? promised.transform.position : default)}";
            }
            return text;
        }

        // A city with one home, so the test decides how much room there is.
        static IEnumerator EmptyCity()
        {
            yield return TestTown.Load();
            yield return null;
            yield return null;
            foreach (var home in Object.FindObjectsByType(Game("Buildings.Building_Normal_Residence")))
                Object.Destroy(((Component)home).gameObject);
            foreach (var person in Object.FindObjectsByType(Game("Citizens.Citizen_Civilian")))
                Object.Destroy(((Component)person).gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ResidentsMoveWhereThereIsRoomAndKeepTheirThings()
        {
            yield return EmptyCity();
            var lost = Home(Small);
            var other = Home(Medium);
            yield return Until(() => Residents(lost).Count == 1 && Residents(other).Count == 3, "Homes fill");
            Object.Destroy(Residents(other)[0]);
            yield return null;
            var resident = Residents(lost)[0];
            Set(Get(Person(resident), "stats"), "MoneyAmount", 73f);
            Call(lost, "Kill");
            Assert.IsTrue(resident != null && Homeless(resident), "Still on the planet");
            TakeOverCamera();
            yield return Until(() => LookAway(resident) && LivesIn(resident, other), "Moved");
            Assert.AreEqual(1, Residents(other).Count(person => person == resident));
            Assert.AreEqual(73f, Get(Get(Person(resident), "stats"), "MoneyAmount"));
        }

        static object Change(string name, params object[] values) =>
            Game("Buildings.HomeChange").GetMethod(name, Any).Invoke(null, values);

        [UnityTest]
        public IEnumerator ThePlayerMovesAResidentToAFreePlace()
        {
            yield return EmptyCity();
            var old = Home(Small);
            var other = Home(Medium);
            yield return Until(() => Residents(old).Count == 1 && Residents(other).Count == 3, "Homes fill");
            var resident = Residents(old)[0];
            Assert.IsFalse((bool)Change("TryMove", Person(resident), other, null), "It is full");
            Assert.IsTrue(LivesIn(resident, old));
            Object.Destroy(Residents(other)[0]);
            yield return null;
            Assert.IsTrue((bool)Change("TryMove", Person(resident), other, null));
            Assert.IsTrue(LivesIn(resident, other));
            Assert.AreEqual(1, Residents(other).Count(person => person == resident));
            CollectionAssert.DoesNotContain(Residents(old), resident);
        }

        [UnityTest]
        public IEnumerator SomebodyHomelessMayTakeThePlaceKeptForThem()
        {
            yield return EmptyCity();
            var lost = Home(Small);
            var other = Home(Medium);
            yield return Until(() => Residents(lost).Count == 1 && Residents(other).Count == 3, "Homes fill");
            var resident = Residents(lost)[0];
            Object.Destroy(Residents(other)[0]);
            yield return null;
            var rehousing = Game("Buildings.Rehousing").GetProperty("Current", Any).GetValue(null);
            Call(rehousing, "Displace", Person(resident));
            Call(rehousing, "Offer", other);
            Assert.AreEqual(0, Get(other, "Vacancies"), "The place is kept");
            Assert.IsTrue((bool)Change("TryMove", Person(resident), other, null));
            Assert.IsTrue(LivesIn(resident, other));
            Assert.AreEqual(0, Call(rehousing, "PromisedPlaces", other));
        }

        [UnityTest]
        public IEnumerator WhoeverMakesRoomLooksForAnotherHome()
        {
            yield return EmptyCity();
            var old = Home(Small);
            var other = Home(Medium);
            yield return Until(() => Residents(old).Count == 1 && Residents(other).Count == 3, "Homes fill");
            var resident = Residents(old)[0];
            var partner = Residents(other)[0];
            Assert.IsTrue((bool)Change("TryMove", Person(resident), other, Person(partner)));
            Assert.IsTrue(LivesIn(resident, other) && Homeless(partner));
            Assert.AreEqual(3, Residents(other).Count);
            CollectionAssert.Contains(Residents(other), resident);
            CollectionAssert.DoesNotContain(Residents(other), partner);
        }

        [UnityTest]
        public IEnumerator HomelessResidentsStayAndGetTheNextNewHome()
        {
            yield return EmptyCity();
            var lost = Home(Medium);
            var full = Home(Small);
            yield return Until(() => Residents(lost).Count == 3 && Residents(full).Count == 1, "Homes fill");
            var residents = Residents(lost).ToArray();
            Assert.IsTrue((bool)Call(lost, "TryAbandon"));
            yield return new WaitForSeconds(2);
            Assert.IsTrue(residents.All(person => person != null && Homeless(person)), "No room anywhere");
            Assert.AreEqual(1, Residents(full).Count);
            var built = Home(Medium);
            TakeOverCamera();
            yield return Until(() => LookAway(residents.FirstOrDefault(Homeless)) && residents.All(person => LivesIn(person, built)), "New home goes to the homeless", 40);
            Assert.AreEqual(3, Residents(built).Count(person => person != null), "Nobody else moved in");
        }

        [UnityTest]
        public IEnumerator ResidentsStayAtHomeDuringAnUpgrade()
        {
            yield return EmptyCity();
            var home = Home(Small);
            yield return Until(() => Residents(home).Count == 1, "Home fills");
            var resident = Residents(home)[0];
            var game = Game("GameHandler").GetField("Instance", Any).GetValue(null);
            var medium = Resources.Load<GameObject>("Buildings/" + Medium);
            Assert.IsTrue((bool)Call(Get(game, "ConstructionHandler"), "UpgradeSelectedBuilding", home, medium));
            Assert.IsFalse((bool)Call(Get(game, "ConstructionHandler"), "UpgradeSelectedBuilding", home, medium), "One upgrade at a time");
            Time.timeScale = 5;
            yield return Until(() => ((IList)Get(home, "PeopleInside")).Contains(resident), "Goes home during the work", 40);
            Assert.AreEqual("Small", Get(home, "buildingSize").ToString());
            Set(Get(home, "Work"), "worked", 1000f);
            yield return null;
            yield return null;
            Assert.AreEqual("Medium", Get(home, "buildingSize").ToString());
            Assert.IsTrue(LivesIn(resident, home));
            Assert.IsTrue(((IList)Get(home, "PeopleInside")).Contains(resident), "Nobody is put out when it is finished");
            yield return Until(() => Residents(home).Count == 3, "Newcomers move in");
        }

        [UnityTest]
        public IEnumerator WhoeverNoLongerFitsLooksForAnotherHome()
        {
            yield return EmptyCity();
            var home = Home(Medium);
            yield return Until(() => Residents(home).Count == 3, "Home fills");
            var people = Residents(home).ToArray();
            var game = Game("GameHandler").GetField("Instance", Any).GetValue(null);
            Assert.IsTrue((bool)Call(Get(game, "ConstructionHandler"), "UpgradeSelectedBuilding", home, Resources.Load<GameObject>("Buildings/" + Small)));
            Assert.AreEqual(3, people.Count(person => LivesIn(person, home)), "Until it is done");
            Set(Get(home, "Work"), "worked", 1000f);
            yield return null;
            yield return null;
            Assert.AreEqual(1, people.Count(person => LivesIn(person, home)));
            Assert.AreEqual(2, people.Count(Homeless));
        }

        [UnityTest]
        public IEnumerator OverseasMovesWaitUntilNobodyIsLooking([Values] bool wholePlanet)
        {
            yield return EmptyCity();
            var lost = Home(Small);
            var other = Home(Medium);
            yield return Until(() => Residents(lost).Count == 1 && Residents(other).Count == 3, "Homes fill");
            var resident = Residents(lost)[0];
            var host = Game2("PocketPlanet.Planet.PlanetHost");
            var planet = Get(host.GetProperty("Active", Any).GetValue(null), "Planet");
            var land = Activator.CreateInstance(Game2("PocketPlanet.Planet.LandMap"), Get(Get(planet, "Surface"), "Profile"), 1f);
            var frame = Get(planet, "Frame");
            var circumference = (float)Get(frame, "Circumference");
            float homeArc = Arc(frame, other.transform.position);
            float far = Enumerable.Range(0, 200).Select(i => i * circumference / 200)
                .First(arc => !(bool)Call(land, "SameLand", arc, homeArc) && !(bool)Call(land, "IsSea", arc));
            var coord = Activator.CreateInstance(Game2("PocketPlanet.Planet.PlanetCoord"), far, 0f);

            Free(resident);
            Call(lost, "Kill");
            Assert.IsFalse((bool)Get(Person(resident), "isStunned"));
            TakeOverCamera();
            Vector3 overseas = Place(frame, coord);
            Object.Destroy(Residents(other)[0]);
            for (float wait = 0; wait < 3; wait += Time.deltaTime)
            {
                Free(resident);
                resident.transform.position = overseas;
                Look(overseas);
                yield return null;
            }
            Assert.IsTrue(Homeless(resident), "Stays while in view");
            Assert.AreEqual(0, Get(other, "Vacancies"), "The place is kept");
            Call(other, "StartFire");
            yield return new WaitForSeconds(1);
            Assert.AreEqual(1, Get(other, "Vacancies"), "A burning home is given up");
            Call(other, "StopFire");
            if (wholePlanet)
                Camera.main.orthographicSize = 31;
            yield return Until(() =>
            {
                Look(wholePlanet ? Vector3.zero : -overseas);
                if (Homeless(resident))
                    Free(resident);
                return LivesIn(resident, other);
            }, "Moves unseen");
            Assert.IsTrue((bool)Get(Person(resident), "inBuilding"), "Arrives indoors");
        }

        static Type Game2(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);
        static float Arc(object frame, Vector3 position) => (float)Get(ToCoord(frame, position), "Arc");
        static object ToCoord(object frame, Vector3 position) => Convert(frame, "ToCoord", position);
        static Vector3 Place(object frame, object coord) => (Vector2)Convert(frame, "ToWorld", coord);

        static object Convert(object frame, string method, object value)
        {
            var found = frame.GetType().GetMethods(Any).First(m => m.Name == method && m.GetParameters().Length == 1);
            if (value is Vector3 position && found.GetParameters()[0].ParameterType == typeof(Vector2))
                value = (Vector2)position;
            var result = found.Invoke(frame, new[] { value });
            return result is Vector3 place ? (Vector2)place : result;
        }

        // The game keeps returning its own camera to the whole planet, where everyone is on screen.
        static void TakeOverCamera()
        {
            var game = Camera.main;
            var own = new GameObject("Test camera") { tag = "MainCamera" }.AddComponent<Camera>();
            own.orthographic = true;
            own.orthographicSize = 3;
            game.tag = "Untagged";
        }

        static bool LookAway(GameObject person)
        {
            if (person != null)
                Look(-person.transform.position);
            return true;
        }

        static void Look(Vector3 at) => Camera.main.transform.position = new Vector3(at.x, at.y, -15);

        [UnityTest]
        public IEnumerator DemolitionFlingsEveryoneOut()
        {
            yield return EmptyCity();
            var home = Home(Medium);
            var inside = (IList)Get(home, "PeopleInside");
            yield return Until(() => inside.Count == 3, "Everyone is home");
            var people = inside.Cast<GameObject>().ToArray();
            Call(home, "Kill");
            Assert.IsTrue(people.All(person => !(bool)Get(Person(person), "inBuilding") && person.transform.GetChild(0).gameObject.activeSelf));
            Time.timeScale = 5;
            yield return Until(() => people.All(person => !(bool)Get(Person(person), "isStunned")), "Everyone recovers");
        }

        [UnityTest]
        public IEnumerator TalkingToAStunnedPersonLetsThemRecover()
        {
            yield return EmptyCity();
            var home = Home(Medium);
            yield return Until(() => Residents(home).Count == 3, "Home fills");
            var speaker = Person(Residents(home)[0]);
            var listener = Person(Residents(home)[1]);
            Free(speaker.gameObject);
            Free(listener.gameObject);
            Set(listener, "CurrentAction", Activator.CreateInstance(Game("Citizens.Actions.StunAction"),
                listener, listener.gameObject, 1f, Vector2.zero, null));
            Set(speaker, "CurrentAction", Activator.CreateInstance(Game("Citizens.Actions.TalkAction"), speaker, listener, 5f));
            yield return null;
            yield return null;
            Assert.IsTrue((bool)Get(listener, "isStunned"));
            yield return Until(() => !(bool)Get(listener, "isStunned"), "Recovers", 5);
        }

        [TearDown]
        public void ResetTime() => Time.timeScale = 1;
    }
}
#endif
