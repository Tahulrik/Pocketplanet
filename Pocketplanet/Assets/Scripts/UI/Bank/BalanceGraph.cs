using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class BalanceGraph : MaskableGraphic
{
	IReadOnlyList<decimal> values;
	decimal bottom;
	decimal range;

	public void Plot(IReadOnlyList<decimal> history, Color tint, Text high, Text low, Func<decimal, string> format)
	{
		values = history;
		decimal min = history[0], max = min;
		for (int i = 1; i < history.Count; i++)
		{
			min = Math.Min(min, history[i]);
			max = Math.Max(max, history[i]);
		}
		range = Math.Max(max - min, 1);
		bottom = (max + min - range) / 2;
		high.text = format(bottom + range);
		low.text = format(bottom);
		color = tint;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper mesh)
	{
		mesh.Clear();
		if (values == null || values.Count == 0)
			return;
		var area = rectTransform.rect;
		var fill = new Color(color.r, color.g, color.b, .22f);
		Vector2 previous = Point(0);
		for (int i = 1; i < values.Count; i++)
		{
			var next = Point(i);
			Quad(previous, next, new Vector2(next.x, area.yMin), new Vector2(previous.x, area.yMin), fill);
			var normal = Vector2.Perpendicular(next - previous).normalized * 4;
			Quad(previous + normal, next + normal, next - normal, previous - normal, color);
			Dot(previous, 4);
			previous = next;
		}
		Dot(previous, 13);
		Dot(previous, 6, Color.white);

		Vector2 Point(int i) => new Vector2(
			Mathf.Lerp(area.xMin, area.xMax, values.Count == 1 ? 1 : (float)i / (values.Count - 1)),
			Mathf.Lerp(area.yMin, area.yMax, (float)((values[i] - bottom) / range)));

		void Dot(Vector2 centre, float radius, Color? tint = null)
		{
			int index = mesh.currentVertCount;
			Color32 shade = tint ?? color;
			mesh.AddVert(centre, shade, Vector2.zero);
			for (int j = 0; j <= 12; j++)
			{
				float angle = j * Mathf.PI / 6;
				mesh.AddVert(centre + radius * new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)), shade, Vector2.zero);
				if (j > 0)
					mesh.AddTriangle(index, index + j + 1, index + j);
			}
		}

		void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 shade)
		{
			int index = mesh.currentVertCount;
			mesh.AddVert(a, shade, Vector2.zero);
			mesh.AddVert(b, shade, Vector2.zero);
			mesh.AddVert(c, shade, Vector2.zero);
			mesh.AddVert(d, shade, Vector2.zero);
			mesh.AddTriangle(index, index + 1, index + 2);
			mesh.AddTriangle(index, index + 2, index + 3);
		}
	}
}
