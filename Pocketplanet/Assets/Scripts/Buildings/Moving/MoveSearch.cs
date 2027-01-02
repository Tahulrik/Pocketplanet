using PocketPlanet.Planet;

namespace Buildings
{
	/// <summary>Looks where a building could go. It remembers the last answer until the place or the ground may have changed.</summary>
	internal sealed class MoveSearch
	{
		const float Recheck = .25f;

		readonly Building building;
		readonly Footprint footprint;
		readonly IPlanet planet;
		float arc = float.NaN;
		SurfaceRow? row;
		float checkedAt;

		public MoveSearch(Building building, IPlanet planet)
		{
			this.building = building;
			this.planet = planet;
			footprint = MoveRules.FootprintOf(building);
		}

		public PlacementResult Plot { get; private set; }

		/// <summary>Why it can't go there, or none.</summary>
		public PlacementReason Objection { get; private set; }

		/// <summary>Whether the building itself is in the way.</summary>
		public bool IsAtHome { get; private set; }

		public void Look(float at, SurfaceRow? layer, float now)
		{
			if (at == arc && layer == row && now < checkedAt + Recheck)
				return;
			arc = at;
			row = layer;
			checkedAt = now;
			Plot = layer.HasValue ? planet.Placement.CheckPointedAt(footprint, at, layer.Value) : planet.Placement.Check(footprint, at);
			Objection = building.ObjectionTo(Plot);
			IsAtHome = Objection == PlacementReason.Occupied && building.Plot is { } home
				&& home.Row == Plot.Row && home.Range.Overlaps(Plot.Range);
		}
	}
}
