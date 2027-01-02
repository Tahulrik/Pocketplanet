using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	// A building that looks different depending on where it is placed.
	public interface IPlacementPreview
	{
		Sprite PictureAt(PlacementResult placement);
	}
}
