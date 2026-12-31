using System.IO;
using System.Reflection;
using UnityEngine;

/// <summary>Looks at the bridges.</summary>
public static class BridgeCheck
{
    const BindingFlags Any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    /// <summary>Paints one bridge to Temp, on a sea blue background.</summary>
    public static string Paint(float span, bool walkway, int damage)
    {
        var game = Assembly.Load("Assembly-CSharp");
        var curve = System.Activator.CreateInstance(game.GetType("Buildings.BridgeCurve"), span, 7.639437f);
        var stage = System.Enum.ToObject(game.GetType("Buildings.DamageStage"), damage);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var sprite = (Sprite)game.GetType("Buildings.BridgeArt").GetMethod("Of", Any).Invoke(null, new[] { curve, walkway, stage });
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
        string path = $"Temp/bridge-{span:0.0}-{(walkway ? "walk" : "road")}-{damage}.png".Replace(',', '.');
        File.WriteAllBytes(path, copy.EncodeToPNG());
        Object.DestroyImmediate(copy);
        Object.DestroyImmediate(target);
        return $"{path} {texture.width}x{texture.height} in {took} ms";
    }

    public static string PaintAll() => string.Join("\n", Paint(6.15f, false, 0), Paint(6.15f, true, 0), Paint(6.75f, false, 0),
        Paint(6.75f, true, 1), Paint(7.05f, true, 0), Paint(7.05f, false, 2));
}
