using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

// Gives the Android app its adaptive icon. The picture has the logo in the part that launchers show and mirrors it outwards.
public static class SetAppIcon
{
	const string Picture = "Assets/Graphics/NonChangeable/icon_01_adaptive.png";

	public static string Run()
	{
		var picture = Import();
		var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
		foreach (var icon in icons)
			icon.SetTextures(picture, picture);
		PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, icons);
		AssetDatabase.SaveAssets();
		return $"{icons.Length} sizes, {picture.width}x{picture.height}";
	}

	static Texture2D Import()
	{
		AssetDatabase.ImportAsset(Picture);
		var importer = (TextureImporter)AssetImporter.GetAtPath(Picture);
		importer.textureType = TextureImporterType.Default;
		importer.npotScale = TextureImporterNPOTScale.None;
		importer.mipmapEnabled = false;
		importer.textureCompression = TextureImporterCompression.Uncompressed;
		importer.SaveAndReimport();
		return AssetDatabase.LoadAssetAtPath<Texture2D>(Picture);
	}
}
