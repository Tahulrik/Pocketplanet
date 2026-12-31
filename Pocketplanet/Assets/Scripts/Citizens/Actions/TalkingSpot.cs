using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens.Actions
{
	/// <summary>The free place right in front of a listener, where a speaker goes to stand face to face with them.</summary>
	internal sealed class TalkingSpot
	{
		internal const float Distance = .15f;
		const float BodyWidth = .09f;
		const float Precision = .005f;

		readonly CitizenBehaviour speaker;
		readonly CitizenBehaviour listener;

		/// <summary>1 or -1 along the rim, seen from the listener.</summary>
		readonly int side;

		TalkingSpot(CitizenBehaviour speaker, CitizenBehaviour listener, int side)
		{
			this.speaker = speaker;
			this.listener = listener;
			this.side = side;
		}

		internal WalkDirection SpeakerFacing => (WalkDirection)(-side);
		internal WalkDirection ListenerFacing => (WalkDirection)side;
		internal WalkDirection WayThere => Offset > 0f ? WalkDirection.Left : WalkDirection.Right;
		internal bool Reached => Mathf.Abs(Offset) <= Precision;

		float Arc => Reach.ArcOf(listener) + side * Distance;
		float Offset => ArcRange.SignedDelta(Reach.ArcOf(speaker), Arc, Reach.Frame.Circumference);

		/// <summary>The nearest free side, or null when there is no room to talk.</summary>
		internal static TalkingSpot Find(CitizenBehaviour speaker, CitizenBehaviour listener)
		{
			if (Reach.Land == null)
				return null;
			float offset = ArcRange.SignedDelta(Reach.ArcOf(listener), Reach.ArcOf(speaker), Reach.Frame.Circumference);
			int near = offset >= 0f ? 1 : -1;
			var spot = new TalkingSpot(speaker, listener, near);
			if (spot.IsFree())
				return spot;
			spot = new TalkingSpot(speaker, listener, -near);
			return spot.IsFree() ? spot : null;
		}

		/// <summary>One frame of walking. False when the way is blocked.</summary>
		internal bool Approach(float degrees)
		{
			float left = Mathf.Abs(Offset) / (Mathf.Deg2Rad * Reach.Frame.Radius);
			return speaker.Travel.Stroll((int)WayThere, Mathf.Min(degrees, left));
		}

		bool IsFree()
		{
			if (Reach.Land.IsSea(Arc))
				return false;
			foreach (var other in WorldObjects.People)
				if (other != null && other != speaker && other != listener && (IsClaimedBy(other) || IsBlockedBy(other)))
					return false;
			return true;
		}

		bool IsClaimedBy(CitizenBehaviour other) =>
			other.CurrentAction is TalkAction { Spot: { } spot } && spot.listener == listener && spot.side == side;

		bool IsBlockedBy(CitizenBehaviour other) =>
			!other.inBuilding && !other.Travel.Riding && other.CurrentSubState != SubState.Moving &&
			ArcRange.Distance(Reach.ArcOf(other), Arc, Reach.Frame.Circumference) < BodyWidth;
	}
}
