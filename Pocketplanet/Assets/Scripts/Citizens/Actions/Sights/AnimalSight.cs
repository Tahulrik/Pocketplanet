using PocketPlanet.Planet;

namespace Citizens.Actions
{
	internal sealed class AnimalSight : Attraction
	{
		readonly Critter animal;

		internal AnimalSight(Critter animal) => this.animal = animal;

		internal override bool IsThere => !animal.IsGone && !animal.IsLeaving && !animal.IsFlying;
		internal override float Arc => animal.Arc;
	}
}
