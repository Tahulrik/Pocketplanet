using System.Collections.Generic;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;

// Two fingers moving up together push the layer belt back, down pushes it forward.
[RequireComponent(typeof(BuildRowSelection))]
public class BuildRowSwipeInput : MonoBehaviour
{
	[SerializeField, Range(0.02f, 0.3f), Tooltip("Vertical travel needed, as a fraction of screen height.")]
	float swipeDistance = 0.08f;
	[SerializeField, Range(0.1f, 1f), Tooltip("Largest spread change allowed, relative to the vertical travel.")]
	float maxSpreadRatio = 0.5f;

	BuildRowSelection selection;
	LayerSwipe swipe;

	public static bool IsSwiping { get; private set; }

	internal static event System.Action Swiped;

	void Awake()
	{
		selection = GetComponent<BuildRowSelection>();
		swipe = new LayerSwipe(swipeDistance, maxSpreadRatio);
	}

	void OnEnable() => LeanTouch.OnGesture += OnGesture;

	void OnDisable()
	{
		LeanTouch.OnGesture -= OnGesture;
		IsSwiping = false;
	}

	void OnGesture(List<LeanFinger> fingers)
	{
		if (CityInterior.IsOpen)
			swipe.Reset();
		else
			Push(swipe.Update(LeanTouch.GetFingers(true, false)));
		IsSwiping = swipe.Recognised;
	}

	void Push(int direction)
	{
		if (direction > 0)
			selection.PushBack();
		else if (direction < 0)
			selection.PushForward();
		if (direction != 0)
			Swiped?.Invoke();
	}
}
