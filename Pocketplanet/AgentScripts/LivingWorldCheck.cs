using System.Linq;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

// Play Mode: reports the ambient motion of the running city, and frames one building or citizen for a screenshot.
public static class LivingWorldCheck
{
    public static string Report()
    {
        var trees = Object.FindAnyObjectByType<TreeGrove>();
        var people = Object.FindObjectsByType<CitizenLife>();
        var leaning = trees == null ? 0 : trees.GetComponentsInChildren<Transform>().Count(t => t.name == TreeFactory.GrowPivotName && t.localRotation != Quaternion.identity);
        return $"trees {trees?.Count}, leaning {leaning}; buildings {Object.FindObjectsByType<BuildingLife>().Length} alive of {Object.FindObjectsByType<Building>().Length}; "
            + $"people {people.Length}, eyes {people.Count(p => p.enabled)}; "
            + $"smoking {Object.FindObjectsByType<ParticleSystem>().Count(p => p.name == "Smoke" && p.emission.enabled)}; "
            + $"camera {Camera.main.transform.position} size {Camera.main.orthographicSize}";
    }

    public static string BuildRow()
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        foreach (var path in new[] { "SmallHouses/Building_Small_001", "Special/Special_Building_Politi", "Special/Special_Building_Hospital_White",
            "MediumHouses/Building_Medium", "Special/Special_Building_BrandStation", "Special/Building_Small_Bank", "LargeHouses/Building_Big_001" })
            Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path), Vector3.up * Planet.Radius, Quaternion.identity);
        return "built";
    }

    public static string Focus(string name)
    {
        var target = Object.FindObjectsByType<BuildingLife>().First(b => b.name.StartsWith(name)).gameObject;
        BuildRowSelection.Active.Select(target.GetComponent<RowDepthStyle>().Row);
        GameHandler.Instance.CameraController.FocusOn(target.transform);
        return target.name + " " + string.Join(", ", target.transform.Find("Graphics").Cast<Transform>().Select(t => t.name));
    }

    // Renders a square close-up of a tree, person or building with a throwaway camera, one frame every 0.1 seconds.
    public static async Task<string> Film(string subject, float size, int frames)
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        var target = Subject(subject);
        if (target.TryGetComponent<RowDepthStyle>(out var style))
            BuildRowSelection.Active.Select(style.Row);
        var camera = new GameObject("Close-up").AddComponent<Camera>();
        camera.CopyFrom(Camera.main);
        camera.orthographicSize = size;
        var picture = new RenderTexture(480, 480, 24);
        var pixels = new Texture2D(480, 480, TextureFormat.RGB24, false);
        camera.targetTexture = picture;
        for (int i = 0; i < frames && target != null; i++)
        {
            camera.transform.SetPositionAndRotation(target.position + target.up * (size * .7f) + Vector3.back * 15f, target.rotation);
            camera.Render();
            RenderTexture.active = picture;
            pixels.ReadPixels(new Rect(0, 0, 480, 480), 0, 0);
            RenderTexture.active = null;
            System.IO.File.WriteAllBytes($"Temp/film_{subject}_{i:00}.png", pixels.EncodeToPNG());
            await Awaitable.WaitForSecondsAsync(.1f);
        }
        Object.Destroy(camera.gameObject);
        Object.Destroy(picture);
        Object.Destroy(pixels);
        return target == null ? "lost" : target.name;
    }

    static Transform Subject(string name)
    {
        if (name == "Tree")
            return Object.FindAnyObjectByType<TreeGrove>().transform.GetChild(0);
        if (name == "Person")
            return Object.FindObjectsByType<CitizenLife>().First(p => p.enabled && p.GetComponent<CitizenBehaviour>().inBuilding == false).transform;
        return Object.FindObjectsByType<BuildingLife>().First(b => b.name.StartsWith(name)).transform;
    }
}
