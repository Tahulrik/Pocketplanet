using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class ArchGraphic : MaskableGraphic, ICanvasRaycastFilter
{
	static readonly Color Ink = new Color32(25, 36, 66, 255);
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
		Vector2 origin = rectTransform.rect.center;
		for (int row = 0; row < 2; row++)
		{
			float radius = row == 0 ? start : end;
			var angles = sector.Angles(radius, inset, planetRadius);
			for (int i = 0; i <= steps; i++)
			{
				float angle = Mathf.Lerp(angles.start, angles.end, (float)i / steps);
				Vector2 point = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
				int index = mesh.currentVertCount;
				mesh.AddVert(point + origin, tint, Vector2.zero);
				if (i == 0 || row == 0)
					continue;
				int previous = index - steps - 1;
				mesh.AddTriangle(previous - 1, index - 1, index);
				mesh.AddTriangle(previous - 1, index, previous);
			}
		}
		if (sector.Shape != ArchShape.Surface)
			return;
		if (sector.LeftFoot)
			Foot(mesh, -end, -start, inset, tint, origin);
		if (sector.RightFoot)
			Foot(mesh, start, end, inset, tint, origin);
	}

	void Foot(VertexHelper mesh, float left, float right, float inset, Color32 tint, Vector2 origin)
	{
		const int steps = 6;
		for (int i = 0; i <= steps; i++)
		{
			float x = Mathf.Lerp(left, right, (float)i / steps);
			float y = Mathf.Min(0f, ArchSector.Ground(x, planetRadius) + inset);
			int index = mesh.currentVertCount;
			mesh.AddVert(new Vector2(x, 0f) + origin, tint, Vector2.zero);
			mesh.AddVert(new Vector2(x, y) + origin, tint, Vector2.zero);
			if (i == 0)
				continue;
			mesh.AddTriangle(index - 2, index, index + 1);
			mesh.AddTriangle(index - 2, index + 1, index - 1);
		}
	}
}
