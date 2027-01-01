using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The health of the selected building or person, as a bar along the inner edge of the menu.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class HealthArc : MaskableGraphic
{
	const float Reach = 6f;
	const float Width = 20f;
	const float Border = 4f;
	const float TickWidth = 3f;
	const float SharePerSecond = 1.5f;
	static readonly Color Track = new Color32(96, 108, 136, 255);

	ArchShape shape;
	float inner;
	float planetRadius;
	float share;
	GameObject target;

	public static HealthArc Create(Transform parent)
	{
		var arc = OverlayFactory.CreateRect(parent, "Health").gameObject.AddComponent<HealthArc>();
		arc.raycastTarget = false;
		return arc;
	}

	public void Follow(GameObject next, ArchShape menu)
	{
		shape = menu;
		if (next != target)
			share = HealthShare.Of(next) ?? 0f;
		target = next;
		transform.SetAsLastSibling();
		SetVerticesDirty();
	}

	public void Place(float opening, float ground)
	{
		float? health = HealthShare.Of(target);
		if (gameObject.activeSelf != health.HasValue)
			gameObject.SetActive(health.HasValue);
		if (health is not { } current)
			return;
		float moved = Mathf.MoveTowards(share, current, SharePerSecond * Time.unscaledDeltaTime);
		if (Mathf.Approximately(moved, share) && Mathf.Abs(inner - opening) < .1f && Mathf.Abs(planetRadius - ground) < .1f)
			return;
		share = moved;
		inner = opening;
		planetRadius = ground;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		mesh.Clear();
		if (inner <= Reach)
			return;
		float start = inner - Reach, end = start + Width;
		Ring(mesh, start, end, 0f, 1f, 0f, HudFrame.Ink);
		Ring(mesh, start + Border, end - Border, 0f, 1f, Border, Track);
		if (share > 0f)
			Ring(mesh, start + Border, end - Border, 0f, share, Border, NeedIcons.ColorOf(HealthShare.LevelOf(share)));
		for (int quarter = shape == ArchShape.Circle ? 0 : 1; quarter < 4; quarter++)
			Tick(mesh, start, end, quarter * .25f);
	}

	void Ring(VertexHelper mesh, float from, float to, float first, float last, float inset, Color32 tint) =>
		RingMesh.Add(mesh, rectTransform.rect.center, from, to,
			radius => (AngleAt(radius, first, inset), AngleAt(radius, last, inset)), tint, Mathf.CeilToInt(96f * (last - first)));

	void Tick(VertexHelper mesh, float from, float to, float at) =>
		RingMesh.Add(mesh, rectTransform.rect.center, from, to, radius =>
		{
			float middle = AngleAt(radius, at, Border), half = TickWidth * .5f / radius;
			return (middle - half, middle + half);
		}, HudFrame.Ink, 1);

	// It fills from left to right, and all the way round from the top.
	float AngleAt(float radius, float fraction, float inset)
	{
		if (shape == ArchShape.Circle)
			return fraction * 2f * Mathf.PI;
		var (left, right) = ArchSector.Whole(shape).Angles(radius, inset, planetRadius);
		return shape == ArchShape.Hanging ? Mathf.Lerp(right, left, fraction) : Mathf.Lerp(left, right, fraction);
	}
}
