using Buildings;
using Citizens;
using UnityEngine;

/// <summary>Shows how far a building would reach from the place where its card would land.</summary>
public sealed class RangePreview : MonoBehaviour
{
	ObjectSpawner spawner;
	IHasRange building;
	RangeView view;

	public static void Attach(ObjectSpawner spawner, GameObject prefab)
	{
		if (!prefab.TryGetComponent<IHasRange>(out var building))
			return;
		var preview = spawner.gameObject.AddComponent<RangePreview>();
		preview.spawner = spawner;
		preview.building = building;
	}

	void LateUpdate()
	{
		var spot = spawner.Spot;
		bool visible = spot.Width > 0f && spawner.OverWorld && Reach.Land != null;
		if (view != null)
			view.gameObject.SetActive(visible);
		if (!visible)
			return;
		if (view == null)
			view = RangeView.Create();
		float arc = Reach.Frame.ToCoord(spot.Position).Arc;
		view.Show(arc, building.ReachedFrom(arc));
	}

	void OnDestroy()
	{
		if (view != null)
			Destroy(view.gameObject);
	}
}
