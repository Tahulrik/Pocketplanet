using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Saving
{
	/// <summary>Finds the prefab a building was made from, and the prefab for a name in the save.</summary>
	internal sealed class BuildingCatalog
	{
		// Unity adds "(Clone)" to copies and " (1)" to a second one in a scene. "Building_Medium 1" is a prefab of its own.
		static readonly Regex Copy = new(@"(\(Clone\)| \(\d+\))+$");

		readonly Dictionary<string, GameObject> prefabs = new();

		public BuildingCatalog()
		{
			foreach (var prefab in Resources.LoadAll<GameObject>("Buildings"))
				prefabs[prefab.name] = prefab;
		}

		public static string NameOf(GameObject building) => Copy.Replace(building.name, "");

		public GameObject Find(string name) => name != null && prefabs.TryGetValue(name, out var prefab) ? prefab : null;
	}
}
