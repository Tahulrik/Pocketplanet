using UnityEditor;
using UnityEngine;

// Builds the card for the Build menu. Only needs to run again if the card changes.
public static class MakeBunkerCard
{
    const string Folder = "Assets/Resources/Buildings/Underground";

    const string Picture = "Assets/Graphics/Blockwork/Bunker.png";

    static void CutPicture()
    {
        var atlas = new Texture2D(2, 2);
        atlas.LoadImage(System.IO.File.ReadAllBytes("Assets/Resources/Districts.png"));
        var tile = new Texture2D(160, 96);
        tile.SetPixels(atlas.GetPixels(0, atlas.height - 96, 160, 96));
        System.IO.File.WriteAllBytes(Picture, tile.EncodeToPNG());
        Object.DestroyImmediate(atlas);
        Object.DestroyImmediate(tile);
    }

    public static string Run()
    {
        CutPicture();
        AssetDatabase.Refresh();
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets/Resources/Buildings", "Underground");
        var card = new GameObject("Bunker");
        try
        {
            card.AddComponent(System.Type.GetType("Bunker, Assembly-CSharp"));
            card.AddComponent<EventCost>().Cost = 2;
            card.AddComponent<EventTypeTag>()._EventType = EventCategory.Building;
            var picture = card.AddComponent<SpriteRenderer>();
            picture.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Picture);
            picture.enabled = false;
            PrefabUtility.SaveAsPrefabAsset(card, Folder + "/Bunker.prefab");
            return "Saved with " + picture.sprite;
        }
        finally
        {
            Object.DestroyImmediate(card);
        }
    }
}
