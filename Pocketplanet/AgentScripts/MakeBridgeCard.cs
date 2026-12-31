using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Builds the bridge prefab and its picture for the Build menu. Only needs to run again if the card changes.
public static class MakeBridgeCard
{
    const string Source = "Assets/Resources/Buildings/Landmarks/Harbor.prefab";
    const string Target = "Assets/Resources/Buildings/Landmarks/Bridge.prefab";
    const string Picture = "Assets/Graphics/Blockwork/Bridge.png";
    const float LongestSea = 7.05f;
    const float PlanetRadius = 7.639437f;
    const int Cost = 3;

    static System.Type Game(string name) => Assembly.Load("Assembly-CSharp").GetType(name, true);

    static void PaintPicture()
    {
        var curve = System.Activator.CreateInstance(Game("Buildings.BridgeCurve"), LongestSea, PlanetRadius);
        var stage = System.Enum.ToObject(Game("Buildings.DamageStage"), 0);
        var of = Game("Buildings.BridgeArt").GetMethod("Of", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        var painted = ((Sprite)of.Invoke(null, new[] { curve, System.Enum.ToObject(Game("Buildings.BridgeKind"), 2), false, stage })).texture;
        var target = RenderTexture.GetTemporary(painted.width, painted.height, 0);
        Graphics.Blit(painted, target);
        var copy = new Texture2D(painted.width, painted.height, TextureFormat.RGBA32, false);
        RenderTexture.active = target;
        copy.ReadPixels(new Rect(0, 0, painted.width, painted.height), 0, 0);
        RenderTexture.active = null;
        RenderTexture.ReleaseTemporary(target);
        File.WriteAllBytes(Picture, copy.EncodeToPNG());
        Object.DestroyImmediate(copy);
        AssetDatabase.ImportAsset(Picture);
        var importer = (TextureImporter)AssetImporter.GetAtPath(Picture);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
    }

    public static string Run()
    {
        PaintPicture();
        var root = PrefabUtility.LoadPrefabContents(Source);
        try
        {
            root.name = "Bridge";
            var sounds = new SerializedObject(root.GetComponent(Game("Buildings.Harbor"))).FindProperty("SoundHolder").objectReferenceValue;
            Object.DestroyImmediate(root.GetComponent(Game("Buildings.Berth")));
            Object.DestroyImmediate(root.GetComponent(Game("Buildings.Harbor")));
            var bridge = new SerializedObject(root.AddComponent(Game("Buildings.Bridge")));
            bridge.FindProperty("MaxHealth").floatValue = 100;
            bridge.FindProperty("buildingSize").intValue = 3;
            bridge.FindProperty("MaxInhabitants").intValue = 0;
            bridge.FindProperty("SoundHolder").objectReferenceValue = sounds;
            bridge.ApplyModifiedPropertiesWithoutUndo();
            root.GetComponent<EventCost>().Cost = Cost;
            var footprint = new SerializedObject(root.GetComponent("PlanetFootprint"));
            footprint.FindProperty("rule").intValue = 2;
            footprint.FindProperty("row").intValue = 2;
            footprint.ApplyModifiedPropertiesWithoutUndo();
            var box = root.GetComponentInChildren<BoxCollider2D>();
            box.gameObject.AddComponent<PolygonCollider2D>();
            Object.DestroyImmediate(box);
            root.GetComponentInChildren<SpriteRenderer>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Picture);
            PrefabUtility.SaveAsPrefabAsset(root, Target);
            return "Saved " + Target;
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
