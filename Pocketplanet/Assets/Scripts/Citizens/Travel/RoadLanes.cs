using UnityEngine;

namespace Citizens
{
	/// <summary>Where vehicles drive and park on the road that is drawn below the surface line. Traffic keeps right.</summary>
	internal static class RoadLanes
	{
		internal const float Kerb = -.105f;
		const float FarLane = -.165f;
		const float NearLane = -.25f;
		const float SidewaysSpeed = .6f;
		const float PullOverDistance = .9f;
		// Everyone on the pavement walks behind the road, and every citizen takes the next ten places in the order.
		const int InFrontOfPeople = 10000;

		/// <summary>The next height while driving. Near their stop they pull over to the kerb.</summary>
		internal static float Steer(float height, float heading, float left, float seconds)
		{
			float lane = left < PullOverDistance ? Kerb : heading < 0f ? NearLane : FarLane;
			return Mathf.MoveTowards(height, lane, SidewaysSpeed * seconds);
		}

		/// <summary>Lower on the road is closer to the viewer.</summary>
		internal static int OrderAt(float height) => InFrontOfPeople + Mathf.RoundToInt(-height * 100f);
	}
}
