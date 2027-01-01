using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>A building's range, on the ground around it and on a small picture of the whole planet.</summary>
public sealed class RangeView : MonoBehaviour
{
	const float ZoomTolerance = .01f;

	RangeBand band;
	RangeDial dial;
	float shownArc = float.NaN;
	float shownZoom;

	public static RangeView Create()
	{
		var view = new GameObject("Range view").AddComponent<RangeView>();
		view.band = RangeBand.Create();
		view.band.transform.SetParent(view.transform, false);
		view.dial = RangeDial.Create(view.transform);
		return view;
	}

	public void Show(float arc, ArcRange current) => Show(arc, current, current);

	public void Show(float arc, ArcRange current, ArcRange grown)
	{
		float zoom = Camera.main != null ? Camera.main.orthographicSize : shownZoom;
		bool isSameRange = shownArc == arc && band.Current.Equals(current) && band.Grown.Equals(grown);
		if (isSameRange && Mathf.Abs(zoom - shownZoom) <= shownZoom * ZoomTolerance)
			return;
		shownArc = arc;
		shownZoom = zoom;
		band.Show(Reach.Frame, current, grown, zoom);
		if (!isSameRange)
			dial.Show(Reach.Land, arc, current, grown);
	}
}
