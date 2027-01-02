using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Opens the move view of a power plant next to homes, and reports what each home loses to its neighbours. Pictures go to Temp/.
public static class NuisanceCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly Assembly Game = typeof(Building).Assembly;

    public static async Task<string> Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        var at = Game.GetType("Buildings.NeighbourNuisance").GetMethods(Any).First(method => method.Name == "At" && method.GetParameters().Length == 1);
        var homes = Object.FindObjectsByType<Building_Normal_Residence>();
        string report = string.Join(", ", homes.Select(home => $"{PlanetHost.Active.Planet.Frame.ToCoord(home.transform.position).Arc:0.0}: −{at.Invoke(null, new object[] { home })}"));
        var plant = Object.FindObjectsByType<UtilityPlant>().First(one => one.Service == UtilityKind.Power);
        GameHandler.Instance.CameraController.FocusOn(plant.transform);
        await Awaitable.WaitForSecondsAsync(2f);
        Game.GetType("MoveSpotPicker").GetMethod("Open", Any).Invoke(null, new object[] { plant });
        await Awaitable.WaitForSecondsAsync(1.5f);
        await Shoot("moving");
        Game.GetType("MoveSpotPicker").GetMethod("Close", Any).Invoke(null, null);
        await Awaitable.WaitForSecondsAsync(1.5f);
        Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(plant.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("selected");
        return report;
    }

    static async Task Shoot(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/nuisance-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
