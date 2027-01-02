using PocketPlanet.Planet;

namespace Citizens.Actions
{
	/// <summary>Keeps people who stand still from standing in each other.</summary>
	internal static class StandingRoom
	{
		const float BodyWidth = .09f;

		internal static bool Overlaps(float arc, float other) =>
			ArcRange.Distance(arc, other, Reach.Frame.Circumference) < BodyWidth;

		internal static bool IsTakenBy(CitizenBehaviour person, float arc) =>
			!person.inBuilding && !person.Travel.Riding && person.CurrentSubState != SubState.Moving &&
			Overlaps(Reach.ArcOf(person), arc);
	}
}
