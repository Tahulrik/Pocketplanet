using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class ArchGraphic : MaskableGraphic, ICanvasRaycastFilter
{
	static readonly Color Ink = HudFrame.Ink;
	ArchSector sector;
	float inner;
	float outer;
	float planetRadius;

	public bool Fit(ArchSector slice, float innerRadius, float outerRadius, float radius)
	{
		bool sameGround = (!slice.LeftFoot && !slice.RightFoot) || Mathf.Abs(planetRadius - radius) < 0.1f;
		if (sameGround && Mathf.Abs(outer - outerRadius) < 0.1f
			&& Mathf.Abs(inner - innerRadius) < 0.1f)
			return false;
		sector = slice;
		inner = innerRadius;
		outer = outerRadius;
		rectTransform.sizeDelta = Vector2.one * (outer * 2f);
		planetRadius = radius;
		Vector2 center = sector.Point((inner + outer) * 0.5f, 0.5f);
		rectTransform.pivot = Vector2.one * 0.5f + center / rectTransform.sizeDelta;
		rectTransform.anchoredPosition = center;
		SetVerticesDirty();
		return true;
	}

	public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) =>
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out var local)
		&& sector.Contains(local - rectTransform.rect.center, inner, outer, planetRadius);

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		mesh.Clear();
		if (outer <= 0f)
			return;
		Fill(mesh, inner, outer, 0f, Ink);
		Fill(mesh, inner + 4f, outer - 4f, 3f, color * new Color(0.82f, 0.76f, 0.7f));
		Fill(mesh, inner + 11f, outer - 4f, 3f, color);
	}

	void Fill(VertexHelper mesh, float start, float end, float inset, Color32 tint)
	{
		int steps = Mathf.CeilToInt((sector.End - sector.Start) * (sector.Circular ? 96f : 48f));
		bool onGround = sector.LeftFoot || sector.RightFoot;
		RingMesh.Add(mesh, rectTransform.rect.center, start, end,
			radius => sector.Angles(radius, inset, planetRadius), tint, steps, onGround ? 6 : 1);
	}
}
