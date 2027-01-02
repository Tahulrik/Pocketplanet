using System.Linq;
using Citizens;
using UnityEngine;

// Play Mode: follows citizens who go and look at something, and saves a clip and stills to Temp/strollfilm/<kind>.mp4.
public static class StrollFilm
{
    const int Width = 640, Height = 400;
    const int FramesPerSecond = 12;

    public static string Start(string kinds, float seconds)
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        System.IO.Directory.CreateDirectory("Temp/strollfilm");
        _ = FilmAll(kinds.Split(','), seconds);
        return "filming";
    }

    static async Awaitable FilmAll(string[] kinds, float seconds)
    {
        foreach (string kind in kinds)
        {
            Time.timeScale = 4;
            CitizenBehaviour star = null;
            for (float end = Time.time + 400; star == null && Time.time < end; await Awaitable.NextFrameAsync())
            {
                Object.FindAnyObjectByType<PocketPlanet.Planet.Wildlife>().Apply(1);
                star = WorldObjects.People.FirstOrDefault(one => one != null && Sight(one) == kind && !Looking(one) && one.CurrentSubState == SubState.Moving && Near(one));
            }
            Time.timeScale = 1;
            if (star != null)
                await Film(star, kind, seconds);
        }
        System.IO.File.WriteAllText("Temp/strollfilm/done.txt", "done");
    }

    static object Member(object target, string name) => target?.GetType().GetProperty(name, (System.Reflection.BindingFlags)52)?.GetValue(target);
    static string Sight(CitizenBehaviour one) => Member(Member(one.CurrentAction, "View"), "Sight")?.GetType().Name;
    static bool Near(CitizenBehaviour one)
    {
        var frame = PocketPlanet.Planet.PlanetHost.Active.Planet.Frame;
        float gap = PocketPlanet.Planet.ArcRange.Distance(frame.ToCoord(one.transform.position).Arc, (float)Member(Member(one.CurrentAction, "View"), "Arc"), frame.Circumference);
        return gap is > .7f and < 2.5f;
    }
    static bool Looking(CitizenBehaviour one) => Member(one.CurrentAction, "IsLooking") is true;

    static async Awaitable Film(CitizenBehaviour star, string kind, float seconds)
    {
        var camera = new GameObject("Film").AddComponent<Camera>();
        camera.CopyFrom(Camera.main);
        camera.orthographicSize = .6f;
        var picture = new RenderTexture(Width, Height, 24);
        var frame = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
        camera.targetTexture = picture;
        var format = new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(FramesPerSecond), width = Width, height = Height, includeAlpha = false, bitRateMode = UnityEditor.VideoBitrateMode.High };
        using var clip = new UnityEditor.Media.MediaEncoder($"Temp/strollfilm/{kind}.mp4", format);
        for (int i = 0; star != null && (i < seconds * FramesPerSecond || Looking(star)); i++)
        {
            var body = star.transform;
            camera.transform.SetPositionAndRotation(body.position + body.up * .35f + Vector3.back * 15f, body.rotation);
            camera.Render();
            RenderTexture.active = picture;
            frame.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            RenderTexture.active = null;
            clip.AddFrame(frame);
            if (i % (FramesPerSecond * 2) == 0)
                System.IO.File.WriteAllBytes($"Temp/strollfilm/{kind}-{i:000}.png", frame.EncodeToPNG());
            await Awaitable.WaitForSecondsAsync(1f / FramesPerSecond);
        }
        Object.Destroy(camera.gameObject);
        Object.Destroy(picture);
        Object.Destroy(frame);
    }
}
