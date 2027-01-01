using System;
using UnityEngine;

namespace Buildings
{
	/// <summary>Places where visitors walk to, look around for a while and walk back from.</summary>
	internal sealed class Stroll : Ride
	{
		[Serializable]
		struct Spot
		{
			public Vector2 door;
			public Vector2 view;
		}

		const float Speed = .16f;
		const float LookSeconds = 7f;
		const float StepHeight = .012f;
		const float StepsPerSecond = 3f;

		[SerializeField] Spot[] spots;

		float longest;

		internal override int Seats => spots.Length;
		internal override int Order => 0;
		internal override float Seconds => longest;

		void Awake()
		{
			for (int i = 0; i < spots.Length; i++)
				longest = Mathf.Max(longest, DurationOf(i));
		}

		internal override bool CanBoard(int spot) => true;
		internal override bool IsOver(int spot, float time) => time >= DurationOf(spot);

		internal override RidePose? PoseAt(int spot, float time)
		{
			var (door, view) = (spots[spot].door, spots[spot].view);
			float walk = WalkOf(spot);
			float back = time - walk - LookSeconds;
			bool looks = time > walk && back < 0f;
			var place = Vector2.Lerp(door, view, Mathf.Min(time, walk + LookSeconds + walk - time) / walk);
			if (!looks)
				place.y += StepHeight * Mathf.Abs(Mathf.Sin(time * StepsPerSecond * Mathf.PI));
			return new RidePose(place, view.x < door.x == back < 0f);
		}

		float WalkOf(int spot) => Vector2.Distance(spots[spot].door, spots[spot].view) / Speed;
		float DurationOf(int spot) => 2f * WalkOf(spot) + LookSeconds;
	}
}
