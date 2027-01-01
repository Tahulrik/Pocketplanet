using System.Linq;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

// Play Mode: reports how far apart talking citizens stand and which way they face.
public static class TalkCheck
{
    public static string Report()
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        var frame = PlanetHost.Active.Planet.Frame;
        var talks = WorldObjects.People.Where(one => one != null && one.CurrentAction is TalkAction && one.CurrentState == ActionState.Talking).ToArray();
        return $"radius {frame.Radius}, scale {Time.timeScale}, people {WorldObjects.People.Count}\n" + string.Join("\n", talks.Select(speaker =>
        {
            var listener = speaker.CurrentAction.CurrentActionTarget.transform;
            float gap = Vector2.Distance(speaker.transform.position, listener.position);
            float side = Vector2.Dot(listener.position - speaker.transform.position, speaker.transform.right);
            return $"gap {gap:0.000}, listener is to the {(side > 0 ? "right" : "left")}, speaker turned {Yaw(speaker.transform)}, listener turned {Yaw(listener)}";
        }));
    }

    public static string Size()
    {
        var person = WorldObjects.People.First(one => one is Citizen_Civilian);
        var layers = person.GetComponentsInChildren<SpriteRenderer>(true).Where(l => l.enabled && l.sprite != null);
        return $"scale {person.transform.lossyScale}, walk {person.WalkingSpeed}\n" + string.Join("\n", layers.Select(l =>
            $"{l.name} {l.sprite.bounds.size.x * l.transform.lossyScale.x:0.000}x{l.sprite.bounds.size.y * l.transform.lossyScale.y:0.000} up {person.transform.InverseTransformPoint(l.bounds.center).y:0.000} order {l.sortingLayerName}/{l.sortingOrder} layer {l.gameObject.layer} mat {l.sharedMaterial.name}"));
    }

    // Builds two homes next to each other and speeds up time, so people come outside.
    public static string Town()
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        var home = Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001");
        for (int i = 0; i < 4; i++)
            Object.Instantiate(home, Vector3.up * Planet.Radius, Quaternion.identity);
        Time.timeScale = 6;
        return "built";
    }

    // Lets the first two people outside talk, starting this far apart along the rim.
    public static string Meet(float gap)
    {
        var pair = WorldObjects.People.Where(one => one is Citizen_Civilian && !one.inBuilding).Take(2).ToArray();
        if (pair.Length < 2)
            return "Fewer than two people outside";
        Time.timeScale = 1;
        var frame = PlanetHost.Active.Planet.Frame;
        float arc = new LandMap(PlanetHost.Active.Planet.Surface.Profile).Within(frame.ToCoord(pair[1].transform.position).Arc, 3f).Center;
        pair[1].transform.position = frame.ToWorld(new PlanetCoord(arc, 0));
        pair[0].transform.position = frame.ToWorld(new PlanetCoord(arc + gap, 0));
        pair[0].CurrentAction = new TalkAction(pair[0], pair[1], 20f);
        return pair[0].name + " talks to " + pair[1].name;
    }

    // Brings the first people out of their homes and lets them talk from one shared spot: 0 talks to 1, and 2 joins in.
    public static string Crowd()
    {
        var people = Outsiders();
        if (people.Length < 3)
            return "Fewer than three people";
        foreach (var one in people)
            one.transform.position = people[0].transform.position;
        people[0].CurrentAction = new TalkAction(people[0], people[1], 20f);
        people[2].CurrentAction = new TalkAction(people[2], people[1], 20f);
        return "started";
    }

    // The whole check in one go.
    public static async Task<string> All()
    {
        string town = Town();
        if (town != "built")
            return town;
        await Awaitable.WaitForSecondsAsync(6);
        Time.timeScale = 1;
        string crowd = Crowd();
        await Awaitable.WaitForSecondsAsync(1.5f);
        return $"{crowd}\n{await FilmTalk()}\n{await Symbols()}";
    }

    // Sends a hungry person to a food shop and reports their happiness and the symbols shown when they come out.
    public static async Task<string> Meal()
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        const System.Reflection.BindingFlags any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
        Town();
        var shop = Object.Instantiate(Resources.LoadAll<GameObject>("Buildings").First(b => b.name == "Building_Normal_Store_Donut"),
            Vector3.up * Planet.Radius, Quaternion.identity).GetComponent<Building_Normal_Service>();
        await Awaitable.WaitForSecondsAsync(6);
        var eater = (Citizen_Civilian)Outsiders()[0];
        eater.transform.position = shop.transform.position;
        eater.stats.MoneyAmount = 1000;
        typeof(ShoppingNeeds).GetField("nextMeal", any).SetValue(eater.Needs, 0f);
        int before = eater.mood.Happiness;
        var goods = System.Enum.Parse(typeof(CitizenBehaviour).Assembly.GetType("Buildings.Goods") ?? typeof(CitizenBehaviour).Assembly.GetType("Goods"), "Food");
        var visit = (CitizenAction)System.Activator.CreateInstance(typeof(BuyFromStore), any, null, new object[] { eater, shop, goods }, null);
        eater.CurrentAction = visit;
        var symbol = typeof(CitizenBehaviour).Assembly.GetType("Citizens.HappinessSymbol");
        for (float end = Time.time + 25; Time.time < end && !visit.ActionCompleted;)
            await Awaitable.NextFrameAsync();
        var shown = Object.FindObjectsByType(symbol).Select(one => one.name);
        return $"finished {visit.ActionCompleted}, happiness {before} to {eater.mood.Happiness}, shown: {string.Join(", ", shown)}";
    }

    // A short chat, then a robbery, with the happiness and symbols after each.
    public static async Task<string> Feelings()
    {
        Town();
        await Awaitable.WaitForSecondsAsync(6);
        Time.timeScale = 1;
        var people = Outsiders();
        foreach (var one in people)
            one.transform.position = people[0].transform.position;
        people[2].CurrentAction = new WaitAction(people[2], people[2].gameObject, 99);
        string log = "start " + Moods(people);
        var chat = new TalkAction(people[0], people[1], .5f);
        people[0].CurrentAction = chat;
        for (float end = Time.time + 5; Time.time < end && !chat.ActionCompleted;)
            await Awaitable.NextFrameAsync();
        log += "\nchat " + Moods(people);
        await Awaitable.WaitForSecondsAsync(2);
        var robber = Object.Instantiate(people[0].gameObject, people[2].transform.position, Quaternion.identity);
        Object.DestroyImmediate(robber.GetComponent<Citizen_Civilian>());
        var thief = robber.AddComponent<Citizen_Criminal_Robber>();
        thief.HomeBuilding = people[0].HomeBuilding;
        people[2].stats.MoneyAmount = 100;
        thief.CurrentAction = new RobPersonAction(thief, people[2]);
        await Awaitable.WaitForSecondsAsync(.5f);
        return log + "\nrobbery " + Moods(people);
    }

    static string Moods(CitizenBehaviour[] people)
    {
        var symbol = typeof(CitizenBehaviour).Assembly.GetType("Citizens.HappinessSymbol");
        return string.Join(", ", people.Select(one => one.mood.Happiness)) + " shown: " + string.Join(", ", Object.FindObjectsByType(symbol).Select(one => one.name));
    }

    static CitizenBehaviour[] Outsiders()
    {
        var people = WorldObjects.People.Where(one => one is Citizen_Civilian).Take(3).ToArray();
        foreach (var one in people)
        {
            one.CurrentAction?.StopAction();
            one.CurrentAction = null;
            one.CurrentState = ActionState.Idle;
        }
        return people;
    }

    // Ends a hungry person's meal, then shows a loss, with a picture every 0.4 seconds.
    public static async Task<string> Symbols()
    {
        var people = Outsiders();
        var symbol = typeof(CitizenBehaviour).Assembly.GetType("Citizens.HappinessSymbol");
        var show = symbol.GetMethod("Show", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        show.Invoke(null, new object[] { people[0], 15 });
        show.Invoke(null, new object[] { people[1], -5 });
        await Film(people[0].transform, "symbol", 5, .4f);
        return $"left {Object.FindObjectsByType(symbol).Length}";
    }

    public static async Task<string> FilmTalk()
    {
        await Film(WorldObjects.People.First(one => one.CurrentState == ActionState.Talking && one.CurrentAction == null).transform, "talk", 2, .5f);
        return Report();
    }

    // Waits for a citizen to walk up to someone on their own, and pictures the walk, the chat and the symbols.
    public static string Natural()
    {
        string town = Town();
        if (town == "built")
            _ = FilmNatural();
        return town;
    }

    static async Task FilmNatural()
    {
        TalkAction chat = null;
        while (chat == null)
        {
            await Awaitable.NextFrameAsync();
            chat = WorldObjects.People.Select(one => one.CurrentAction as TalkAction).FirstOrDefault(talk => talk?.CurrentActionTarget != null &&
                Vector2.Distance(talk.Self.transform.position, talk.CurrentActionTarget.transform.position) is > .5f and < 2f);
        }
        Time.timeScale = 1;
        var listener = chat.CurrentActionTarget.transform;
        await Film(listener, "walk", 2, .6f);
        while (chat.Self.CurrentState != ActionState.Talking && !chat.ActionCompleted)
            await Awaitable.NextFrameAsync();
        await Film(listener, "chat", 1, .1f);
        while (!chat.ActionCompleted)
            await Awaitable.NextFrameAsync();
        await Film(listener, "plus", 3, .5f);
    }

    static async Task Film(Transform subject, string name, int frames, float interval)
    {
        const int size = 400;
        var camera = new GameObject("Close-up").AddComponent<Camera>();
        camera.CopyFrom(Camera.main);
        camera.orthographicSize = .45f;
        var picture = new RenderTexture(size, size, 24);
        var strip = new Texture2D(size * frames, size, TextureFormat.RGB24, false);
        camera.targetTexture = picture;
        for (int i = 0; i < frames; i++)
        {
            camera.transform.SetPositionAndRotation(subject.position + subject.up * .15f + Vector3.back * 15f, subject.rotation);
            camera.Render();
            RenderTexture.active = picture;
            strip.ReadPixels(new Rect(0, 0, size, size), i * size, 0);
            RenderTexture.active = null;
            await Awaitable.WaitForSecondsAsync(interval);
        }
        System.IO.File.WriteAllBytes($"Temp/talkcheck-{name}.png", strip.EncodeToPNG());
        Object.Destroy(camera.gameObject);
        Object.Destroy(picture);
        Object.Destroy(strip);
    }

    static float Yaw(Transform person) => Mathf.Round(person.GetChild(0).localEulerAngles.y);
}
