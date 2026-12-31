using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>A station's range, on the ground around it and on a small picture of the whole planet.</summary>
public sealed class RangeView : MonoBehaviour
{
	RangeBand band;
	RangeDial dial;

	public static RangeView Create()
	{
		var view = new GameObject("Range view").AddComponent<RangeView>();
		view.band = RangeBand.Create();
		view.band.transform.SetParent(view.transform, false);
		view.dial = RangeDial.Create(view.transform);
		return view;
	}

	public void Show(float arc, float range, float grownRange)
	{
		var current = Reach.Land.Within(arc, range);
		var grown = Reach.Land.Within(arc, grownRange);
		band.Show(Reach.Frame, current, grown);
		dial.Show(Reach.Land, arc, current, grown);
	}
}
