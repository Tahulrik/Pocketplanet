using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>A building at a place where it might go. The building may be a prefab or one that already stands elsewhere.</summary>
	internal readonly struct Candidate
	{
		public readonly Component Building;
		public readonly float Arc;

		public Candidate(Component building, float arc)
		{
			Building = building;
			Arc = arc;
		}

		public Vector2 Position => Reach.Frame.ToWorld(new PlanetCoord(Arc, 0f));
	}
}
