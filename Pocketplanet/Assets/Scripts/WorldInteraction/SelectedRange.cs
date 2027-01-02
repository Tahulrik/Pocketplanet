using Buildings;
using Citizens;
using PocketPlanet.Planet;
using System;
using UnityEngine;

/// <summary>Shows how far the selected building reaches, and what an upgrade would add while the player is asked about it.</summary>
[RequireComponent(typeof(WorldTapSelector))]
public sealed class SelectedRange : MonoBehaviour
{
	static SelectedRange active;

	WorldTapSelector selector;
	RangeBand band;
	GameObject growing;
	Func<float, ArcRange?> grownReach;

	void Awake()
	{
		active = this;
		selector = GetComponent<WorldTapSelector>();
	}

	/// <summary>Shows how far a building would reach from its place. Nothing for none.</summary>
	internal static void Preview(Component building, Func<float, ArcRange?> reach)
	{
		if (active == null)
			return;
		active.growing = building != null ? building.gameObject : null;
		active.grownReach = reach;
	}

	void LateUpdate()
	{
		var target = selector.Selection.Current;
		if (!CanShow || target == null || !target.TryGetComponent<IHasRange>(out var building))
		{
			Hide();
			return;
		}
		if (band == null)
			band = RangeBand.Create();
		float arc = Reach.Frame.ToCoord(Buried.PositionOf(target)).Arc;
		var current = building.ReachedFrom(arc);
		band.Show(Reach.Frame, current, (target == growing ? grownReach(arc) : null) ?? current);
	}

	static bool CanShow => Reach.Land != null && !CityInterior.IsOpen && !MoveSpotPicker.IsOpen && !PlacePicker.IsOpen && ObjectSpawner.Active == null && CameraRig.IsInCityView();

	void OnDisable() => Hide();

	void Hide()
	{
		if (band != null)
			Destroy(band.gameObject);
		band = null;
	}
}
