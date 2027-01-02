using Citizens;
using Buildings;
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

		Target(Component enemy, float side, float height)
		{
			Enemy = enemy;
			this.side = side;
			this.height = height;
		}

		public Component Enemy { get; }

		public static Target From(float arc, BlockZillaBehaviour monster) =>
			new(monster, Offset(arc, monster) > 0f ? -1f : 1f, ChestHeight + Random.Range(-.3f, .3f));

		/// <summary>The way to a monster along the rim, negative for the other direction.</summary>
		public static float Offset(float arc, Component enemy) =>
			ArcRange.SignedDelta(arc, Reach.ArcOf(enemy), Reach.Frame.Circumference);

		public static Target Ship(AlienShip ship) => new(ship, 0, 0);

		public Vector2 Place => Enemy is AlienShip ship ? ship.Centre
			: Reach.Frame.ToWorld(new PlanetCoord(Reach.ArcOf(Enemy) + side * HalfBody, height));

		public void Hit(float damage)
		{
			if (Enemy == null)
				return;
			if (Enemy is AlienShip ship)
				ship.Repel(damage);
			else if (Enemy is BlockZillaBehaviour monster && Threats.IsInSight(monster))
				ArmyRules.Hurt(monster, damage);
		}
	}
}
