using UnityEngine;

namespace PocketPlanet.Planet
{
    // Surface stands on the planet, Hanging opens towards its centre, Circle goes all the way round.
    public enum ArchShape { Surface, Hanging, Circle }

    public readonly struct ArchSector
    {
        public static ArchSector Surface => Whole(ArchShape.Surface);
        public static ArchSector Hanging => Whole(ArchShape.Hanging);
        public static ArchSector Circle => Whole(ArchShape.Circle);
        public static ArchSector Whole(ArchShape shape) => new ArchSector(-1f, 1f, shape);

        public ArchShape Shape { get; }
        public bool Circular => Shape == ArchShape.Circle;
        public float Start { get; }
        public float End { get; }
        public float Middle => (Start + End) * 0.5f;

        ArchSector(float start, float end, ArchShape shape)
        {
            Start = start;
            End = end;
            Shape = shape;
        }

        // A hanging menu is upside down, so it counts backwards to read from left to right.
        public ArchSector Slice(int index, int count)
        {
            if (Shape == ArchShape.Hanging)
                index = count - 1 - index;
            return new ArchSector(Mathf.Lerp(Start, End, (float)index / count),
                Mathf.Lerp(Start, End, (index + 1f) / count), Shape);
        }

        // Text hangs down to the outer edge of an upside down menu, so the mark there moves towards the nearest end.
        public float MarkFraction => Shape != ArchShape.Hanging ? 0.5f : Middle <= 0f ? 0.2f : 0.8f;

        public ArchSector Submenu(int count)
        {
            float halfWidth = Mathf.Min(1f, (Circular ? 0.055f : 0.11f) * count);
            float center = Circular ? Middle : Mathf.Clamp(Middle, halfWidth - 1f, 1f - halfWidth);
            return new ArchSector(center - halfWidth, center + halfWidth, Shape);
        }

        public float HalfSpan => Circular ? Mathf.PI : Mathf.PI * 0.5f;
        public bool LeftFoot => !Circular && Start == -1f;
        public bool RightFoot => !Circular && End == 1f;

        // The surface drops below the horizontal diameter at the two ends of the semicircle.
        public static float Ground(float x, float planetRadius) =>
            Mathf.Sqrt(Mathf.Max(0f, planetRadius * planetRadius - x * x)) - planetRadius;

        // Where a circle around a point on the ground meets that ground, seen from the way down.
        static float GroundAngle(float radius, float planetRadius) => Mathf.Acos(Mathf.Clamp01(radius / (2f * planetRadius)));

        public (float start, float end) Angles(float radius, float inset, float planetRadius)
        {
            if (Shape == ArchShape.Hanging)
            {
                float gap = inset / radius;
                float limit = GroundAngle(radius, planetRadius);
                return (Mathf.Max(Start * HalfSpan, -limit) + gap, Mathf.Min(End * HalfSpan, limit) - gap);
            }
            return (Start * HalfSpan + (LeftFoot ? 0f : inset / radius),
                End * HalfSpan - (RightFoot ? 0f : inset / radius));
        }

        public Vector2 Point(float radius, float fraction)
        {
            float angle = Mathf.Lerp(Start, End, fraction) * HalfSpan;
            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
        }

        public bool Contains(Vector2 position, float inner, float outer, float planetRadius)
        {
            if (Shape == ArchShape.Surface && position.y < 0f)
            {
                float x = Mathf.Abs(position.x);
                return (position.x < 0f ? LeftFoot : RightFoot) && x >= inner && x <= outer
                    && position.y >= Ground(x, planetRadius);
            }
            float radius = position.magnitude;
            if (radius < inner || radius > outer)
                return false;
            float angle = Mathf.Atan2(position.x, position.y);
            if (Shape == ArchShape.Hanging && Mathf.Abs(angle) > GroundAngle(radius, planetRadius))
                return false;
            float fraction = angle / HalfSpan;
            if (Circular)
                fraction -= 2f * Mathf.Round((fraction - Middle) * 0.5f);
            return fraction >= Start && fraction <= End;
        }
    }
}
