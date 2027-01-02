using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    public enum SkiMove
    {
        Gliding,
        Riding,
        Skiing
    }

    // One lap around a mountain: from the lodge to the lift, up the left face, down the winding piste and back.
    // Positions are relative to the foot of the mountain's centre line, where the lodge stands.
    public sealed class SkiRun
    {
        const float LiftFoot = -0.34f;
        const float LiftHead = -0.08f;
        const int StepsPerLeg = 48;
        const int StepsDownhill = 160;
        const float TiltSpan = 0.1f;
        const float GlideSpeed = 0.4f;
        const float SkiSpeed = 0.75f;
        public const float LiftSpeed = 0.3f;

        readonly struct Waypoint
        {
            public readonly Vector2 Position;
            public readonly float Time;
            public readonly SkiMove Move;

            public Waypoint(Vector2 position, float time, SkiMove move)
            {
                Position = position;
                Time = time;
                Move = move;
            }
        }

        readonly List<Waypoint> path = new List<Waypoint>();
        readonly float width;
        readonly float height;

        public SkiRun(MountainFeature mountain, float planetRadius)
        {
            width = mountain.Range.Length;
            height = mountain.Height;
            Piste = new SkiPiste(width, height, planetRadius);
            Base = OnGround(LiftFoot);
            Top = new Vector2(LiftHead * width, height);

            path.Add(new Waypoint(Vector2.zero, 0f, SkiMove.Gliding));
            AddLeg(share => OnGround(LiftFoot * share), GlideSpeed, SkiMove.Gliding);
            SecondsToLift = Duration;
            AddLeg(share => Vector2.Lerp(Base, Top, share), LiftSpeed, SkiMove.Riding);
            AddLeg(share => Vector2.Lerp(Top, Piste.Start, share), GlideSpeed, SkiMove.Gliding);
            AddLeg(Piste.Line, SkiSpeed, SkiMove.Skiing, StepsDownhill);
            AddLeg(share => OnGround(Piste.End.x / width * (1f - share)), GlideSpeed, SkiMove.Gliding);
        }

        public SkiPiste Piste { get; }
        public Vector2 Base { get; }
        public Vector2 Top { get; }
        public float SecondsToLift { get; }
        public float Duration => path[path.Count - 1].Time;
        public float LiftLength => Vector2.Distance(Base, Top);

        public (Vector2 Position, bool FacingLeft, SkiMove Move) At(float seconds)
        {
            var next = 1;
            while (next < path.Count - 1 && path[next].Time < seconds)
                next++;
            var from = path[next - 1];
            var to = path[next];
            var share = Mathf.InverseLerp(from.Time, to.Time, seconds);
            return (Vector2.Lerp(from.Position, to.Position, share), to.Position.x < from.Position.x, to.Move);
        }

        // Degrees below the horizontal in the direction of travel.
        public float SteepnessAt(float seconds)
        {
            var step = At(seconds + TiltSpan).Position - At(seconds - TiltSpan).Position;
            return Mathf.Atan2(-step.y, Mathf.Abs(step.x)) * Mathf.Rad2Deg;
        }

        Vector2 OnGround(float share) => new Vector2(share * width, Piste.Ground(share * width));

        void AddLeg(System.Func<float, Vector2> shape, float speed, SkiMove move, int steps = StepsPerLeg)
        {
            for (int step = 1; step <= steps; step++)
            {
                var last = path[path.Count - 1];
                var position = shape(step / (float)steps);
                path.Add(new Waypoint(position, last.Time + Vector2.Distance(last.Position, position) / speed, move));
            }
        }
    }
}
