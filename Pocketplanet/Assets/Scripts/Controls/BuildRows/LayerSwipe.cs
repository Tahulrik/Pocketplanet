using System.Collections.Generic;
using Lean.Touch;
using UnityEngine;

/// <summary>
/// Two fingers moving up or down together. A pinch changes the finger spread a lot, a swipe barely does,
/// which is how the two are told apart.
/// </summary>
internal sealed class LayerSwipe
{
	readonly float distance;
	readonly float maxSpreadRatio;
	Vector2 travel;
	float startSpread;
	bool tracking;
	bool used;

	public bool Recognised { get; private set; }

	public LayerSwipe(float distance = .08f, float maxSpreadRatio = .5f)
	{
		this.distance = distance;
		this.maxSpreadRatio = maxSpreadRatio;
	}

	/// <summary>Call once a frame. Returns 1 for a swipe up and -1 for one down, once per gesture, otherwise 0.</summary>
	public int Update(List<LeanFinger> touching)
	{
		// Lifted fingers still appear for one frame; dropping them here is what ends the gesture.
		var fingers = touching.FindAll(finger => !finger.Up);
		if (fingers.Count != 2)
		{
			Reset();
			return 0;
		}
		if (!tracking)
		{
			tracking = true;
			used = false;
			travel = Vector2.zero;
			startSpread = LeanGesture.GetScreenDistance(fingers);
			return 0;
		}
		if (used)
			return 0;
		travel += LeanGesture.GetScreenDelta(fingers);
		float vertical = Mathf.Abs(travel.y);
		float needed = distance * Screen.height;
		float spreadChange = Mathf.Abs(LeanGesture.GetScreenDistance(fingers) - startSpread);
		Recognised = vertical > needed * .3f && spreadChange < vertical * maxSpreadRatio;
		if (vertical < needed || !Recognised)
			return 0;
		used = true;
		return travel.y > 0 ? 1 : -1;
	}

	public void Reset() => tracking = Recognised = false;
}
