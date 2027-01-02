#if UNITY_EDITOR
using Buildings;
using PocketPlanet.Planet;

namespace TestLevels
{
	/// <summary>A building of a test level. It goes to the nearest free spot, in any layer unless one is named.</summary>
	internal readonly struct LevelBuilding
	{
		public string Prefab { get; }
		public float Arc { get; }
		public SurfaceRow? Row { get; }
		public string Name { get; }
		/// <summary>Only for a factory.</summary>
		public Goods? Product { get; }

		public LevelBuilding(string prefab, float arc, SurfaceRow? row = null, string name = null, Goods? product = null)
		{
			Prefab = prefab;
			Arc = arc;
			Row = row;
			Name = name ?? prefab;
			Product = product;
		}
	}
}
#endif
