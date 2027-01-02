using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Buildings
{
	/// <summary>Cuts a wall into rectangles that leave its openings free.</summary>
	internal static class WallCuts
	{
		public static IEnumerable<Rect> Around(Vector2 size, IReadOnlyCollection<Rect> openings)
		{
			var edges = openings.SelectMany(opening => new[] { opening.yMin, opening.yMax }).Append(0).Append(size.y)
				.Select(edge => Mathf.Clamp(edge, 0, size.y)).Distinct().OrderBy(edge => edge).ToArray();
			for (int i = 1; i < edges.Length; i++)
				foreach (var piece in Strip(size.x, edges[i - 1], edges[i], openings))
					yield return piece;
		}

		static IEnumerable<Rect> Strip(float width, float bottom, float top, IEnumerable<Rect> openings)
		{
			float middle = (bottom + top) / 2;
			float left = 0;
			foreach (var opening in openings.Where(opening => opening.yMin < middle && opening.yMax > middle).OrderBy(opening => opening.xMin))
			{
				if (opening.xMin > left)
					yield return Rect.MinMaxRect(left, bottom, opening.xMin, top);
				left = Mathf.Max(left, opening.xMax);
			}
			if (left < width)
				yield return Rect.MinMaxRect(left, bottom, width, top);
		}
	}
}
