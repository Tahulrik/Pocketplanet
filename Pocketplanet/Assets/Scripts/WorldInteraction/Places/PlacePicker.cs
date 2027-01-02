using System.Collections.Generic;
using System.Linq;
using Buildings;
using Lean.Touch;
using UnityEngine;

/// <summary>Lights up every building that fits, lets the player tap one, and goes back to where they came from.</summary>
internal sealed class PlacePicker : MonoBehaviour
{
	const float Recheck = .5f;
	const float TapTolerance = .015f;
	static PlacePicker active;

	IPlaceChoice choice;
	Building inside;
	IReadOnlyList<Building> places;
	PlaceHighlights highlights;
	PickerView view;
	PickBar bar;
	float nextCheck;
	bool leaving;

	public static bool IsOpen => active != null;

	/// <param name="inside">The building to look into again afterwards.</param>
	public static void Open(IPlaceChoice choice, Building inside = null)
	{
		if (IsOpen || !choice.Exists || CityInterior.IsOpen || CameraRig.Controller == null)
			return;
		var selector = FindAnyObjectByType<WorldTapSelector>();
		if (selector != null)
			selector.Selection.Clear();
		active = new GameObject("Pick a building").AddComponent<PlacePicker>();
		active.Begin(choice, inside);
	}

	void Begin(IPlaceChoice asked, Building cameFrom)
	{
		choice = asked;
		inside = cameFrom;
		places = choice.FindPlaces();
		highlights = new PlaceHighlights(transform);
		view = new PickerView();
		view.Open(places);
		bar = new PickBar(transform, choice.Title, places.Count > 0 ? "Tap a highlighted building" : choice.NoneFits, Leave, Shortcut());
		LayerPicker.Open(gameObject, () => null);
		LeanTouch.OnFingerTap += OnTap;
	}

	(string, System.Action)? Shortcut() => choice.Shortcut is { } shortcut ? (shortcut.label, () => { shortcut.choose(); Leave(); }) : null;

	void OnTap(LeanFinger finger)
	{
		var camera = Camera.main;
		if (leaving || PlaceMenu.IsOpen || finger.StartedOverGui || finger.IsOverGui || camera == null)
			return;
		var place = highlights.At(PlanetPlane.FromScreen(finger.ScreenPosition), camera.orthographicSize * 2f * TapTolerance);
		if (place != null)
			Ask(place);
	}

	void Ask(Building place)
	{
		if (choice.Exists && choice.Fits(place))
			PlaceMenu.Open(place, menu => choice.CardFor(place, menu, Leave));
	}

	void LateUpdate()
	{
		if (leaving)
		{
			if (view.IsBack)
				GoBackInside();
			return;
		}
		if (PlaceMenu.IsOpen)
			return;
		if (ObjectSpawner.Active != null || MoveSpotPicker.IsOpen)
		{
			MakeWay();
			return;
		}
		if (!choice.Exists || CityInterior.IsOpen || CancelInput.TryUse())
		{
			Leave();
			return;
		}
		if (Time.unscaledTime >= nextCheck)
		{
			nextCheck = Time.unscaledTime + Recheck;
			highlights.Show(places.Where(choice.Fits));
		}
		if (Camera.main != null)
			highlights.Follow(Camera.main.orthographicSize * 2f);
	}

	void Leave()
	{
		if (leaving)
			return;
		leaving = true;
		PlaceMenu.Close();
		foreach (Transform part in transform)
			part.gameObject.SetActive(false);
		view.Close();
	}

	// Whoever places a building took over the view from above, and brings back the one from before when they are done.
	void MakeWay()
	{
		active = null;
		Destroy(gameObject);
	}

	void GoBackInside()
	{
		active = null;
		Destroy(gameObject);
		if (inside != null)
			HouseInterior.Open(inside);
	}

	void OnDestroy()
	{
		LeanTouch.OnFingerTap -= OnTap;
		highlights?.Destroy();
		if (active == this)
			active = null;
	}
}
