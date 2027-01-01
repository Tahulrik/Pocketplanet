using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Zooms out while a building looks for a place, and shows its range and what it would change there.</summary>
internal sealed class EffectPreview : MonoBehaviour
{
	const float Recheck = .25f;
	const float RecheckWhileMoving = .08f;

	Component building;
	EffectSurvey survey;
	EffectView effects;
	RangeBand range;
	float shownArc = float.NaN;
	float checkedAt = float.NegativeInfinity;

	public static bool HasAny(Component building) => building is Building or IHasRange;

	/// <summary>The building may be a prefab.</summary>
	public static EffectPreview Open(Component building)
	{
		var preview = new GameObject("Effect preview").AddComponent<EffectPreview>();
		preview.building = building;
		preview.survey = new EffectSurvey(building);
		preview.effects = EffectView.Create(BuildingIcons.Of(building.gameObject));
		preview.effects.transform.SetParent(preview.transform, false);
		if (building is IHasRange)
		{
			preview.range = RangeBand.Create();
			preview.range.transform.SetParent(preview.transform, false);
		}
		if (CameraRig.Controller != null)
			CameraRig.Controller.OpenOverview(WidestReach(building), building is BuriedBuilding);
		return preview;
	}

	// The same everywhere, so that the view keeps still while the building passes a shore.
	static float WidestReach(Component building)
	{
		float widest = building is Building ? WealthRules.Range : 0f;
		if (building is not IHasRange ranged)
			return widest;
		float circumference = Reach.Frame.Circumference;
		for (float arc = 0f; arc < circumference; arc++)
		{
			float length = ranged.ReachedFrom(arc).Length;
			if (length < circumference)
				widest = Mathf.Max(widest, length / 2f);
		}
		return widest;
	}

	/// <summary>It changes nothing where it can't stand.</summary>
	public void Show(float arc, bool fits)
	{
		gameObject.SetActive(true);
		if (range != null)
			range.Show(Reach.Frame, ((IHasRange)building).ReachedFrom(arc));
		effects.gameObject.SetActive(fits);
		effects.OwnArc = arc;
		if (!fits || Time.unscaledTime < checkedAt + (arc == shownArc ? Recheck : RecheckWhileMoving))
			return;
		shownArc = arc;
		checkedAt = Time.unscaledTime;
		survey.Look(arc);
		effects.Show(survey);
	}

	public void Hide() => gameObject.SetActive(false);

	void OnDestroy()
	{
		if (CameraRig.Controller != null)
			CameraRig.Controller.CloseOverview();
	}
}
