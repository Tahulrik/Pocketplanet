using PocketPlanet.Planet;

namespace Buildings
{
	/// <summary>A building that only helps what stands close enough. One that serves the whole city has no range.</summary>
	internal interface IHasRange
	{
		/// <summary>The ground it would reach from this place, with what it has now.</summary>
		ArcRange ReachedFrom(float arc);
	}
}
