using Lean.Touch;
using UnityEngine;

/// <summary>One finger dragging the rooms around. A drag that starts on the buttons or a pop-up is left alone.</summary>
internal sealed class InteriorDrag
{
	const float Start = .02f;
	readonly Transform controls;
	LeanFinger finger;

	/// <summary>Stays true until every finger is lifted, so letting go never presses the room underneath.</summary>
	public bool Moved { get; private set; }

	public InteriorDrag(Transform controls) => this.controls = controls;

	public Vector2 Update(bool blocked)
	{
		var fingers = LeanTouch.Fingers;
		if (fingers.Count == 0)
			Moved = false;
		if (blocked || fingers.Count != 1)
		{
			finger = null;
			return Vector2.zero;
		}
		var current = fingers[0];
		if (current.Down)
			finger = StartsOnControls(current) ? null : current;
		if (finger != current || current.Up)
			return Vector2.zero;
		if (!Moved && current.SwipeScreenDelta.magnitude < Mathf.Min(Screen.width, Screen.height) * Start)
			return Vector2.zero;
		Moved = true;
		return current.ScreenDelta;
	}

	bool StartsOnControls(LeanFinger touch)
	{
		var hits = LeanTouch.RaycastGui(touch.StartScreenPosition);
		return hits != null && hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(controls);
	}
}
