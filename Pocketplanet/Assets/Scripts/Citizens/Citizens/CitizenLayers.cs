using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Citizens
{
	// The sprites a citizen currently wears, back to front. Works for people hidden inside a building.
	internal static class CitizenLayers
	{
		public static IEnumerable<SpriteRenderer> Visible(Transform body) =>
			body.GetComponentsInChildren<SpriteRenderer>(true)
				.Where(layer => layer.enabled && layer.sprite != null && IsShown(layer.transform, body))
				.OrderBy(layer => layer.sortingOrder);

		public static SpriteRenderer Part(Component person, string path) =>
			person.transform.Find($"{WorkUniform.LooksPath}/{path}").GetComponent<SpriteRenderer>();

		/// <summary>An empty picture over the whole person. The order is counted from their own lowest layer.</summary>
		public static SpriteRenderer Add(Component person, string title, int order)
		{
			var skin = Part(person, "Bodypart/BodyType");
			var layer = new GameObject(title) { layer = person.gameObject.layer }.AddComponent<SpriteRenderer>();
			layer.transform.SetParent(person.transform.Find(WorkUniform.LooksPath), false);
			layer.sharedMaterial = skin.sharedMaterial;
			layer.sortingLayerID = skin.sortingLayerID;
			layer.sortingOrder = person.GetComponent<Citizen>().layerIndex + order;
			return layer;
		}

		static bool IsShown(Transform layer, Transform body)
		{
			for (var part = layer; part != body; part = part.parent)
				if (!part.gameObject.activeSelf)
					return false;
			return true;
		}
	}
}
