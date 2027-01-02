using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>A place to stand on one side of a sight.</summary>
	internal sealed class Viewpoint
	{
		const float Closest = .2f;
		const float Furthest = .45f;

		readonly int side;
		readonly float distance;
		readonly float fixedArc;

		Viewpoint(Attraction sight, int side, float distance, float fixedArc)
		{
			Sight = sight;
			this.side = side;
			this.distance = distance;
			this.fixedArc = fixedArc;
		}

		internal Attraction Sight { get; }
		internal float Arc => Sight.IsFarAway ? fixedArc : Sight.Arc + side * distance;
		internal WalkDirection Facing => (WalkDirection)(-side);

		/// <summary>On the side they come from, or null when they can't stand there.</summary>
		internal static Viewpoint Of(Attraction sight, CitizenBehaviour person)
		{
			float here = Reach.ArcOf(person);
			int side = ArcRange.SignedDelta(sight.Arc, here, Reach.Frame.Circumference) >= 0f ? 1 : -1;
			var view = new Viewpoint(sight, side, Random.Range(Closest, Furthest), here);
			return view.IsFree(person, here) ? view : null;
		}

		bool IsFree(CitizenBehaviour person, float from)
		{
			if (!Sight.IsFarAway && (Reach.Land.IsSea(Arc) || !Reach.Land.SameLand(from, Arc)))
				return false;
			foreach (var other in WorldObjects.People)
				if (other != null && other != person && (StandingRoom.IsTakenBy(other, Arc) || Claims(other)))
					return false;
			return true;
		}

		bool Claims(CitizenBehaviour other) =>
			other.CurrentAction is Sightseeing tour && StandingRoom.Overlaps(tour.View.Arc, Arc);
	}
}
