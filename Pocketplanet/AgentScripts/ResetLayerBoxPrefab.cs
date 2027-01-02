using PocketPlanet.Planet;
using UnityEditor;
using UnityEngine;

// Copies BuildRowIndicator's script defaults into the BuildRowControls prefab.
public static class ResetLayerBoxPrefab
{
    const string PrefabPath = "Assets/Prefabs/BuildRowControls.prefab";

    public static string Run()
    {
        if (Application.isPlaying)
            return "Refusing: in Play Mode.";
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        var temp = new GameObject("DefaultsSource");
        try
        {
            var target = root.GetComponent<BuildRowIndicator>();
            if (target == null)
                return "Prefab has no BuildRowIndicator";
            temp.AddComponent<BuildRowSelection>();
            EditorUtility.CopySerialized(temp.AddComponent<BuildRowIndicator>(), target);
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            return "Reset BuildRowIndicator values in " + PrefabPath;
        }
        finally
        {
            Object.DestroyImmediate(temp);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
