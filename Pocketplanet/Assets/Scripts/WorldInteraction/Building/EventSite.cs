using System;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Events start anywhere near the planet.</summary>
sealed class EventSite : IBuildSite
{
	const float Below = 2f;
	const float Above = 10f;
	readonly Action<Vector2> release;

	internal EventSite(Action<Vector2> release) => this.release = release;

	public BuildSpot Find(Vector2 pointer)
	{
		float distance = pointer.magnitude;
		bool near = distance >= Planet.Radius - Below && distance <= Planet.Radius + Above;
		return new BuildSpot(pointer, near ? PlacementReason.None : PlacementReason.RuleViolation);
	}

	public bool Build(BuildSpot spot)
	{
		release(spot.Position);
		return true;
	}
}
