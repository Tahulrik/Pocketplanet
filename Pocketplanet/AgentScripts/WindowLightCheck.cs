using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Play Mode: builds a row of buildings and photographs its windows through a day, then without power.
// Pictures go to Temp/windows-*.png, the number of lit windows to Temp/windows.txt.
public static class WindowLightCheck
{
    const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly float[] Hours = { 0, 90, 100, 180, 265, 285, 310 };

    public static string Run()
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        _ = Guarded();
        return "Started";
    }

    static async Task Guarded()
    {
        try { System.IO.File.WriteAllText("Temp/windows.txt", await Play()); }
        catch (Exception problem) { System.IO.File.WriteAllText("Temp/windows.txt", "STOPPED " + problem); }
    }

    static async Task<string> Play()
    {
        foreach (var path in new[] { "SmallHouses/Building_Small_001", "Special/Special_Building_Politi", "Special/Building_Normal_Store_Hardware",
            "MediumHouses/Building_Medium", "Special/Building_Small_Bank", "LargeHouses/Building_Big_001", "Landmarks/Airport" })
        {
            var prefab = Resources.Load<GameObject>("Buildings/" + path);
            if (prefab != null)
                Object.Instantiate(prefab, Vector3.up * Planet.Radius, Quaternion.identity);
        }
        await Awaitable.WaitForSecondsAsync(1.5f);
        var sun = GameObject.Find("Sun").transform;
        string log = "";
        var airport = Object.FindAnyObjectByType<Airport>();
        foreach (float hour in Hours)
        {
            // The sky turns clockwise, so the sun is this far past the top.
            float turn = Vector2.SignedAngle(sun.position, Vector2.up) - hour;
            sun.parent.RotateAround(Vector3.zero, Vector3.forward, turn);
            await Awaitable.WaitForSecondsAsync(.4f);
            log += $"{hour}: {Count()}\n";
            Photograph($"Temp/windows-{hour:000}.png", Vector2.up);
            if (airport != null)
                Photograph($"Temp/windows-airport-{hour:000}.png", airport.transform.position.normalized);
        }
        sun.parent.RotateAround(Vector3.zero, Vector3.forward, Vector2.SignedAngle(sun.position, Vector2.up) - 180);
        foreach (var plant in Object.FindObjectsByType<UtilityPlant>())
            if (plant.Service == UtilityKind.Power)
                plant.Kill();
        await Awaitable.WaitForSecondsAsync(.4f);
        log += $"power cut at midnight: {Count()}\n";
        Photograph("Temp/windows-cut.png", Vector2.up);
        return log;
    }

    static string Count()
    {
        var type = typeof(Building).Assembly.GetType("Buildings.WindowLights");
        return string.Join(", ", Object.FindObjectsByType(type).Cast<Component>().Select(lights =>
        {
            var lit = (bool[])type.GetField("lit", Hidden).GetValue(lights);
            return $"{lights.name.Replace("(Clone)", "")} {lit.Count(on => on)}/{lit.Length}";
        }));
    }

    static void Photograph(string path, Vector2 up)
    {
        var camera = new GameObject("Close-up").AddComponent<Camera>();
        camera.CopyFrom(Camera.main);
        camera.transform.SetPositionAndRotation((Vector3)(up * (Planet.Radius + 1.1f)) + Vector3.back * 15, Quaternion.LookRotation(Vector3.forward, up));
        camera.orthographicSize = 1.9f;
        var picture = new RenderTexture(1400, 620, 24);
        camera.targetTexture = picture;
        camera.Render();
        RenderTexture.active = picture;
        var pixels = new Texture2D(1400, 620, TextureFormat.RGB24, false);
        pixels.ReadPixels(new Rect(0, 0, 1400, 620), 0, 0);
        RenderTexture.active = null;
        System.IO.File.WriteAllBytes(path, pixels.EncodeToPNG());
        Object.Destroy(camera.gameObject);
        Object.Destroy(picture);
        Object.Destroy(pixels);
    }
}
