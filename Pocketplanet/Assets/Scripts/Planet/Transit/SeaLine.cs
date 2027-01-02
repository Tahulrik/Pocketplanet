using System;
using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Pulls a course from block to block tight, like a string around the coasts, and rounds its corners.</summary>
    internal sealed class SeaLine
    {
        const float SampleSpacing = 0.05f;
        const float Clearance = 0.12f;

        readonly Func<Vector2, bool> isWater;
        readonly float cornerCut;

        public SeaLine(Func<Vector2, bool> isWater, float blockSize)
        {
            this.isWater = isWater;
            // A corner lies in the middle of a block, so a cut this long stays inside it.
            cornerCut = blockSize / 2f;
        }

        public List<Vector2> Shorten(List<Vector2> course) => Round(Tighten(course));

        List<Vector2> Tighten(List<Vector2> course)
        {
            var tight = new List<Vector2> { course[0] };
            for (int at = 0; at < course.Count - 1;)
            {
                var next = course.Count - 1;
                while (next > at + 1 && !IsClear(course[at], course[next]))
                    next--;
                tight.Add(course[next]);
                at = next;
            }
            return tight;
        }

        bool IsClear(Vector2 from, Vector2 to)
        {
            var way = to - from;
            var aside = Vector2.Perpendicular(way).normalized * Clearance;
            var steps = Mathf.CeilToInt(way.magnitude / SampleSpacing);
            for (int step = 0; step <= steps; step++)
            {
                var place = from + way * step / Mathf.Max(1, steps);
                if (!isWater(place + aside) || !isWater(place - aside))
                    return false;
            }
            return true;
        }

        List<Vector2> Round(List<Vector2> course)
        {
            var round = new List<Vector2> { course[0] };
            for (int i = 1; i < course.Count - 1; i++)
            {
                round.Add(Towards(course[i], course[i - 1]));
                round.Add(Towards(course[i], course[i + 1]));
            }
            round.Add(course[course.Count - 1]);
            return round;
        }

        Vector2 Towards(Vector2 corner, Vector2 neighbour) =>
            Vector2.MoveTowards(corner, neighbour, Mathf.Min(cornerCut, Vector2.Distance(corner, neighbour) / 2f));
    }
}
