using System.Collections.Generic;
using UnityEngine;

internal sealed class CityHudVisibility
{
	readonly List<(CanvasGroup group, float opacity, bool temporary, bool blocks)> layers = new();

	public CityHudVisibility(Canvas interior)
	{
		foreach (var canvas in Object.FindObjectsByType<Canvas>())
		{
			if (!canvas.isRootCanvas || canvas == interior || canvas.renderMode == RenderMode.WorldSpace
				|| canvas.sortingOrder >= interior.sortingOrder)
				continue;
			bool temporary = !canvas.TryGetComponent<CanvasGroup>(out var group);
			if (temporary)
				group = canvas.gameObject.AddComponent<CanvasGroup>();
			layers.Add((group, group.alpha, temporary, group.blocksRaycasts));
			group.blocksRaycasts = false;
		}
	}

	public void Fade(float amount)
	{
		foreach (var layer in layers)
			if (layer.group != null)
				layer.group.alpha = layer.opacity * (1f - amount);
	}

	public void Restore()
	{
		Fade(0);
		foreach (var layer in layers)
			if (layer.group != null)
			{
				layer.group.blocksRaycasts = layer.blocks;
				if (layer.temporary)
					Object.Destroy(layer.group);
			}
	}
}
