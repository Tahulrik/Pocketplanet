using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Draws a piece of a ring. Its two ends may lie at another angle for each radius, so that they can follow the ground.</summary>
static class RingMesh
{
	public static void Add(VertexHelper mesh, Vector2 center, float inner, float outer,
		Func<float, (float start, float end)> anglesAt, Color32 tint, int steps, int rows = 1)
	{
		for (int row = 0; row <= rows; row++)
		{
			float radius = Mathf.Lerp(inner, outer, (float)row / rows);
			var angles = anglesAt(radius);
			for (int i = 0; i <= steps; i++)
			{
				float angle = Mathf.Lerp(angles.start, angles.end, (float)i / steps);
				int index = mesh.currentVertCount;
				mesh.AddVert(center + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius, tint, Vector2.zero);
				if (i == 0 || row == 0)
					continue;
				int previous = index - steps - 1;
				mesh.AddTriangle(previous - 1, index - 1, index);
				mesh.AddTriangle(previous - 1, index, previous);
			}
		}
	}
}
