using System.Collections.Generic;
using UnityEngine;

/// <summary>Finds room for panels above their points by lifting those that would cover another one.</summary>
internal sealed class LabelStack
{
	const float Gap = 6f;
	readonly List<Rect> taken = new();

	public void Clear() => taken.Clear();

	/// <summary>Returns where the lower middle of the panel goes.</summary>
	public Vector2 Add(Vector2 point, Vector2 size)
	{
		var place = new Rect(point.x - size.x / 2f, point.y, size.x, size.y);
		for (int i = 0; i < taken.Count; i++)
			if (taken[i].Overlaps(place))
			{
				place.y = taken[i].yMax + Gap;
				i = -1;
			}
		taken.Add(place);
		return new Vector2(point.x, place.y);
	}
}
