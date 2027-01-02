#if UNITY_EDITOR
using PocketPlanet.Planet;
using UnityEngine;

namespace PocketPlanet.PlayTests
{
	/// <summary>Leaves no free ground. Only buildings may be overlapped, and what fills the gaps is none.</summary>
	static class FullPlanet
	{
		static readonly float[] Widths = { 1f, .5f, .25f, .1f };

		public static void Fill()
		{
			var planet = PlanetHost.Active.Planet;
			foreach (float width in Widths)
			{
				var footprint = new Footprint(width, RowPreference.Any, new LandOnlyRule());
				float arc = 0f;
				while (planet.Placement.FindAnywhere(footprint, arc) is { } plot)
				{
					PlanetOccupant.On(new GameObject("Taken"), OccupantKind.Prop).Settle(plot);
					arc = plot.Range.Center;
				}
			}
		}
	}
}
#endif
