using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Lets the player choose where a building goes: its shadow stays in the middle of the view while the planet is dragged under it.</summary>
internal sealed class MoveSpotPicker : MonoBehaviour
{
	static MoveSpotPicker active;

	Building building;
	MoveSearch search;
	BuildingShadow shadow;
	FacadePose pose;
	HudTooltip refusal;
	MoveBar bar;
	EffectPreview effects;

	public static bool IsOpen => active != null;

	public static void Open(Building building)
	{
		Close();
		if (building == null || !building.CanMove)
			return;
		var selector = FindAnyObjectByType<WorldTapSelector>();
		if (selector != null)
			selector.Selection.Clear();
		active = new GameObject("Choose a new place").AddComponent<MoveSpotPicker>();
		active.Choose(building);
	}

	public static void Close()
	{
		if (active == null)
			return;
		Destroy(active.gameObject);
		active = null;
	}

	void Choose(Building chosen)
	{
		building = chosen;
		search = new MoveSearch(chosen, PlanetHost.Active.Planet);
		shadow = new BuildingShadow();
		pose = FacadePose.Of(chosen.gameObject, chosen.Facade);
		refusal = new HudTooltip(transform);
		bar = new MoveBar(transform, SelectionNameplate.BuildingName(chosen), MoveRules.SecondsFor(chosen), Close, Confirm);
		LayerPicker.Open(gameObject, () => search.Plot.IsValid && search.Plot.Range.Length > 0f ? search.Plot.Row : null);
		effects = EffectPreview.Open(chosen);
	}

	void LateUpdate()
	{
		if (building == null || !building.CanMove || CityInterior.IsOpen || ObjectSpawner.Active != null || CancelInput.TryUse())
		{
			Close();
			return;
		}
		if (Camera.main == null || CameraRig.Controller == null)
			return;
		search.Look(MiddleOfView, BuildRowSelection.ActiveRow, Time.unscaledTime);
		ShowShadow();
		effects.Show(search.Plot.Range.Center, search.Objection == PlacementReason.None);
		bar.Show(search.Objection == PlacementReason.None && GameHandler.Instance.gamePoints >= MoveRules.Price);
	}

	static float MiddleOfView => Reach.Frame.ToCoord(Reach.Frame.Center + (Vector2)CameraRig.Controller.transform.up * Reach.Frame.Radius).Arc;

	void ShowShadow()
	{
		var plot = search.Plot;
		bool fits = search.Objection == PlacementReason.None;
		SurfaceRow? row = building.TryGetComponent<IStandsAcrossLayers>(out _) ? null : plot.Row;
		shadow.Show(Reach.Frame.ToWorld(new PlanetCoord(plot.Range.Center, 0f)), row, building.LookAt(plot), pose, fits);
		if (fits)
			refusal.Hide();
		else
			refusal.Show(search.IsAtHome ? "It stands here now" : PlacementShadow.WhyNot(search.Objection), "",
				Camera.main.WorldToScreenPoint(shadow.Top));
	}

	void Confirm()
	{
		if (building != null && building.TryMove(search.Plot, GameHandler.Instance))
			Close();
		else
			CityAudio.Current?.Feedback(CityCue.Reject);
	}

	void OnDestroy()
	{
		if (active == this)
			active = null;
		shadow?.Destroy();
		refusal?.Destroy();
		if (effects != null)
			Destroy(effects.gameObject);
	}
}
