using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;

// Turns taps in city view into selections: a tap on something selects it, a tap on empty space clears.
public class WorldTapSelector : MonoBehaviour
{
	[SerializeField, Range(0f, 0.1f), Tooltip("Extra tap tolerance around sprites, as a fraction of the camera's view height.")]
	float tapTolerance = 0.015f;
	static WorldTapSelector active;
	Vector2 lastTap;
	GameObject tapped;

	public Selection Selection { get; private set; }
	public ContextActionCatalog Actions { get; } = new ContextActionCatalog();

	internal static bool IsSelected(GameObject target) => active != null && active.Selection.Current == target;

	void Awake()
	{
		active = this;
		Selection = new Selection(WorldPicker.IsPickable);
		gameObject.AddComponent<SelectedRange>();
	}

	void OnEnable() => LeanTouch.OnFingerTap += OnTap;

	void OnDisable() => LeanTouch.OnFingerTap -= OnTap;

	void Update()
	{
		Selection.Refresh();
		if (Selection.HasTarget && !CityInterior.IsOpen && !IsPlacingSomething && CancelInput.TryUse())
			Selection.Clear();
	}

	void OnTap(LeanFinger finger)
	{
		if (CityInterior.IsOpen || finger.StartedOverGui || finger.IsOverGui || IsPlacingSomething || !CameraRig.IsInCityView() || Camera.main == null)
		{
			tapped = null;
			return;
		}

		// Framing the selection can move the building between taps.
		if (finger.TapCount > 1)
		{
			if (finger.TapCount == 2 && tapped != null && Selection.Current == tapped
				&& Vector2.Distance(lastTap, finger.ScreenPosition) < Screen.height * 0.06f
				&& RowDepthStyle.IsInteractiveObject(Selection.Current) && (CityInterior.Open(tapped) || TryFollow(tapped)))
				GetComponent<ArcMenuView>()?.Close();
			tapped = null;
			return;
		}
		var margin = Camera.main.orthographicSize * 2f * tapTolerance;
		var target = PickAt(PlanetPlane.FromScreen(finger.ScreenPosition), margin);
		lastTap = finger.ScreenPosition;
		tapped = target;
		if (target == null || !Actions.HasActions(target))
			Selection.Clear();
		else
			Selection.Select(target);
	}

	static bool TryFollow(GameObject target)
	{
		if (!Followable.Is(target))
			return false;
		CameraRig.Controller.Follow(target.transform);
		return true;
	}

	// What is drawn underground covers the foundations behind it.
	static GameObject PickAt(Vector2 point, float margin)
	{
		var below = PlanetDistricts.Current != null ? PlanetDistricts.Current.Below : null;
		return below != null && below.Covers(point) ? below.Pick(point) : WorldPicker.Pick(point, margin);
	}

	internal static bool IsPlacingSomething => ObjectSpawner.Active != null || MoveSpotPicker.IsOpen || PlacePicker.IsOpen;
}
