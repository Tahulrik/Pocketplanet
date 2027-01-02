using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

// Play Mode: drags the Resort card onto every mountain and onto plain snow, once with each layer in front.
// Drop then lets go over each mountain. Pictures land in Temp/resort-drag-*.png.
public static class ResortDragCheck
{
    const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly StringBuilder log = new StringBuilder();
    static LeanTouch touch;
    static bool done;

    public static Task<string> Run() => Play(Hover());

    public static Task<string> Drop() => Play(Release());

    static async Task<string> Play(IEnumerator steps)
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        // These resorts must not end up in the player's saved city.
        System.Type.GetType("Saving.CitySaver, Assembly-CSharp", true).GetMethod("Stop").Invoke(null, new object[] { "resort drag check" });
        log.Clear();
        done = false;
        GameHandler.Instance.gamePoints = 100000;
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
        GameHandler.Instance.StartCoroutine(steps);
        for (int i = 0; i < 500 && !done; i++)
            await Task.Delay(100);
        LeanTouch.Instances.Remove(touch);
        touch.enabled = true;
        return log.Append(done ? "done" : "TIMED OUT").ToString();
    }

    static IEnumerator Hover()
    {
        yield return OpenMenu();
        var planet = PlanetHost.Active.Planet;
        foreach (var mountain in planet.Surface.Mountains)
            log.AppendLine($"{mountain.Id} {mountain.Row} snowy {mountain.IsSnowy} centre {mountain.Range.Center:0.0} length {mountain.Range.Length:0.0} free {planet.Surface.Slopes(mountain.Row).IsFree(mountain.Range)}");
        foreach (var row in SurfaceRows.FrontToBack)
        {
            BuildRowSelection.Active.Select(row);
            foreach (var mountain in planet.Surface.Mountains)
                yield return HoverOver(planet, mountain.Range.Center, $"{row}-on-{(mountain.IsSnowy ? "snowy" : "green")}-{mountain.Row}");
            yield return HoverOver(planet, PlainSnow(planet), $"{row}-on-plain-snow");
        }
        done = true;
    }

    static IEnumerator HoverOver(IPlanet planet, float arc, string name)
    {
        yield return Look(planet, arc);
        Vector2 card = Centre("Resort Button");
        yield return Move(card, card + Vector2.up * 60f, 6);
        yield return Move(card + Vector2.up * 60f, Over(planet, arc, 1f), 15);
        var held = ObjectSpawner.Active;
        log.AppendLine(held == null ? $"{name}: no card held" : $"{name}: {held.Spot.Reason} in {held.Spot.Row} (own layer only: {planet.Placement.Check(PlanetFootprint.For(held.prefab), arc, BuildRowSelection.ActiveRow.Value).Reason}), picture {(held.Spot.Picture != null ? held.Spot.Picture.name : "-")}, over gui {!held.OverWorld}");
        yield return Shoot(name);
        yield return Move(card, card, 1);
        yield return Move(card, card, 1, false);
    }

    static IEnumerator Release()
    {
        yield return OpenMenu();
        var planet = PlanetHost.Active.Planet;
        var rows = SurfaceRows.FrontToBack;
        foreach (var mountain in planet.Surface.Mountains)
        {
            BuildRowSelection.Active.Select(rows.First(row => row != mountain.Row));
            yield return Look(planet, mountain.Range.Center);
            int before = Sites();
            Vector2 card = Centre("Resort Button"), target = Over(planet, mountain.Range.Center, 1f);
            yield return Move(card, card + Vector2.up * 60f, 6);
            yield return Move(card + Vector2.up * 60f, target, 15);
            yield return Move(target, target, 1, false);
            yield return new WaitForSecondsRealtime(.5f);
            log.AppendLine($"{mountain.Id} in {mountain.Row}, active {BuildRowSelection.ActiveRow}: sites {before} -> {Sites()}, slope free {planet.Surface.Slopes(mountain.Row).IsFree(mountain.Range)}");
            yield return Shoot($"dropped-{(mountain.IsSnowy ? "snowy" : "green")}");
        }
        done = true;
    }

    static IEnumerator OpenMenu()
    {
        var camera = Object.FindAnyObjectByType<CameraController>();
        typeof(CameraController).GetMethod("SetCameraHeight", Hidden).Invoke(camera, new object[] { 0f });
        var trigger = Object.FindObjectsByType<TriggerButtonSetup>().First(t => t.name == "BuildingMenu");
        if (!trigger.Panel.GetComponent<Animator>().GetBool("Trigger"))
            trigger.GetComponent<Button>().onClick.Invoke();
        yield return new WaitForSecondsRealtime(1f);
        foreach (var filter in GameObject.Find("Filters").GetComponentsInChildren<Button>())
        {
            filter.onClick.Invoke();
            yield return null;
            if (GameObject.Find("Resort Button") != null)
                break;
        }
        var scroll = GameObject.Find("Resort Button").GetComponentInParent<ScrollRect>();
        if (scroll != null)
            for (float at = 0f; at <= 1f; at += .05f)
            {
                scroll.horizontalNormalizedPosition = at;
                yield return null;
                float x = Centre("Resort Button").x;
                if (x > Screen.width * .2f && x < Screen.width * .8f)
                    break;
            }
        scroll?.StopMovement();
    }

    static IEnumerator Look(IPlanet planet, float arc)
    {
        var camera = Object.FindAnyObjectByType<CameraController>();
        typeof(CameraController).GetMethod("SetZoomLevel", Hidden).Invoke(camera, new object[] { .75f });
        camera.FocusOn((Vector2)planet.Frame.ToWorld(new PlanetCoord(arc, 0f)));
        yield return new WaitForSecondsRealtime(1.3f);
    }

    static float PlainSnow(IPlanet planet)
    {
        for (float arc = 0f; arc < planet.Frame.Circumference; arc += .1f)
            if (planet.Surface.Profile.IsAll(ArcRange.Centered(arc, 2.4f, planet.Frame.Circumference), s => planet.Biomes[s.Biome].HasTag("Cold"))
                && SurfaceRows.FrontToBack.All(row => planet.Surface.MountainAt(row, arc) == null))
                return arc;
        log.AppendLine("no plain snow");
        return 0f;
    }

    static int Sites() => Object.FindObjectsByType<Buildings.Building_ConstructionSite>().Length;

    static Vector2 Over(IPlanet planet, float arc, float height) =>
        Camera.main.WorldToScreenPoint(planet.Frame.ToWorld(new PlanetCoord(ArcRange.Wrap(arc, planet.Frame.Circumference), height)));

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
            Call("BeginFingers");
            typeof(LeanTouch).GetMethod("AddFinger", Hidden).Invoke(touch, new object[] { -1, Vector2.Lerp(from, to, (float)i / frames), 1f, down });
            Call("EndFingers");
            Call("UpdateEvents");
            yield return null;
        }
        if (down)
            yield break;
        Call("BeginFingers");
        Call("EndFingers");
        Call("UpdateEvents");
    }

    static void Call(string method) => typeof(LeanTouch).GetMethod(method, Hidden).Invoke(touch, null);

    static IEnumerator Shoot(string name)
    {
        yield return null;
        var camera = Camera.main;
        var target = new RenderTexture(900, 900 * Screen.height / Screen.width, 24);
        camera.targetTexture = target;
        camera.Render();
        camera.targetTexture = null;
        RenderTexture.active = target;
        var picture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        picture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        RenderTexture.active = null;
        File.WriteAllBytes($"Temp/resort-drag-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
