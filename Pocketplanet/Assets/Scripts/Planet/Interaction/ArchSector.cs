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

        // Where a circle around a point on the ground meets that ground, seen from the way down.
        static float GroundAngle(float radius, float planetRadius) => Mathf.Acos(Mathf.Clamp01(radius / (2f * planetRadius)));

        // The menu stays one circle and ends where it meets the ground, however small the planet is on screen.
        float Limit(float radius, float planetRadius) => Shape == ArchShape.Hanging
            ? GroundAngle(radius, planetRadius) : Mathf.PI - GroundAngle(radius, planetRadius);

        public (float start, float end) Angles(float radius, float inset, float planetRadius)
        {
            float gap = inset / radius;
            if (Circular)
                return (Start * HalfSpan + gap, End * HalfSpan - gap);
            float limit = Limit(radius, planetRadius);
            return ((LeftFoot ? -limit : Mathf.Max(Start * HalfSpan, -limit)) + gap,
                (RightFoot ? limit : Mathf.Min(End * HalfSpan, limit)) - gap);
        }

        public Vector2 Point(float radius, float fraction)
        {
            float angle = Mathf.Lerp(Start, End, fraction) * HalfSpan;
            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
        }

        public bool Contains(Vector2 position, float inner, float outer, float planetRadius)
        {
            float radius = position.magnitude;
            if (radius < inner || radius > outer)
                return false;
            float angle = Mathf.Atan2(position.x, position.y);
            float fraction = angle / HalfSpan;
            if (!Circular)
                return Mathf.Abs(angle) <= Limit(radius, planetRadius)
                    && (LeftFoot || fraction >= Start) && (RightFoot || fraction <= End);
            fraction -= 2f * Mathf.Round((fraction - Middle) * 0.5f);
            return fraction >= Start && fraction <= End;
        }
    }
}
