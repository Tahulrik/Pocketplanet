using Lean.Touch;
using UnityEngine;

internal sealed class InteriorPinch
{
	// The finger spread at which the whole building is in view. Closer than that leaves it.
	float whole;
	int first;
	int second;
	bool tracking;

	public bool Held { get; private set; }
	public float Pull { get; private set; }
	public bool Committed => Pull >= 1;
	public bool Zooming => tracking;
	public float Zoom { get; private set; }
	public Vector2 Centre { get; private set; }

	// Unity's event system can dispatch a click before LeanTouch updates the finger list.
	public bool BlocksClick => Held || Input.touchCount > 1;

	public void Update(float zoom)
	{
		var fingers = LeanTouch.Fingers;
		if (fingers.Count == 0)
			Held = false;
		else if (fingers.Count >= 2)
			Held = true;

		if (Committed)
			return;
		if (fingers.Count != 2)
		{
			tracking = false;
			Pull = Mathf.MoveTowards(Pull, 0, Time.unscaledDeltaTime * 8);
			return;
		}

		var a = fingers[0];
		var b = fingers[1];
		float spread = Vector2.Distance(a.ScreenPosition, b.ScreenPosition);
		if (!tracking || first != a.Index || second != b.Index)
		{
			tracking = a.Set && b.Set;
			first = a.Index;
			second = b.Index;
			whole = spread / zoom;
			Zoom = zoom;
			Centre = (a.ScreenPosition + b.ScreenPosition) / 2;
			Pull = 0;
			return;
		}

		whole = Mathf.Max(whole, spread / InteriorView.MaxZoom);
		Zoom = Mathf.Max(1, spread / whole);
		Centre = (a.ScreenPosition + b.ScreenPosition) / 2;
		float screen = Mathf.Min(Screen.width, Screen.height);
		float threshold = Mathf.Clamp(whole * .25f, screen * .06f, screen * .14f);
		Pull = Mathf.InverseLerp(screen * .012f, threshold, whole - spread);
	}
}
