#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class CityAudioTests : TownTest
    {
        static Component Manager => GameObject.Find("AudioManager").GetComponent("AudioManager");
        static object Cue(string name) => System.Enum.Parse(GameType("CityCue"), name);

        static bool Audible(string name) => Manager.GetComponents<AudioSource>()
            .Any(s => s.clip && s.clip.name == name && s.loop && s.volume > 0);

        [Test]
        public void EveryDailyEventAndJingleHasAnImportedClip()
        {
            var cues = System.Enum.GetNames(GameType("Jingle"));
            foreach (string kind in System.Enum.GetNames(GameType("BudgetEvent")).Where(name => name != "None"))
                CollectionAssert.Contains(cues, kind);
            foreach (var cue in cues)
            {
                var clip = Resources.Load<AudioClip>("Audio/Events/Jingle" + cue);
                Assert.IsTrue(clip != null && clip.length > .1f && clip.length < 3f, cue);
            }
        }

        [UnityTest]
        public IEnumerator TheDenAndItsClearanceHaveGlobalCuesOnlyOnSuccess()
        {
            var jingles = Get<object>(Manager, "jingles");
            Call(jingles, "Stop");
            var source = Get<AudioSource>(jingles, "source");
            object StartEvent(string kind) => Call(GameType("BudgetEffects"), "TryStart",
                System.Enum.Parse(GameType("BudgetEvent"), kind), Game);
            Assert.IsNull(StartEvent("HideoutCleared"));
            Assert.Zero(source.volume);
            Assert.IsNotNull(StartEvent("CriminalDen"));
            Assert.AreEqual("JingleCriminalDen", source.clip.name);
            Assert.Zero(source.spatialBlend);
            Assert.Zero(source.panStereo);
            Assert.Greater(source.volume, 0);
            Assert.IsNotNull(StartEvent("HideoutCleared"));
            Assert.AreEqual("JingleCriminalDen", source.clip.name);
            // A rainbow may bring its own jingle right after this one.
            for (float end = Time.unscaledTime + source.clip.length + .1f; Time.unscaledTime < end && source.clip.name != "JingleHideoutCleared";)
                yield return null;
            Assert.AreEqual("JingleHideoutCleared", source.clip.name);
        }

        [UnityTest]
        public IEnumerator RepeatedShowsDoNotDelayTheNextIncident()
        {
            var jingles = Get<object>(Manager, "jingles");
            Call(jingles, "Stop");
            var source = Get<AudioSource>(jingles, "source");
            var rainbow = System.Enum.Parse(GameType("Jingle"), "Rainbow");
            for (int i = 0; i < 10; i++)
                Call(Manager, "Notify", rainbow);
            Call(Manager, "Notify", System.Enum.Parse(GameType("Jingle"), "Storm"));
            Assert.AreEqual(1, Get<int>(Get<object>(jingles, "pending"), "Count"));
            yield return new WaitForSecondsRealtime(source.clip.length + .1f);
            Assert.AreEqual("JingleStorm", source.clip.name);
        }

        [UnityTest]
        public IEnumerator APreventedRobberyPlaysThePreventionCueAndMuteSuppressesJingles()
        {
            yield return Until(() => People("Citizen_Civilian").Length > 0, 60);
            var jingles = Get<object>(Manager, "jingles");
            Call(jingles, "Stop");
            var source = Get<AudioSource>(jingles, "source");
            Call(Get<object>(GameType("CityGuests"), "Current"), "LearnPlan");
            var kind = System.Enum.Parse(GameType("BudgetEvent"), "Robber");
            Assert.AreEqual("Attack called off", Call(GameType("BudgetEffects"), "TryStart", kind, Game));
            Assert.AreEqual("JingleFoiled", source.clip.name);
            Assert.AreEqual(0, Get<int>(Get<object>(jingles, "pending"), "Count"));
            Call(jingles, "Stop");
            Set(Manager, "effectsVolume", 0f);
            Assert.AreEqual("Robber arrived", Call(GameType("BudgetEffects"), "TryStart", kind, Game));
            Assert.Zero(source.volume);
            Assert.AreEqual(0, Get<int>(Get<object>(jingles, "pending"), "Count"));
        }

        [UnityTest]
        public IEnumerator ADisasterInterruptsTheLocalFireBell()
        {
            yield return null;
            var sources = Manager.GetComponents<AudioSource>();
            var bell = sources.Single(s => s.clip.name == "FireBell");
            var alarm = sources.Single(s => s.clip.name == "Alarm");
            Call(Manager, "FireStarted", Home.gameObject);
            Assert.Greater(bell.volume, 0);
            Assert.Zero(alarm.volume);
            Call(Manager, "Warn");
            Assert.IsFalse(bell.isPlaying);
            Assert.Greater(alarm.volume, 0);
            Assert.Greater(alarm.clip.length, bell.clip.length);
        }

        [UnityTest]
        public IEnumerator OneSirenSoundsUntilTheLastIncomingMeteorBursts()
        {
            Time.timeScale = 1;
            var handler = Get<Component>(Game, "MeteorHandler");
            var point = (Vector2)Home.transform.position;
            Call(handler, "SpawnMeteor", point);
            Call(handler, "SpawnMeteor", -point);
            var meteors = Object.FindObjectsByType(GameType("MeteorImpact")).Cast<Component>().ToArray();
            Assert.AreEqual(2, meteors.Length);
            foreach (var meteor in meteors)
                meteor.GetComponent<Rigidbody2D>().simulated = false;

            yield return null;
            Assert.IsTrue(Audible("MeteorSiren"));
            Assert.Zero(Manager.GetComponents<AudioSource>().Single(s => s.clip.name == "Alarm").volume);
            Call(meteors[0], "ShootDown");
            yield return new WaitForSecondsRealtime(.35f);
            Assert.IsTrue(Audible("MeteorSiren"));
            Call(meteors[1], "ShootDown");
            yield return new WaitForSecondsRealtime(.35f);
            Assert.IsFalse(Audible("MeteorSiren"));
        }

        [UnityTest]
        public IEnumerator PlanetViewKeepsNearbyConstructionAudible()
        {
            var camera = Camera.main;
            var controller = Get<object>(GameType("CameraRig"), "Controller");
            Set(controller, "CurrentZoomAmount", .1f);
            yield return new WaitForSecondsRealtime(1.2f);
            Call(Manager, "ConstructionAt", camera.ViewportToWorldPoint(new Vector3(.5f, .5f, 10)));
            yield return null;
            Assert.IsTrue(Audible("Construction"));
            Assert.IsTrue(Audible("Orbit"));
        }

        [UnityTest]
        public IEnumerator InspectingAnotherRoomReplacesThePreviousSound()
        {
            Call(Get<object>(Home, "Rooms"), "GrowTo", 4);
            Time.timeScale = 1;
            Assert.IsTrue((bool)Call(GameType("CityInterior"), "Open", Home.gameObject));
            yield return new WaitForSecondsRealtime(.7f);
            var view = Object.FindAnyObjectByType(GameType("HouseInterior"));
            var inspector = Get<object>(view, "inspector");
            var rooms = Get<IEnumerable>(Home, "InteriorRooms").Cast<object>().ToArray();
            Assert.IsTrue(Audible("Home"));
            Call(inspector, "Select", rooms[1]);
            yield return new WaitForSecondsRealtime(.6f);
            Assert.IsTrue(Audible("Pages"));
            Assert.IsFalse(Audible("Home"));
            Call(inspector, "Select", rooms[3]);
            yield return new WaitForSecondsRealtime(.6f);
            Assert.IsTrue(Audible("Cook"));
            Assert.IsFalse(Audible("Pages"));
            Call(inspector, "Dismiss");
            yield return new WaitForSecondsRealtime(.6f);
            Assert.IsTrue(Audible("Home"));
            Assert.IsFalse(Audible("Cook"));
        }

        [UnityTest]
        public IEnumerator UndergroundFocusChangesWithTheRoomAndIgnoresARuin()
        {
            Time.timeScale = 1;
            float arc = Middle(Here);
            var vault = (Component)Call(District("Vaults"), "Build", arc);
            var bunker = (Component)Call(District("Network"), "Build", arc + 1.2f);
            Assert.IsNotNull(vault);
            Assert.IsNotNull(bunker);
            var rig = Get<object>(GameType("CameraRig"), "Controller");
            rig.GetType().GetMethod("FocusOn", new[] { typeof(Vector2) }).Invoke(rig,
                new object[] { Frame.ToWorld(new PlanetCoord(arc + .45f, -.6f)) });
            yield return new WaitForSecondsRealtime(3);
            // The coins of the daily award go before the sound of a selection.
            var bank = Object.FindAnyObjectByType(GameType("BankEventHandler"));
            yield return Until(() => Get<int>(bank, "DayNumber") > 0 && !Get<bool>(Get<object>(bank, "news"), "HasAward"), 60);
            yield return new WaitForSecondsRealtime(.5f);
            var selection = Get<Selection>(Object.FindAnyObjectByType(GameType("WorldTapSelector")), "Selection");
            var accents = Get<object>(Get<object>(Manager, "City"), "accents");
            var feedback = Get<AudioSource>(accents, "feedback");
            selection.Select(bunker.gameObject);
            Assert.AreEqual("Seal", feedback.clip.name);
            yield return new WaitForSecondsRealtime(.9f);
            Assert.IsTrue(Audible("Shelter"));
            Assert.IsFalse(Audible("Secure"));
            selection.Select(vault.gameObject);
            Assert.AreEqual("Unlock", feedback.clip.name);
            yield return new WaitForSecondsRealtime(.9f);
            Assert.IsTrue(Audible("Secure"));
            Assert.IsFalse(Audible("Shelter"));
            Call(vault, "TakeDamage", 1000f);
            yield return new WaitForSecondsRealtime(.9f);
            Assert.IsFalse(Audible("Secure"));
            Assert.IsTrue(Audible("Shelter"));
        }

        [UnityTest]
        public IEnumerator DescendingSoftensMusicAndSurfaceFootsteps()
        {
            Time.timeScale = 1;
            var rig = Get<object>(GameType("CameraRig"), "Controller");
            var focus = rig.GetType().GetMethod("FocusOn", new[] { typeof(Vector2) });
            var sources = Manager.GetComponents<AudioSource>();
            var music = sources.Single(s => s.clip.name == "Planet");
            var stomp = sources.Single(s => s.clip.name == "Stomp");
            var cue = System.Enum.Parse(GameType("Cue"), "Stomp");
            var street = Frame.ToWorld(new PlanetCoord(Middle(Here), 0));

            focus.Invoke(rig, new object[] { street });
            yield return new WaitForSecondsRealtime(3);
            Call(Manager, "At", cue, (Vector3)street, .29f, 0f, 1f, 0f);
            float streetMusic = music.volume;
            float streetStep = stomp.volume;
            Assert.Greater(streetMusic, 0);
            Assert.Greater(streetStep, 0);

            focus.Invoke(rig, new object[] { Frame.ToWorld(new PlanetCoord(Middle(Here), -.68f)) });
            yield return new WaitForSecondsRealtime(3);
            Call(Manager, "At", cue, (Vector3)street, .29f, 0f, 1f, 0f);
            Assert.IsTrue(Audible("Tunnel"));
            Assert.That(music.volume, Is.InRange(.01f, streetMusic * .7f));
            Assert.That(stomp.volume, Is.InRange(.001f, streetStep * .4f));
        }

        [UnityTest]
        public IEnumerator ABusyStreetSharesTwoLoopsAndReservesFeedback()
        {
            yield return null;
            var city = Get<object>(Manager, "City");
            var loops = Get<object>(city, "loops");
            var voices = Get<AudioSource[]>(loops, "voices");
            int count = Manager.GetComponents<AudioSource>().Length;
            for (int i = 0; i < 80; i++)
            {
                Call(loops, "Offer", Cue("Traffic"), .12f, .4f, 1f, false);
                Call(loops, "Offer", Cue("Shower"), .16f, 0f, 1f, false);
                Call(loops, "Offer", Cue("Hose"), .2f, -.4f, 1f, false);
                Call(loops, "Mix", 1f);
            }
            CollectionAssert.AreEquivalent(new[] { "Shower", "Hose" }, voices.Select(s => s.clip.name));
            Assert.LessOrEqual(voices.Sum(s => s.volume), .221f);
            Assert.IsTrue(voices.All(s => s.volume > 0));
            for (int i = 0; i < 80; i++)
            {
                Call(loops, "Offer", Cue("Tunnel"), .075f, 0f, 1f, false);
                Call(loops, "Offer", Cue("Rail"), .16f, 0f, 1f, false);
                Call(loops, "Offer", Cue("Shelter"), .064f, .42f, 1f, true);
                Call(loops, "Mix", 1f);
                Assert.LessOrEqual(voices.Sum(s => s.volume), .221f);
            }
            CollectionAssert.AreEquivalent(new[] { "Rail", "Shelter" }, voices.Select(s => s.clip.name));
            var accents = Get<object>(city, "accents");
            Call(accents, "Stop");
            var surface = System.Enum.Parse(GameType("CityLayer"), "Surface");
            Call(accents, "Play", Cue("Rifle"), .2f, 0f, .55f, surface);
            Call(accents, "Play", Cue("Cannon"), .2f, 0f, 1f, surface);
            Call(accents, "Inspect", Cue("Relay"), 1f);
            Assert.AreEqual("Relay", Get<AudioSource>(accents, "feedback").clip.name);
            Call(accents, "Feedback", Cue("Accept"), 1f);
            Call(accents, "Inspect", Cue("Door"), 1f);
            Assert.AreEqual("Rifle", Get<AudioSource>(accents, "first").clip.name);
            Assert.AreNotEqual("Cannon", Get<AudioSource>(accents, "second").clip.name);
            Assert.AreEqual("Accept", Get<AudioSource>(accents, "feedback").clip.name);
            Assert.AreEqual(count, Manager.GetComponents<AudioSource>().Length);
        }
    }
}
#endif
