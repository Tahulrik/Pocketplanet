using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using Citizens.Actions;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Taps a visitor of the casino from the inside and tries every action, then looks at a guest inside and in the city. Needs the test level with every building.
public static class InsideActionsCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly Assembly Game = typeof(Building).Assembly;
    static readonly StringBuilder log = new();

    sealed class Host : MonoBehaviour { }

    static void Say(string line)
    {
        log.AppendLine($"{Time.unscaledTime,5:0} {line}");
        File.WriteAllText("Temp/inside-actions.txt", log.ToString());
    }

    static object Get(object from, string path)
    {
        foreach (string name in path.Split((char)46))
        {
            object next = null;
            for (var type = from?.GetType(); type != null; type = type.BaseType)
                if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property) { next = property.GetValue(from); break; }
                else if (type.GetField(name, Any | BindingFlags.DeclaredOnly) is { } field) { next = field.GetValue(from); break; }
            from = next;
        }
        return from;
    }

    static object Get2(string type, string name) => Game.GetType(type).GetProperty(name, Any).GetValue(null);

    static HouseInterior View => Object.FindAnyObjectByType<HouseInterior>();

    static string Row => string.Join(", ", Object.FindObjectsByType<Button>().Where(each => each.transform.parent.name == "Row")
        .OrderBy(each => each.transform.position.x).Select(each => each.name));

    static void Tap(CitizenBehaviour person)
    {
        var portraits = (IDictionary)Get(View, "household.portraits");
        ((RectTransform)Get(portraits[person.gameObject], "Root")).GetComponentInChildren<Button>().onClick.Invoke();
    }

    static void Press(string name)
    {
        var button = Object.FindObjectsByType<Button>().FirstOrDefault(each => each.name == name && each.transform.parent.name is "Row");
        Say($"press {name}: {(button ? button.interactable.ToString() : "MISSING")}");
        if (button)
            button.onClick.Invoke();
    }

    static void Send(CitizenBehaviour person, Building place)
    {
        person.CurrentAction?.StopAction();
        person.transform.position = place.transform.position;
        person.CurrentAction = (CitizenAction)System.Activator.CreateInstance(Game.GetType("Citizens.Actions.AttractionTrip"), Any, null, new object[] { person, place }, null);
    }

    public static string Run()
    {
        log.Clear();
        File.Delete("Temp/inside-actions.txt");
        Application.logMessageReceived += (message, trace, kind) =>
        {
            if (kind is LogType.Exception or LogType.Error)
                Say($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
        };
        new GameObject("inside actions").AddComponent<Host>().StartCoroutine(Live());
        return "started";
    }

    static WaitForSecondsRealtime Pause(float seconds = .6f) => new(seconds);

    static IEnumerator Live()
    {
        yield return new WaitForSeconds(3f);
        Game.GetType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Any).SetValue(null, false);
        yield return new WaitForSeconds(1f);
        Game.GetType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Any).SetValue(null, true);
        var casino = Object.FindObjectsByType<Casino>().First();
        typeof(AttractionBuilding).GetField("attendedUntil", Any).SetValue(casino, Time.time + 500f);
        var people = Object.FindObjectsByType<Citizen_Civilian>(FindObjectsInactive.Include).Where(person => person.HomeBuilding is Building_Normal_Residence);
        var resident = people.First(each => Choices(each).Count > 0);
        var guest = Object.FindObjectsByType<Citizen_Guest>(FindObjectsInactive.Include).First();
        Send(resident, casino);
        Send(guest, casino);
        yield return new WaitForSeconds(3f);
        GameHandler.Instance.CameraController.FocusOn(casino.transform);
        yield return new WaitForSeconds(2f);
        Send(resident, casino);
        Say("opens " + HouseInterior.Open(casino));
        yield return Pause(1.5f);

        Tap(resident);
        yield return Pause();
        Say("resident: " + Row);
        yield return Shoot("person");
        yield return PickFor(resident, "Home", casino);
        yield return PickFor(resident, "Job", casino);
        Tap(resident);
        yield return Pause();
        Press("Info");
        yield return Pause();
        yield return Shoot("info");
        Tap(resident);
        yield return Pause();
        Press("Edit");
        yield return Pause();
        Say($"editor open {CharacterEditor.IsOpen}");
        yield return Shoot("edit");
        typeof(CharacterEditor).GetMethod("Close", Any).Invoke(Object.FindAnyObjectByType<CharacterEditor>(), null);
        yield return Pause();
        Say($"editor closed {!CharacterEditor.IsOpen}, still inside {HouseInterior.IsOpen}, game runs {Time.timeScale}");

        Tap(guest);
        yield return Pause();
        Say("guest: " + Row);
        yield return Shoot("guest");
        Press("Follow");
        yield return Pause(1.5f);
        var controller = Game.GetType("CameraRig").GetProperty("Controller", Any).GetValue(null);
        Say($"left {!HouseInterior.IsOpen}, follows {controller.GetType().GetMethod("IsFollowing", Any).Invoke(controller, new object[] { guest.transform })}");
        foreach (var (person, picture) in new (CitizenBehaviour, string)[] { (guest, "city"), (resident, "city-resident") })
        {
            person.CurrentAction?.StopAction();
            yield return new WaitForSeconds(.3f);
            controller.GetType().GetMethod("Follow", Any).Invoke(controller, new object[] { person.transform });
            yield return new WaitForSeconds(1.2f);
            person.CurrentAction?.StopAction();
            yield return null;
            Time.timeScale = .02f;
            var selection = Get(Object.FindAnyObjectByType<WorldTapSelector>(), "Selection");
            selection.GetType().GetMethods(Any).First(method => method.Name == "Select").Invoke(selection, new object[] { person.gameObject });
            yield return Pause(1f);
            Say($"{picture}: inside a building {person.inBuilding}");
            yield return Shoot(picture);
            Time.timeScale = 1f;
        }
        foreach (var what in new[] { "Home", "Job" })
        {
            controller.GetType().GetMethod("Follow", Any).Invoke(controller, new object[] { resident.transform });
            yield return Pause(1f);
            var turn = GameHandler.Instance.CameraController.transform.up;
            float zoom = GameHandler.Instance.CameraController.CurrentZoomAmount;
            var catalog = ((IEnumerable)Game.GetType("CitizenActionProvider").GetMethod("For", Any).Invoke(null, new[] { resident, System.Activator.CreateInstance(Game.GetType("CityPersonScreen")) })).Cast<ContextAction>();
            catalog.First(each => each.Label == what).Execute(null);
            yield return Pause(1.5f);
            float wide = GameHandler.Instance.CameraController.CurrentZoomAmount;
            if (what == "Job")
                Object.FindObjectsByType<Button>().First(each => each.name == "Any job").onClick.Invoke();
            else
                Object.FindObjectsByType<Button>().First(each => each.name == "Cancel").onClick.Invoke();
            yield return Pause(1.5f);
            Say($"city {what}: zoom {zoom:0.00} > {wide:0.00} > {GameHandler.Instance.CameraController.CurrentZoomAmount:0.00}, turned {Vector2.Angle(turn, GameHandler.Instance.CameraController.transform.up):0.0} degrees, still picking {Picking}, kept {Get(resident, "KeptAt") != null}");
        }
        Say("DONE");
    }

    static SpriteRenderer Front(Building place) => (SpriteRenderer)Get(place, "Facade");

    static void TapAt(Vector2 point)
    {
        var finger = new Lean.Touch.LeanFinger { Index = 7, TapCount = 1, StartScreenPosition = point, LastScreenPosition = point, ScreenPosition = point };
        ((System.Delegate)typeof(Lean.Touch.LeanTouch).GetField("OnFingerTap", Any).GetValue(null)).DynamicInvoke(finger);
    }

    static bool Picking => (bool)Game.GetType("PlacePicker").GetProperty("IsOpen", Any).GetValue(null);

    static IEnumerator PickFor(Citizen_Civilian person, string what, Building from)
    {
        var camera = Camera.main;
        Press(what);
        yield return Pause(1.6f);
        var picker = Object.FindObjectsByType<MonoBehaviour>().First(each => each.GetType().Name == "PlacePicker");
        var places = ((IEnumerable)Get(picker, "places")).Cast<Building>().ToList();
        Say($"{what}: picking {Picking}, left the building {!HouseInterior.IsOpen}, {places.Count} buildings light up");
        yield return Shoot("pick-" + what);
        var inView = places.Where(each => camera.pixelRect.Contains(camera.WorldToScreenPoint(Front(each).bounds.center))).ToList();
        Say($"{inView.Count} of them in view");
        var place = inView.FirstOrDefault(each => each != (Get(person, "Job.Place") as Building) && each != from) ?? places[0];
        var hit = (Building)Get(picker, "highlights").GetType().GetMethod("At", Any).Invoke(Get(picker, "highlights"), new object[] { (Vector2)Front(place).bounds.center, .1f });
        Say($"a tap on {place.name} finds {(hit ? hit.name : "nothing")}");
        TapAt(camera.WorldToScreenPoint(Front(place).bounds.center));
        yield return Pause();
        yield return Shoot("card-" + what);
        var card = Object.FindObjectsByType<Button>().Where(each => each.transform.parent.name == "Card" && each.name != "Back").ToList();
        string before = what == "Home" ? person.HomeBuilding.name : Work(person);
        var spot = card.First(each => what == "Home" ? each.name != "Free place" : each.name == "Now shift" && (!each.TryGetComponent<CanvasGroup>(out var group) || group.interactable));
        var replaced = what == "Job" ? ((IEnumerable)Get(Get(place, "Staff"), "Posts")).Cast<object>().Select(post => Get(post, "Worker.Person") as Citizen_Civilian).FirstOrDefault() : null;
        spot.onClick.Invoke();
        yield return Pause(2.5f);
        Say($"{what}: {before} > {(what == "Home" ? person.HomeBuilding.name : Work(person))}, right place {(what == "Home" ? person.HomeBuilding == place : Get(person, "KeptAt.Place") as Building == place)}, still picking {Picking}, back inside {HouseInterior.IsOpen}");
        if (replaced != null)
            Say($"replaced {replaced.name}: now {Work(replaced)}, kept {Get(replaced, "KeptAt") != null}");
        if (!HouseInterior.IsOpen)
            HouseInterior.Open(from);
        yield return Pause(1f);
        yield return Shoot("back-" + what);
        if (what == "Home" || !((IDictionary)Get(View, "household.portraits")).Contains(person.gameObject))
            Send(person, from);
        yield return Pause(1.5f);
        Tap(person);
        yield return Pause();
    }

    static string Work(Citizen_Civilian person) => (string)Game.GetType("Citizens.Jobs.WorkerStatus").GetMethod("WorkOf", Any).Invoke(null, new object[] { person });

    static List<Building_Normal_Residence> Choices(Citizen_Civilian person) =>
        ((IEnumerable<Building_Normal_Residence>)Game.GetType("Buildings.HomeChange").GetMethod("ChoicesFor", Any).Invoke(null, new object[] { person })).ToList();

    static IEnumerator Shoot(string name)
    {
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/act-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
