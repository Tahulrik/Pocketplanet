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

// Goes through the Build drawer with one finger in Play Mode: filter, tooltip, drag out, refusal and drop.
// Pictures land in Temp/build-menu-*.png.
public static class BuildMenuCheck
{
    const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly StringBuilder log = new StringBuilder();
    static LeanTouch touch;
    static bool done;
    static string prefix = "";

    public static async Task<string> Run()
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        log.Clear();
        done = false;
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
        GameHandler.Instance.StartCoroutine(Steps());
        for (int i = 0; i < 250 && !done; i++)
            await Task.Delay(100);
        LeanTouch.Instances.Remove(touch);
        touch.enabled = true;
        return log.Append(done ? "done" : "TIMED OUT").ToString();
    }

    public static async Task<string> RunLandscape()
    {
        UnityEditor.PlayModeWindow.GetRenderingResolution(out uint width, out uint height);
        UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1600, 900, "Landscape check");
        prefix = "wide-";
        await Task.Delay(500);
        try
        {
            return await Run();
        }
        finally
        {
            prefix = "";
            UnityEditor.PlayModeWindow.SetCustomRenderingResolution(width, height, "Portrait");
        }
    }

    static IEnumerator Steps()
    {
        typeof(CameraController).GetMethod("SetCameraHeight", Hidden).Invoke(Object.FindAnyObjectByType<CameraController>(), new object[] { 0f });
        var trigger = Object.FindObjectsByType<TriggerButtonSetup>().First(t => t.name == "BuildingMenu");
        if (trigger.Panel.GetComponent<Animator>().GetBool("Trigger"))
            trigger.GetComponent<Button>().onClick.Invoke();
        yield return new WaitForSecondsRealtime(1f);
        yield return Shoot("closed");
        Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude).First(b => b.name == "BuildingMenu").onClick.Invoke();
        yield return new WaitForSecondsRealtime(1f);
        yield return Shoot("all");
        Press("Homes");
        yield return Shoot("homes");
        Press("Shops");
        yield return Shoot("shops");
        Vector2 card = Centre("Building_Normal_Store_Barber Button");
        yield return Move(card, card, 30);
        yield return Shoot("tooltip");
        yield return Move(card, card, 1, false);

        var camera = Object.FindAnyObjectByType<CameraController>();
        typeof(CameraController).GetMethod("SetZoomLevel", Hidden).Invoke(camera, new object[] { .75f });
        yield return new WaitForSecondsRealtime(1f);
        var ground = PlanetHost.Active.Planet;
        camera.FocusOn((Vector2)ground.Frame.ToWorld(new PlanetCoord(ArcRange.Wrap(Arc(ground, PlacementReason.None), ground.Frame.Circumference), 0f)));
        yield return new WaitForSecondsRealtime(1.2f);
        var sites = Count();
        int points = GameHandler.Instance.gamePoints;
        var planet = PlanetHost.Active.Planet;
        float free = Arc(planet, PlacementReason.None), taken = Arc(planet, PlacementReason.Occupied), sea = Arc(planet, PlacementReason.Water);
        log.AppendLine($"arcs free={free:0.0} taken={taken:0.0} sea={sea:0.0} points={points}");
        yield return Move(card, card + Vector2.up * 60f, 6);
        yield return Move(card + Vector2.up * 60f, Over(planet, free, 1.6f), 20);
        yield return Shoot("free");
        yield return Move(Over(planet, free, 1.6f), Over(planet, taken, 1.6f), 20);
        yield return Shoot("taken");
        yield return Move(Over(planet, taken, 1.6f), Over(planet, sea, 1.6f), 20);
        yield return Shoot("sea");
        yield return Move(Over(planet, sea, 1.6f), Over(planet, free, 1.6f), 20);
        yield return Move(Over(planet, free, 1.6f), Over(planet, free, 1.6f), 1, false);
        yield return Shoot("dropped");
        log.AppendLine($"sites {sites} -> {Count()}, points {points} -> {GameHandler.Instance.gamePoints}, held {Object.FindAnyObjectByType<ObjectSpawner>() != null}");

        yield return Move(card, card - Vector2.right * 200f, 10);
        log.AppendLine($"sideways drag holds a card: {Object.FindAnyObjectByType<ObjectSpawner>() != null}");
        yield return Move(card, card, 1, false);
        Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude).First(b => b.name == "EventMenu").onClick.Invoke();
        yield return new WaitForSecondsRealtime(1f);
        card = Centre("Meteor Button");
        yield return Move(card, card, 30);
        yield return Shoot("event");
        yield return Move(card, card, 1, false);
        Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude).First(b => b.name == "BuildingMenu").onClick.Invoke();
        for (int i = 0; i < 60; i++)
        {
            typeof(CameraController).GetMethod("SetCameraHeight", Hidden).Invoke(camera, new object[] { -.6f });
            yield return null;
        }
        yield return Shoot("underground");
        card = Centre("Bunker Button");
        Vector2 below = Over(planet, sea, -.57f);
        yield return Move(card, card + Vector2.up * 60f, 6);
        yield return Move(card + Vector2.up * 60f, below, 20);
        yield return Shoot("bunker-refused");
        yield return Move(below, below, 1, false);
        done = true;
    }

    static int Count() => Object.FindObjectsByType<Buildings.Building_ConstructionSite>().Length;

    static float Arc(IPlanet planet, PlacementReason reason)
    {
        var footprint = PlanetFootprint.For(Resources.Load<GameObject>("Buildings/Special/Building_Normal_Store_Barber"));
        var row = BuildRowSelection.ActiveRow ?? SurfaceRow.Front;
        float top = planet.Frame.ToCoord(Vector2.up * planet.Frame.Radius).Arc;
        for (float step = 0f; step < planet.Frame.Circumference / 2f; step += .2f)
            foreach (float arc in new[] { top + step, top - step })
                if (planet.Placement.Check(footprint, ArcRange.Wrap(arc, planet.Frame.Circumference), row).Reason == reason)
                    return arc;
        return top;
    }

    static Vector2 Over(IPlanet planet, float arc, float height) =>
        Camera.main.WorldToScreenPoint(planet.Frame.ToWorld(new PlanetCoord(ArcRange.Wrap(arc, planet.Frame.Circumference), height)));

    static void Press(string filter) => GameObject.Find("Filters").transform.Find(filter).GetComponent<Button>().onClick.Invoke();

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
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/build-menu-{prefix}{name}.png", picture.EncodeToPNG());
        log.AppendLine($"{name}: {picture.width}x{picture.height}");
        Object.Destroy(picture);
    }
}
