using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>What the player looked at before picking a building: zooms out to the nearest ones, and comes back to it.</summary>
internal sealed class PickerView
{
	const int InView = 4;
	const float Spare = 1.5f;
	readonly SurfaceRow? layer = BuildRowSelection.ActiveRow;

	public void Open(IReadOnlyList<Building> places)
	{
		var camera = CameraRig.Controller;
		float middle = ArcAt((Vector2)camera.transform.up);
		if (places.Count == 0)
			return;
		var distances = Distances(places, middle);
		float widest = camera.WidestSelectionOrtho * camera.MainCam.aspect;
		if (distances[0].distance <= widest)
		{
			camera.OpenOverview(distances[Mathf.Min(InView, distances.Count) - 1].distance + Spare, keepHeight: false);
			return;
		}
		float nearest = distances[0].arc;
		distances = Distances(places, nearest);
		camera.OpenOverview(distances[Mathf.Min(InView, distances.Count) - 1].distance + Spare, keepHeight: false, around: nearest);
	}

	static List<(float distance, float arc)> Distances(IReadOnlyList<Building> places, float from)
	{
		var distances = new List<(float distance, float arc)>();
		foreach (var place in places)
		{
			float arc = Reach.ArcOf(place);
			float way = Mathf.Abs(Mathf.DeltaAngle(from / Reach.Frame.Circumference * 360f, arc / Reach.Frame.Circumference * 360f));
			distances.Add((way / 360f * Reach.Frame.Circumference, arc));
		}
		distances.Sort((a, b) => a.distance.CompareTo(b.distance));
		return distances;
	}

	static float ArcAt(Vector2 direction) => Reach.Frame.ToCoord(Reach.Frame.Center + direction * Reach.Frame.Radius).Arc;

	public void Close()
	{
		if (layer is { } row)
			BuildRowSelection.Active?.Select(row);
		if (CameraRig.Controller != null)
			CameraRig.Controller.CloseOverview();
	}

	public bool IsBack => CameraRig.Controller == null || CameraRig.Controller.CurrentCameraState != CameraState.MovingTo;
}
