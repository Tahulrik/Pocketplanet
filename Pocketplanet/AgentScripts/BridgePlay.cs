using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

// Bridges every sea in Play Mode: drags the first from the menu, adds a walkway, and drops one with a person on it.
// Pictures land in Temp/bridge-play-*.png.
public static class BridgePlay
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly StringBuilder log = new StringBuilder();
    const string Report = "Temp/bridge-play.log";
    static LeanTouch touch;

    static IPlanet World => PlanetHost.Active.Planet;
    static Assembly GameCode => typeof(Building).Assembly;

    // The command line gives up after 30 seconds, so these return at once and write Temp/bridge-play.log at the end.
    public static string Run() => Begin(Placing());
    public static string RunUse() => Begin(Using());

    public static string RunFall() => Begin(FallingUnderfoot());

    public static string RunLooks() => Begin(Looks());

    public static string RunCars() => Begin(Cars());

    static string Begin(IEnumerator steps)
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        File.Delete(Report);
        log.Clear();
        GameCode.GetType("Saving.CitySaver").GetMethod("Stop", Any).Invoke(null, new object[] { "a bridge check is running" });
        GameHandler.Instance.StartCoroutine(Watch(steps));
        return "started";
    }

    static IEnumerator Watch(IEnumerator steps)
    {
        Application.logMessageReceived += Note;
        var nested = new Stack<IEnumerator>();
        nested.Push(steps);
        string end = "done";
        while (nested.Count > 0)
        {
            bool more;
            try { more = nested.Peek().MoveNext(); }
            catch (System.Exception problem) { end = "FAILED " + problem; break; }
            if (!more)
                nested.Pop();
            else if (nested.Peek().Current is IEnumerator inner && inner is not CustomYieldInstruction)
                nested.Push(inner);
            else
                yield return nested.Peek().Current;
        }
        Time.timeScale = 1f;
        Application.logMessageReceived -= Note;
        File.WriteAllText(Report, log + end);
    }

    static void Note(string text, string trace, LogType type)
    {
        if (type == LogType.Exception || type == LogType.Error)
            log.AppendLine($"!! {text} {trace.Split('\n').FirstOrDefault()}");
    }

    static IEnumerator Placing()
    {
        GameHandler.Instance.AddGamePoints(30);
        var seas = AllSeas();
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
        yield return Look(seas[0], .75f);
        yield return DragCard(seas[0]);
        LeanTouch.Instances.Remove(touch);
        touch.enabled = true;
        yield return new WaitForSeconds(2f);
        yield return Shoot("site");
    }

    static IEnumerator Using()
    {
        GameHandler.Instance.AddGamePoints(30);
        var seas = AllSeas();
        log.AppendLine("seas " + string.Join(", ", seas.Select(sea => $"{sea.Center:0.0} wide {sea.Length:0.00}")));
        var builder = Object.FindAnyObjectByType<ConstructionHandler>();
        var prefab = Resources.Load<GameObject>("Buildings/Landmarks/Bridge");
        foreach (var sea in seas)
            log.AppendLine($"placed on {sea.Center:0.0}: {Call(builder, "TryPlaceConstructionSite", (Vector2)World.Frame.ToWorld(new PlanetCoord(sea.Center, 0f)), prefab, null)}");
        log.AppendLine($"again on {seas[1].Center:0.0}: {World.Placement.Check(PlanetFootprint.For(prefab), seas[1].Center).Reason}, "
            + $"on land: {World.Placement.Check(PlanetFootprint.For(prefab), seas[0].Center + seas[0].Length / 2f + 3f).Reason}");
        foreach (var site in Object.FindObjectsByType<Building_ConstructionSite>())
            site.BuildingProgress = 95f;
        for (int i = 0; i < 100 && Bridges().Count(bridge => bridge.Ready()) < seas.Count; i++)
            yield return new WaitForSeconds(.1f);
        log.AppendLine($"bridges ready: {Bridges().Count(bridge => bridge.Ready())}");
        for (int i = 0; i < seas.Count; i++)
        {
            yield return Look(seas[i], .5f);
            yield return Shoot("look" + i);
        }
        var last = seas[seas.Count - 1];
        yield return AddWalkway(last);
        yield return Traffic(last);
        yield return Collapse(last);
    }

    static IEnumerator Traffic(ArcRange sea)
    {
        float length = World.Frame.Circumference, half = sea.Length / 2f;
        var factory = Put("Factory", ArcRange.Wrap(sea.Center - half - 1.5f, length));
        var shop = Put("Building_Normal_Store_Donut", ArcRange.Wrap(sea.Center + half + 1.5f, length));
        yield return new WaitForSeconds(1f);
        log.AppendLine($"factory at {ArcOf(factory):0.0} ready {factory.Ready()}, shop at {ArcOf(shop):0.0} ready {shop.Ready()}");
        var person = Object.FindObjectsByType<Citizens.CitizenBehaviour>().FirstOrDefault(one => !one.inBuilding && one.GetType().Name == "Citizen_Civilian");
        if (person != null)
        {
            Stand(person, ArcRange.Wrap(sea.Center - half - .5f, length));
            person.stats.MoneyAmount = 500f;
            person.CurrentAction = new Citizens.Actions.BuyFromStore(person, (Building_Normal_Service)shop);
        }
        bool van = false, walker = false, arrived = false;
        for (float end = Time.time + 40f; Time.time < end && !(van && walker && arrived);)
        {
            var truck = GameObject.Find("Delivery van");
            if (!van && truck != null && truck.GetComponent<SpriteRenderer>().enabled && sea.Contains(ArcOf(truck.transform)))
            {
                van = true;
                yield return new WaitForSeconds(1.5f);
                yield return Shoot("van");
            }
            if (!walker && person != null && !person.inBuilding && sea.Contains(ArcOf(person)))
            {
                walker = true;
                yield return new WaitForSeconds(2f);
                yield return Shoot("walker");
            }
            arrived |= person != null && person.inBuilding && ArcRange.Wrap(ArcOf(person) - sea.Center, length) < length / 2f;
            Time.timeScale = 2f;
            yield return null;
        }
        Time.timeScale = 1f;
        log.AppendLine($"van crossed {van}, person found {person != null}, walked over {walker}, reached the shop {arrived}");
    }

    static object AddWalkwayTo(Building bridge) =>
        Call(bridge, "TryUpgrade", GameCode.GetType("Buildings.BridgeUpgrade").GetField("Walkway", Any).GetValue(null), GameHandler.Instance);

    static object KindOf(Component bridge) => typeof(Building).Assembly.GetType("Buildings.Bridge").GetProperty("Kind", Any).GetValue(bridge);

    // Goes through the menu itself, one tap at a time.
    static IEnumerator Looks()
    {
        GameHandler.Instance.AddGamePoints(20);
        var seas = AllSeas();
        var kinds = GameCode.GetType("Buildings.BridgeKinds");
        var builder = Object.FindAnyObjectByType<ConstructionHandler>();
        var prefab = Resources.Load<GameObject>("Buildings/Landmarks/Bridge");
        var expected = new List<object>();
        foreach (var sea in seas)
        {
            expected.Add(kinds.GetProperty("Upcoming", Any).GetValue(null));
            Call(builder, "TryPlaceConstructionSite", (Vector2)World.Frame.ToWorld(new PlanetCoord(sea.Center, 0f)), prefab, null);
            yield return null;
            yield return null;
        }
        foreach (var site in Object.FindObjectsByType<Building_ConstructionSite>())
            site.BuildingProgress = 95f;
        for (int i = 0; i < 100 && Bridges().Count(bridge => bridge.Ready()) < seas.Count; i++)
            yield return new WaitForSeconds(.1f);
        for (int i = 0; i < seas.Count; i++)
            log.AppendLine($"sea {seas[i].Length:0.00}: promised {expected[i]}, built {KindOf(Over(seas[i]))}");
        var chosen = seas[0];
        var target = Over(chosen);
        yield return Look(chosen, .5f);
        AddWalkwayTo(target);
        yield return new WaitForSeconds(12.5f);
        var selector = Object.FindAnyObjectByType<WorldTapSelector>();
        foreach (string look in new[] { "Beam", "Arch", "Suspension", "Beam" })
        {
            if (look.StartsWith(KindOf(target).ToString()))
                continue;
            selector.Selection.Select(target.gameObject);
            yield return new WaitForSecondsRealtime(1f);
            yield return Tap(selector, "Upgrade");
            yield return Shoot("choices");
            yield return Tap(selector, look);
            yield return Shoot("question-" + look.Split(' ')[0]);
            log.AppendLine("asked, buttons: " + string.Join(", ", Labels(selector)));
            int points = GameHandler.Instance.gamePoints;
            yield return Tap(selector, "Confirm");
            yield return new WaitForSeconds(1.5f);
            yield return Shoot("look-work");
            yield return new WaitForSeconds(5.5f);
            log.AppendLine($"{look}: now {KindOf(target)}, points {points} -> {GameHandler.Instance.gamePoints}, walk {Joined("Land", chosen)}, drive {Joined("Roads", chosen)}");
            yield return Shoot("now-" + look.Split(' ')[0]);
            selector.Selection.Select(null);
            yield return new WaitForSecondsRealtime(.3f);
        }
    }

    // A resident with a car goes shopping over a bridge without a walkway, and home again.
    static IEnumerator Cars()
    {
        var sea = AllSeas().OrderBy(one => one.Length).First();
        float length = World.Frame.Circumference, half = sea.Length / 2f;
        Put("Bridge", sea.Center);
        var shop = Put("Building_Normal_Store_Donut", ArcRange.Wrap(sea.Center + half + 1.5f, length));
        yield return new WaitForSeconds(1f);
        Citizen_Civilian person = null;
        for (float end = Time.time + 60f; Time.time < end && person == null;)
        {
            person = Object.FindObjectsByType<Citizen_Civilian>().FirstOrDefault(one => !one.inBuilding && one.stats.CurrentStatus == Status.Alive);
            yield return null;
        }
        person.CurrentAction?.StopAction();
        person.transform.position = World.Frame.ToWorld(new PlanetCoord(ArcRange.Wrap(sea.Center - half - 2f, length), 0f));
        person.stats.MoneyAmount = 500f;
        typeof(ShoppingNeeds).GetProperty("OwnsCar").SetValue(person.Needs, true);
        for (int trip = 0; trip < 2; trip++)
        {
            Building target = trip == 0 ? shop : person.HomeBuilding;
            person.CurrentAction = trip == 0 ? new Citizens.Actions.BuyFromStore(person, (Building_Normal_Service)target)
                : new Citizens.Actions.HomeVisit(person, (Building_Normal_Residence)target);
            var errand = person.CurrentAction;
            bool seen = false, ashore = false;
            Call(GameHandler.Instance.CameraController, "SetZoomLevel", 1f);
            GameHandler.Instance.CameraController.Follow(person.transform);
            for (float end = Time.time + 60f; Time.time < end && person.CurrentAction == errand && !target.PeopleInside.Contains(person.gameObject);)
            {
                float arc = World.Frame.ToCoord(person.transform.position).Arc;
                if (trip == 1 && !ashore && seen && ArcRange.Distance(arc, sea.Center, length) > half + .8f)
                {
                    ashore = true;
                    yield return Shoot("car-ashore");
                }
                if (!seen && ArcRange.Distance(arc, sea.Center, length) < half * .3f)
                {
                    seen = true;
                    yield return Shoot("car-" + trip);
                }
                yield return null;
            }
            GameHandler.Instance.CameraController.StopFollowing();
            log.AppendLine($"  now {person.CurrentAction?.GetType().Name ?? "nothing"} {person.CurrentState}, {person.stats.CurrentStatus}, bridges {Bridges().Count(bridge => bridge.Ready())}, at {World.Frame.ToCoord(person.transform.position).Arc:0.0} sea {sea.Center:0.0}, target {World.Frame.ToCoord(target.transform.position).Arc:0.0}");
            log.AppendLine($"trip {trip}: over the sea {seen}, inside {target.PeopleInside.Contains(person.gameObject)}, car {Where(person)}");
            yield return Look(new ArcRange(World.Frame.ToCoord(target.transform.position).Arc - .1f, .2f, length), .9f);
            yield return Shoot("car-parked-" + trip);
            for (float end = Time.time + 30f; Time.time < end && person.inBuilding && trip == 0;)
                yield return null;
        }
    }

    static object Where(Citizen_Civilian person)
    {
        var car = typeof(Citizen_Civilian).GetProperty("Car", Any).GetValue(person);
        return car.GetType().GetProperty("Whereabouts", Any).GetValue(car);
    }

    static IEnumerable<string> TextsOf(Component button) => button.GetComponentsInChildren<MaskableGraphic>()
        .Select(graphic => graphic.GetType().GetProperty("text")?.GetValue(graphic) as string).Where(text => !string.IsNullOrEmpty(text));

    static IEnumerable<string> Labels(Component root) => root.GetComponentsInChildren<Button>().Select(button => string.Join("/", TextsOf(button)));

    static IEnumerator Tap(Component root, params string[] names)
    {
        var button = root.GetComponentsInChildren<Button>().FirstOrDefault(one => TextsOf(one).Any(names.Contains));
        if (button == null)
            log.AppendLine($"!! no button {string.Join("/", names)} among {string.Join(", ", Labels(root))}");
        else
            button.onClick.Invoke();
        yield return new WaitForSecondsRealtime(.7f);
    }

    // The narrowest sea, because a factory only supplies shops within 8.
    static IEnumerator FallingUnderfoot()
    {
        GameHandler.Instance.AddGamePoints(10);
        var sea = AllSeas()[0];
        float length = World.Frame.Circumference, half = sea.Length / 2f;
        Put("Bridge", sea.Center);
        Building factory = Put("Factory", ArcRange.Wrap(sea.Center - half - .75f, length));
        Building shop = Put("Building_Normal_Store_Donut", ArcRange.Wrap(sea.Center + half + .7f, length));
        yield return Look(sea, .5f);
        log.AppendLine($"factory {ArcOf(factory):0.0}, shop {ArcOf(shop):0.0}, sea {sea.Center - half:0.0} to {sea.Center + half:0.0}");
        bool van = false;
        for (float end = Time.time + 20f; Time.time < end && !van;)
        {
            var truck = GameObject.Find("Delivery van");
            van = truck != null && truck.GetComponent<SpriteRenderer>().enabled && ArcRange.Distance(ArcOf(truck.transform), sea.Center, length) < .5f;
            yield return null;
        }
        yield return Shoot("van");
        log.AppendLine($"van in the middle of the bridge {van}");
        AddWalkwayTo(Over(sea));
        yield return new WaitForSeconds(12.5f);
        Citizens.CitizenBehaviour person = null;
        for (float end = Time.time + 20f; Time.time < end && person == null;)
        {
            person = Object.FindObjectsByType<Citizens.CitizenBehaviour>().FirstOrDefault(one => !one.inBuilding && one.GetType().Name == "Citizen_Civilian");
            yield return null;
        }
        if (person == null)
        {
            log.AppendLine("nobody outside");
            yield break;
        }
        Stand(person, ArcRange.Wrap(sea.Center - 1.5f, length));
        person.stats.MoneyAmount = 500f;
        person.CurrentAction = new Citizens.Actions.BuyFromStore(person, (Building_Normal_Service)shop);
        yield return new WaitForSeconds(1.5f);
        yield return Shoot("people");
        log.AppendLine($"on the bridge {sea.Contains(ArcOf(person))} at {ArcOf(person):0.0}");
        Over(sea).TakeDamage(1000f);
        yield return new WaitForSeconds(.3f);
        log.AppendLine($"after the fall at sea {sea.Contains(ArcOf(person))} at {ArcOf(person):0.0}, does {person.CurrentAction?.GetType().Name}, "
            + $"walk {Joined("Land", sea)}, drive {Joined("Roads", sea)}");
        yield return Shoot("falling");
        yield return new WaitForSeconds(12f);
        log.AppendLine($"later at sea {sea.Contains(ArcOf(person))} at {ArcOf(person):0.0}, does {person.CurrentAction?.GetType().Name}");
    }

    static Building Put(string name, float arc)
    {
        var prefab = Resources.LoadAll<GameObject>("Buildings").First(item => item.name == name);
        return Object.Instantiate(prefab, World.Frame.ToWorld(new PlanetCoord(arc, 0f)), Quaternion.identity).GetComponent<Building>();
    }

    static void Stand(Component person, float arc)
    {
        Vector3 spot = World.Frame.ToWorld(new PlanetCoord(arc, 0f));
        spot.z = person.transform.position.z;
        person.transform.position = spot;
    }

    static IEnumerator AddWalkway(ArcRange sea)
    {
        var bridge = Over(sea);
        log.AppendLine($"before: walk {Joined("Land", sea)}, drive {Joined("Roads", sea)}");
        log.AppendLine($"walkway started: {AddWalkwayTo(bridge)}");
        yield return new WaitForSeconds(5f);
        log.AppendLine($"during: walk {Joined("Land", sea)}, drive {Joined("Roads", sea)}");
        yield return Shoot("walkway-work");
        yield return new WaitForSeconds(9f);
        log.AppendLine($"after: walk {Joined("Land", sea)}, drive {Joined("Roads", sea)}");
        yield return Shoot("walkway");
    }

    static IEnumerator Collapse(ArcRange sea)
    {
        var people = Object.FindObjectsByType<Citizens.CitizenBehaviour>().Where(person => !person.inBuilding).Take(3).ToList();
        for (int i = 0; i < people.Count; i++)
        {
            Stand(people[i], sea.Center + i * .4f);
        }
        yield return new WaitForSeconds(.5f);
        yield return Shoot("people");
        log.AppendLine($"people on it: {people.Count(person => person != null && sea.Contains(ArcOf(person)))}");
        Over(sea).TakeDamage(60f);
        yield return new WaitForSeconds(.5f);
        yield return Shoot("damaged");
        Over(sea).TakeDamage(1000f);
        yield return new WaitForSeconds(.4f);
        yield return Shoot("falling");
        foreach (var person in people.Where(person => person != null))
            log.AppendLine($"{person.name} at sea {sea.Contains(ArcOf(person))}, does {person.CurrentAction?.GetType().Name}");
        log.AppendLine($"fallen: walk {Joined("Land", sea)}, drive {Joined("Roads", sea)}");
        yield return new WaitForSeconds(3f);
        yield return Shoot("fallen");
        log.AppendLine($"free again: {World.Placement.Check(PlanetFootprint.For(Resources.Load<GameObject>("Buildings/Landmarks/Bridge")), sea.Center).Reason}");
    }

    static IEnumerator DragCard(ArcRange sea)
    {
        var trigger = Object.FindObjectsByType<TriggerButtonSetup>().First(t => t.name == "BuildingMenu");
        if (!trigger.Panel.GetComponent<Animator>().GetBool("Trigger"))
            trigger.GetComponent<Button>().onClick.Invoke();
        yield return new WaitForSecondsRealtime(1f);
        GameObject.Find("Filters").transform.Find("Utilities").GetComponent<Button>().onClick.Invoke();
        yield return new WaitForSecondsRealtime(.5f);
        var card = Centre("Bridge Button");
        yield return Move(card, card, 30);
        yield return Shoot("card");
        Vector2 over = Screen(sea.Center + 1.5f, 1.2f), land = Screen(sea.Center + sea.Length / 2f + 1.2f, 1.2f);
        yield return Move(card, card + Vector2.up * 60f, 6);
        yield return Move(card + Vector2.up * 60f, land, 20);
        yield return Shoot("over-land");
        yield return Move(land, over, 20);
        yield return Shoot("over-sea");
        int points = GameHandler.Instance.gamePoints;
        yield return Move(over, over, 1, false);
        yield return new WaitForSecondsRealtime(.5f);
        log.AppendLine($"dropped: sites {Object.FindObjectsByType<Building_ConstructionSite>().Length}, points {points} -> {GameHandler.Instance.gamePoints}");
        Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude).First(b => b.name == "BuildingMenu").onClick.Invoke();
    }

    static List<ArcRange> AllSeas()
    {
        var near = GameCode.GetType("PocketPlanet.Planet.Seas") ?? typeof(IPlanet).Assembly.GetType("PocketPlanet.Planet.Seas");
        var seas = new List<ArcRange>();
        for (float arc = 0f; arc < World.Frame.Circumference; arc += .5f)
            if (near.GetMethod("Near", Any).Invoke(null, new object[] { World.Surface.Profile, arc }) is ArcRange sea
                && seas.All(known => Mathf.Abs(known.Center - sea.Center) > .5f))
                seas.Add(sea);
        return seas.OrderBy(sea => sea.Length).ToList();
    }

    static List<Building> Bridges() => Object.FindObjectsByType<Building>().Where(b => b.GetType().Name == "Bridge").ToList();
    static bool Ready(this Building bridge) => (bool)typeof(Building).GetProperty("Ready", Any).GetValue(bridge);
    static Building Over(ArcRange sea) => Bridges().First(bridge => sea.Contains(ArcOf(bridge)));
    static float ArcOf(Component thing) => World.Frame.ToCoord(thing.transform.position).Arc;

    static bool Joined(string map, ArcRange sea)
    {
        var lands = GameCode.GetType("Citizens.Reach").GetProperty(map, Any).GetValue(null);
        float length = World.Frame.Circumference, half = sea.Length / 2f + .5f;
        return (bool)Call(lands, "SameLand", ArcRange.Wrap(sea.Center - half, length), ArcRange.Wrap(sea.Center + half, length));
    }

    static object Call(object target, string method, params object[] values) =>
        target.GetType().GetMethods(Any).First(m => m.Name == method && m.GetParameters().Length == values.Length).Invoke(target, values);

    static IEnumerator Look(ArcRange sea, float zoom)
    {
        var camera = GameHandler.Instance.CameraController;
        Call(camera, "SetZoomLevel", zoom);
        camera.FocusOn((Vector2)World.Frame.ToWorld(new PlanetCoord(sea.Center, 0f)));
        yield return new WaitForSecondsRealtime(1.3f);
    }

    static Vector2 Screen(float arc, float height) =>
        Camera.main.WorldToScreenPoint(World.Frame.ToWorld(new PlanetCoord(ArcRange.Wrap(arc, World.Frame.Circumference), height)));

    static Vector2 Centre(string name)
    {
        var corners = new Vector3[4];
        ((RectTransform)GameObject.Find(name).transform).GetWorldCorners(corners);
        return (corners[0] + corners[2]) / 2f;
    }

    static IEnumerator Move(Vector2 from, Vector2 to, int frames, bool down = true)
    {
        for (int i = 1; i <= frames; i++)
        {
            Touch("BeginFingers");
            typeof(LeanTouch).GetMethod("AddFinger", Any).Invoke(touch, new object[] { -1, Vector2.Lerp(from, to, (float)i / frames), 1f, down });
            Touch("EndFingers");
            Touch("UpdateEvents");
            yield return null;
        }
        if (down)
            yield break;
        Touch("BeginFingers");
        Touch("EndFingers");
        Touch("UpdateEvents");
    }

    static void Touch(string method) => typeof(LeanTouch).GetMethod(method, Any).Invoke(touch, null);

    static IEnumerator Shoot(string name)
    {
        yield return null;
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/bridge-play-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
