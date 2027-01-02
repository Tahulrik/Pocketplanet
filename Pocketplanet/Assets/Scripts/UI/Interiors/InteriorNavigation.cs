using Lean.Touch;
using UnityEngine;

/// <summary>Moves the view inside a building and tells when the player asks to go back to the city.</summary>
internal sealed class InteriorNavigation
{
	const float WheelStep = .18f;
	const float WheelPause = .4f;
	readonly InteriorView view = new();
	readonly InteriorPinch pinch = new();
	readonly LayerSwipe swipe = new();
	readonly InteriorDrag drag;
	float lastWheel = float.NegativeInfinity;

	public bool Held => pinch.Held;
	public bool BlocksClick => pinch.BlocksClick || drag.Moved;
	public bool Leaves { get; private set; }

	public InteriorNavigation(Transform controls) => drag = new InteriorDrag(controls);

	public Rect Area(Rect frame) => view.Area(frame, pinch.Pull);

	public void Resize(Rect frame) => view.KeepInReach(frame);

	/// <summary>Returns whether the view changed. The view only moves once the building is fully open.</summary>
	public bool Update(Rect frame, bool open, bool outdoors)
	{
		var before = Area(frame);
		bool swiped = swipe.Update(LeanTouch.Fingers) != 0;
		pinch.Update(outdoors ? 1 : view.Zoom);
		var dragged = drag.Update(!open || outdoors || pinch.Held);
		Leaves = pinch.Committed || open && (swiped || Input.GetKeyDown(BuildRowDesktopInput.CycleKey));
		if (open && !outdoors)
		{
			if (pinch.Zooming && !swipe.Recognised)
				view.ZoomTo(frame, pinch.Zoom, pinch.Centre);
			view.Move(frame, dragged);
		}
		if (open)
			ReadWheel(frame, outdoors);
		return before != Area(frame);
	}

	void ReadWheel(Rect frame, bool outdoors)
	{
		float wheel = Input.mouseScrollDelta.y;
		if (wheel == 0 || Held)
			return;
		bool paused = Time.unscaledTime - lastWheel > WheelPause;
		lastWheel = Time.unscaledTime;
		if (BuildRowDesktopInput.IsLayerWheelHeld || wheel < 0 && (outdoors || view.Zoom <= 1) && paused)
			Leaves = true;
		else if (!outdoors)
			view.ZoomTo(frame, view.Zoom * Mathf.Pow(1 - WheelStep, -wheel), Input.mousePosition);
	}
}
