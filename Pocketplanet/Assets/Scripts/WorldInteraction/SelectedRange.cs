using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Shows how far the selected building reaches, and what an upgrade would add while the player is asked about it.</summary>
[RequireComponent(typeof(WorldTapSelector))]
public sealed class SelectedRange : MonoBehaviour
{
	static SelectedRange active;

	WorldTapSelector selector;
	RangeView view;
	GameObject growing;
	float grownRange;

	void Awake()
	{
		active = this;
		selector = GetComponent<WorldTapSelector>();
	}

	internal static void ShowGrowth(Component building, float range)
	{
		if (active == null)
			return;
		active.growing = building.gameObject;
		active.grownRange = range;
	}

	internal static void HideGrowth()
	{
		if (active != null)
			active.growing = null;
	}

	void LateUpdate()
	{
		var target = selector.Selection.Current;
		if (!CanShow || target == null || !target.TryGetComponent<IHasRange>(out var building))
		{
			Hide();
			return;
		}
		if (view == null)
			view = RangeView.Create();
		float arc = Reach.Frame.ToCoord(Buried.PositionOf(target)).Arc;
		var current = building.ReachedFrom(arc);
		view.Show(arc, current, target == growing ? Reach.Land.Within(arc, grownRange) : current);
	}

	static bool CanShow => Reach.Land != null && !CityInterior.IsOpen && !MoveSpotPicker.IsOpen && ObjectSpawner.Active == null && CameraRig.IsInCityView();

	void OnDisable() => Hide();

	void Hide()
	{
		if (view != null)
			Destroy(view.gameObject);
		view = null;
	}
}
