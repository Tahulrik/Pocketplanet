using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

public static class SetAppIcon
{
    const string Folder = "Assets/Graphics/NonChangeable/";
    static readonly NamedBuildTarget Target = NamedBuildTarget.Android;

    public static string Run()
    {
        var background = Import("icon_01_background");
        var foreground = Import("icon_01_adaptive");
        Import("icon_01");
        int adaptiveSizes = SetSizes(AndroidPlatformIconKind.Adaptive, background, foreground);
        AssetDatabase.SaveAssets();
        return $"Updated the default icon and {adaptiveSizes} Android adaptive sizes";
    }

    static int SetSizes(PlatformIconKind kind, params Texture2D[] layers)
    {
        var icons = PlayerSettings.GetPlatformIcons(Target, kind);
        foreach (var icon in icons)
            icon.SetTextures(layers);
        PlayerSettings.SetPlatformIcons(Target, kind, icons);
        return icons.Length;
    }

    static Texture2D Import(string name)
    {
        string path = Folder + name + ".png";
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Default;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
