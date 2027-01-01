using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>A building that gets to level 3 with two paid upgrades.</summary>
	internal interface IGrows
	{
		BuildingGrowth Growth { get; }

		/// <summary>What the next level brings, for the question that comes first.</summary>
		string NextBenefit { get; }

		/// <summary>What reaching that level costs.</summary>
		int PriceOf(int level) => LevelRules.PriceOf(level);

		/// <summary>The height of the front its rooms were measured on.</summary>
		float RoomFrontHeight { get; }

		/// <summary>The picture of a level above the first.</summary>
		Sprite FrontAt(int level);

		/// <summary>How far it would reach after growing. Null for one without a range.</summary>
		ArcRange? NextReach(float arc);

		void Grow();
	}
}
