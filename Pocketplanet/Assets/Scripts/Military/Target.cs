using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>The side of a monster that faces whoever shoots at it.</summary>
	internal readonly struct Target
	{
		const float HalfBody = .35f;
		const float ChestHeight = .95f;

		readonly float side;
		readonly float height;

		Target(BlockZillaBehaviour monster, float side, float height)
		{
			Monster = monster;
			this.side = side;
			this.height = height;
		}

		public BlockZillaBehaviour Monster { get; }

		public static Target From(float arc, BlockZillaBehaviour monster) =>
			new(monster, Offset(arc, monster) > 0f ? -1f : 1f, ChestHeight + Random.Range(-.3f, .3f));

		/// <summary>The way to a monster along the rim, negative for the other direction.</summary>
		public static float Offset(float arc, BlockZillaBehaviour monster) =>
			ArcRange.SignedDelta(arc, Reach.ArcOf(monster), Reach.Frame.Circumference);

		public Vector2 Place => Reach.Frame.ToWorld(new PlanetCoord(Reach.ArcOf(Monster) + side * HalfBody, height));
	}
}
