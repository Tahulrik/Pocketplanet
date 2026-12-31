using UnityEngine;

/// <summary>Where the camera looks inside a building: how far it is zoomed in and how far it is dragged, in screen pixels.</summary>
internal sealed class InteriorView
{
	internal const float MaxZoom = 3;
	static readonly Vector2 Slack = new(.12f, .2f);
	Vector2 offset;

	public float Zoom { get; private set; } = 1;

	public Rect Area(Rect frame, float pull)
	{
		var size = frame.size * (Zoom * (1f - .19f * pull));
		return new Rect(frame.center + offset - size / 2, size);
	}

	public void Move(Rect frame, Vector2 delta)
	{
		offset += delta;
		KeepInReach(frame);
	}

	public void ZoomTo(Rect frame, float zoom, Vector2 pivot)
	{
		zoom = Mathf.Clamp(zoom, 1, MaxZoom);
		var fromCentre = pivot - frame.center;
		offset = fromCentre - (fromCentre - offset) * (zoom / Zoom);
		Zoom = zoom;
		KeepInReach(frame);
	}

	public void KeepInReach(Rect frame)
	{
		var reach = Vector2.Scale(frame.size, Vector2.one * (Zoom - 1) / 2 + Slack);
		offset = new Vector2(Mathf.Clamp(offset.x, -reach.x, reach.x), Mathf.Clamp(offset.y, -reach.y, reach.y));
	}
}
