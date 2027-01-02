using UnityEditor;
using UnityEngine;

// Builds the bunker entrance from the subway station's prefab. Only needs to run again if the card changes.
public static class MakeEntranceCard
{
    const string Station = "Assets/Resources/Buildings/Landmarks/SubwayStation.prefab";
    const string Entrance = "Assets/Resources/Buildings/Landmarks/BunkerEntrance.prefab";
    const string Picture = "Assets/Graphics/Blockwork/BunkerEntrance.png";

    public static string Run()
    {
        AssetDatabase.Refresh();
        var root = PrefabUtility.LoadPrefabContents(Station);
        try
        {
            root.name = "BunkerEntrance";
            ReplaceBuilding(root);
            var picture = root.GetComponentInChildren<SpriteRenderer>();
            picture.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Picture);
            var collider = root.GetComponentInChildren<BoxCollider2D>();
            collider.size = new Vector2(.54f, .41f);
            collider.offset = new Vector2(0, .205f);
            root.GetComponent<EventCost>().Cost = 1;
            var footprint = new SerializedObject(root.GetComponent("PlanetFootprint"));
            footprint.FindProperty("width").floatValue = .62f;
            footprint.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, Entrance);
            return "Saved with " + picture.sprite;
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void ReplaceBuilding(GameObject root)
    {
        var station = root.GetComponent("SubwayStation");
        var from = new SerializedObject(station);
        var entrance = new SerializedObject(root.AddComponent(System.Type.GetType("Buildings.BunkerEntrance, Assembly-CSharp")));
        for (var field = from.GetIterator(); field.Next(true);)
            if (!field.propertyPath.StartsWith("m_"))
                entrance.CopyFromSerializedPropertyIfDifferent(field);
        entrance.ApplyModifiedPropertiesWithoutUndo();
        Object.DestroyImmediate(station);
    }
}
