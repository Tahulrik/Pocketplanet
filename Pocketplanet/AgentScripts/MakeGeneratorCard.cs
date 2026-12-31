using UnityEditor;
using UnityEngine;

// Builds the backup generator's card for the Build menu. Only needs to run again if the card changes.
public static class MakeGeneratorCard
{
    const string Picture = "Assets/Graphics/Blockwork/Generator.png";

    public static string Run()
    {
        AssetDatabase.Refresh();
        var card = new GameObject("Generator");
        try
        {
            card.AddComponent(System.Type.GetType("Generator, Assembly-CSharp"));
            card.AddComponent<EventCost>().Cost = 2;
            card.AddComponent<EventTypeTag>()._EventType = EventCategory.Building;
            var picture = card.AddComponent<SpriteRenderer>();
            picture.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Picture);
            picture.enabled = false;
            PrefabUtility.SaveAsPrefabAsset(card, "Assets/Resources/Buildings/Underground/Generator.prefab");
            return "Saved with " + picture.sprite;
        }
        finally
        {
            Object.DestroyImmediate(card);
        }
    }
}
