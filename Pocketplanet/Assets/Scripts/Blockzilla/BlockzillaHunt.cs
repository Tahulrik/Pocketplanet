using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Decides where Blockzilla goes: to one house after another, and back to the sea when none is left.</summary>
internal sealed class BlockzillaHunt
{
	const float SearchSeconds = 1f;

	readonly PlanetFrame frame = PlanetHost.Active.Planet.Frame;
	readonly Transform body;
	Building prey;
	int vainAttacks;
	float healthBefore;
	float nextSearch;

	public BlockzillaHunt(Transform body) => this.body = body;

	public Building Target
	{
		get
		{
			if (vainAttacks >= BlockzillaRules.Patience || !Prey.CanBeHunted(prey))
				Search();
			return prey;
		}
	}

	public void CountAttack()
	{
		vainAttacks = prey.Health < healthBefore ? 0 : vainAttacks + 1;
		healthBefore = prey.Health;
	}

	/// <summary>The way there along the rim, positive to the left.</summary>
	public float WayTo(Vector2 place) =>
		ArcRange.SignedDelta(frame.ToCoord(body.position).Arc, frame.ToCoord(place).Arc, frame.Circumference);

	void Search()
	{
		if (prey is null && Time.time < nextSearch)
			return;
		nextSearch = Time.time + SearchSeconds;
		vainAttacks = 0;
		healthBefore = float.PositiveInfinity;
		prey = Prey.PickAnother(prey);
	}
}
