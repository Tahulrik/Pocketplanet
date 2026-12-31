using Citizens;
using UnityEngine;

/// <summary>Shows how far a station would serve from the place where its card would land.</summary>
public sealed class RangePreview : MonoBehaviour
{
	ObjectSpawner spawner;
	EmergencyStation station;
	RangeView view;
	Vector2 shownAt;

	public static void Attach(ObjectSpawner spawner, GameObject prefab)
	{
		if (!prefab.TryGetComponent<EmergencyStation>(out var station))
			return;
		var preview = spawner.gameObject.AddComponent<RangePreview>();
		preview.spawner = spawner;
		preview.station = station;
	}

	void LateUpdate()
	{
		var spot = spawner.Spot;
		bool visible = spot.Width > 0f && spawner.OverWorld && Reach.Land != null;
		if (view != null)
			view.gameObject.SetActive(visible);
		if (!visible || view != null && shownAt == spot.Position)
			return;
		if (view == null)
			view = RangeView.Create();
		shownAt = spot.Position;
		view.Show(Reach.Frame.ToCoord(shownAt).Arc, station.ServiceRange, station.ServiceRange);
	}

	void OnDestroy()
	{
		if (view != null)
			Destroy(view.gameObject);
	}
}
