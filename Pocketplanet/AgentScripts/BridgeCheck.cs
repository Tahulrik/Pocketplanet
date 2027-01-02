using System.IO;
using System.Reflection;
using UnityEngine;

/// <summary>Looks at the bridges.</summary>
public static class BridgeCheck
{
    const BindingFlags Any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    /// <summary>Paints one bridge to Temp, on a sea blue background.</summary>
    public static string Paint(float span, int kind, bool walkway, int damage)
    {
        var game = Assembly.Load("Assembly-CSharp");
        var curve = System.Activator.CreateInstance(game.GetType("Buildings.BridgeCurve"), span, 7.639437f);
        var stage = System.Enum.ToObject(game.GetType("Buildings.DamageStage"), damage);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var sprite = (Sprite)game.GetType("Buildings.BridgeArt").GetMethod("Of", Any).Invoke(null, new[] { curve, System.Enum.ToObject(game.GetType("Buildings.BridgeKind"), kind), walkway, stage });
        long took = clock.ElapsedMilliseconds;
        var texture = sprite.texture;
        var target = new RenderTexture(texture.width * 2, texture.height * 2, 0);
        Graphics.Blit(texture, target);
        var copy = new Texture2D(target.width, target.height, TextureFormat.RGBA32, false);
        RenderTexture.active = target;
        copy.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        RenderTexture.active = null;
        var pixels = copy.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.Lerp(new Color(.36f, .6f, .9f), pixels[i], pixels[i].a);
        copy.SetPixels(pixels);
        string path = $"Temp/bridge-{span:0.0}-{kind}-{(walkway ? "walk" : "road")}-{damage}.png".Replace(',', '.');
        File.WriteAllBytes(path, copy.EncodeToPNG());
        Object.DestroyImmediate(copy);
        Object.DestroyImmediate(target);
        return $"{path} {texture.width}x{texture.height} in {took} ms";
    }

    /// <summary>Every look on the narrowest and the widest sea.</summary>
    public static string PaintAll()
    {
        var report = "";
        foreach (float span in new[] { 1.2f, 4.35f, 8.55f })
            for (int kind = 0; kind < 3; kind++)
                report += Paint(span, kind, kind == 1, 0) + "\n";
        return report;
    }
}
