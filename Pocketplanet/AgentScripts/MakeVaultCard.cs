using UnityEditor;
using UnityEngine;

// Builds the vault's card for the Build menu. Only needs to run again if the card changes.
public static class MakeVaultCard
{
    const string Picture = "Assets/Graphics/Blockwork/Vault.png";

    public static string Run()
    {
        AssetDatabase.Refresh();
        var card = new GameObject("Vault");
        try
        {
            card.AddComponent(System.Type.GetType("Vault, Assembly-CSharp"));
            card.AddComponent<EventCost>().Cost = 5;
            card.AddComponent<EventTypeTag>()._EventType = EventCategory.Building;
            var picture = card.AddComponent<SpriteRenderer>();
            picture.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Picture);
            picture.enabled = false;
            PrefabUtility.SaveAsPrefabAsset(card, "Assets/Resources/Buildings/Underground/Vault.prefab");
            return "Saved with " + picture.sprite;
        }
        finally
        {
            Object.DestroyImmediate(card);
        }
    }
}
