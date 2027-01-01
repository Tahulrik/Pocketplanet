using UnityEngine;

namespace Buildings
{
	/// <summary>Says which plot a building stands on. Buildings from before there were plots have none.</summary>
	internal sealed class BuildingPlot : MonoBehaviour
	{
		[SerializeField] PlotSize size;

		public PlotSize Size => size;

		public static void Pin(Building building, PlotSize size)
		{
			if (!building.TryGetComponent<BuildingPlot>(out var plot))
				plot = building.gameObject.AddComponent<BuildingPlot>();
			plot.size = size;
		}
	}
}
