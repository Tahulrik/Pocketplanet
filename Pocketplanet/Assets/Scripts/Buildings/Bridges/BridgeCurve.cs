using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Bends a bridge around the planet. Places are measured along the rim from its middle, and up from the rim.</summary>
	internal readonly struct BridgeCurve
	{
		public BridgeCurve(float span, float radius)
		{
			Span = span;
			Radius = radius;
		}

		public static BridgeCurve Across(ArcRange sea) => new(sea.Length, sea.Circumference / (2f * Mathf.PI));

		public float Span { get; }
		public float Radius { get; }
		public float Half => Span / 2f;

		public Vector2 Bend(float along, float height)
		{
			float angle = along / Radius;
			return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * (Radius + height) + Vector2.down * Radius;
		}

		public Vector2 Straighten(Vector2 local)
		{
			var fromCentre = local + Vector2.up * Radius;
			return new Vector2(Mathf.Atan2(fromCentre.x, fromCentre.y) * Radius, fromCentre.magnitude - Radius);
		}

		/// <summary>The outline of a strip along the whole bridge.</summary>
		public Vector2[] Outline(float bottom, float top)
		{
			const int Steps = 12;
			var points = new Vector2[2 * (Steps + 1)];
			for (int i = 0; i <= Steps; i++)
			{
				float along = Span * i / Steps - Half;
				points[i] = Bend(along, top);
				points[points.Length - 1 - i] = Bend(along, bottom);
			}
			return points;
		}
	}
}
