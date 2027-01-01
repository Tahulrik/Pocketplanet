using UnityEngine;

namespace Buildings
{
	/// <summary>The construction site of a plot, drawn as wide as the plot.</summary>
	internal static class PlotSite
	{
		/// <summary>How much the fence of a site reaches past the building.</summary>
		const float Margin = 1.19f;

		public static BuildingSize SizeFor(Building planned) =>
			planned is EmergencyStation ? BuildingSize.Small
			: !planned.TryGetComponent<BuildingPlot>(out var plot) ? planned.buildingSize
			: plot.Size == PlotSize.Small ? BuildingSize.Small : BuildingSize.Store;

		public static void Fit(GameObject site, Building planned)
		{
			if (!planned.TryGetComponent<BuildingPlot>(out var plot))
				return;
			var ground = site.GetComponentInChildren<SpriteRenderer>();
			var size = ground.transform.localScale;
			size.x *= PlotRules.For(plot.Size).Width * Margin / ground.sprite.bounds.size.x;
			ground.transform.localScale = size;
		}
	}
}
