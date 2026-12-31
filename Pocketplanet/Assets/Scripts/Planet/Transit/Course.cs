using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>The way a ship or plane takes between two places. Positions are relative to the planet's middle.</summary>
    public sealed class Course
    {
        readonly IReadOnlyList<Vector2> points;
        readonly float[] lengths;

        public Course(IReadOnlyList<Vector2> points)
        {
            this.points = points;
            lengths = new float[points.Count];
            for (int i = 1; i < points.Count; i++)
                lengths[i] = lengths[i - 1] + Vector2.Distance(points[i - 1], points[i]);
        }

        public float Length => lengths[lengths.Length - 1];

        /// <summary>There and back is one round of twice the length, so both halves lie on the same course.</summary>
        public float Fold(float round) => round <= Length ? round : 2f * Length - round;

        public Vector2 At(float travelled)
        {
            var next = Next(travelled);
            return Vector2.Lerp(points[next - 1], points[next], Mathf.InverseLerp(lengths[next - 1], lengths[next], travelled));
        }

        public Vector2 DirectionAt(float travelled)
        {
            var next = Next(travelled);
            return (points[next] - points[next - 1]).normalized;
        }

        int Next(float travelled)
        {
            var next = 1;
            while (next < points.Count - 1 && lengths[next] < travelled)
                next++;
            return next;
        }
    }
}
