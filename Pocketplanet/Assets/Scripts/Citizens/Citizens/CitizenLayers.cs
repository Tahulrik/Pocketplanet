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

		static bool IsShown(Transform layer, Transform body)
		{
			for (var part = layer; part != body; part = part.parent)
				if (!part.gameObject.activeSelf)
					return false;
			return true;
		}
	}
}
