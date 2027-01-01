using System.Collections.Generic;
using UnityEngine;

/// <summary>Puts neighbours with the same label together, so that a crowded street stays readable.</summary>
internal sealed class LabelGroups
{
	const float Widest = 300f;

	internal sealed class Group
	{
		public string Text;
		public readonly List<Vector2> Points = new();

		public Vector2 Top
		{
			get
			{
				float highest = float.MinValue, sum = 0f;
				foreach (var point in Points)
				{
					sum += point.x;
					highest = Mathf.Max(highest, point.y);
				}
				return new Vector2(sum / Points.Count, highest);
			}
		}
	}

	readonly List<(string text, Vector2 point)> marks = new();

	public List<Group> All { get; } = new();

	public void Clear()
	{
		marks.Clear();
		All.Clear();
	}

	public void Add(string text, Vector2 point) => marks.Add((text, point));

	public void Form()
	{
		marks.Sort((a, b) => a.point.x.CompareTo(b.point.x));
		foreach (var (text, point) in marks)
		{
			var group = All.FindLast(one => one.Text == text);
			if (group == null || point.x - group.Points[0].x > Widest)
				All.Add(group = new Group { Text = text });
			group.Points.Add(point);
		}
	}
}
