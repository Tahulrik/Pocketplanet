using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Military
{
	/// <summary>Where it is, and its way through the air.</summary>
	internal sealed class RobotFlight
	{
		const float Near = .03f;
		const float SlowestShare = .25f;

		internal float Arc { get; private set; }
		internal float Height { get; private set; }
		/// <summary>1 to the right, -1 to the left, and 0 while it rises or lands.</summary>
		internal float Heading { get; private set; }

		internal RobotFlight(PlanetCoord start)
		{
			Arc = start.Arc;
			Height = start.Height;
		}

		internal Vector2 Place => Reach.Frame.ToWorld(new PlanetCoord(Arc, Height));
		internal Quaternion Upright => Reach.Frame.UprightRotation(Arc);

		internal float DistanceTo(float arc) => ArcRange.Distance(Arc, arc, Reach.Frame.Circumference);

		/// <summary>Up, over and down again. True once it is there.</summary>
		internal bool FlyTo(PlanetCoord goal)
		{
			float offset = ArcRange.SignedDelta(Arc, goal.Arc, Reach.Frame.Circumference);
			float left = Mathf.Abs(offset);
			float speed = RobotRules.FlightSpeed * Mathf.Clamp(left, SlowestShare, 1f) * Mathf.Clamp01((Height - goal.Height) / .4f + (left < .2f ? 1f : 0f));
			float step = Mathf.Min(speed * Time.deltaTime, left);
			Arc = ArcRange.Wrap(Arc + Mathf.Sign(offset) * step, Reach.Frame.Circumference);
			Heading = Mathf.MoveTowards(Heading, left > .5f ? -Mathf.Sign(offset) : 0f, 2f * Time.deltaTime);
			float aim = Mathf.Min(RobotRules.Cruise, goal.Height + left - step);
			Height = Mathf.MoveTowards(Height, aim, RobotRules.ClimbSpeed * Time.deltaTime);
			return left - step <= Near && Mathf.Abs(Height - goal.Height) <= Near;
		}

		internal void Climb() => Height += RobotRules.ClimbSpeed * 2f * Time.deltaTime;
	}
}
