using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    public enum BeachMove
    {
        Walking,
        Lying,
        Swimming
    }

    // One outing: from the resort to a sun chair, a rest, a swim or a stroll to the edge, and back.
    public sealed class BeachDay
    {
        const float WalkSpeed = 0.4f;
        const float SwimSpeed = 0.16f;
        const float RestSeconds = 9f;

        readonly struct Stop
        {
            public readonly float X;
            public readonly float Time;
            public readonly BeachMove Move;

            public Stop(float x, float time, BeachMove move)
            {
                X = x;
                Time = time;
                Move = move;
            }
        }

        readonly List<Stop> stops = new List<Stop> { new Stop(0f, 0f, BeachMove.Walking) };
        readonly BeachShape beach;

        public BeachDay(BeachShape beach, float seat)
        {
            this.beach = beach;
            Go(seat, WalkSpeed, BeachMove.Walking);
            stops.Add(new Stop(seat, Duration + RestSeconds, BeachMove.Lying));
            Go(beach.Waterline, WalkSpeed, BeachMove.Walking);
            if (beach.SwimLength > 0f)
            {
                Go(beach.Waterline + beach.SeaSide * beach.SwimLength, SwimSpeed, BeachMove.Swimming);
                Go(beach.Waterline, SwimSpeed, BeachMove.Swimming);
            }
            Go(0f, WalkSpeed, BeachMove.Walking);
        }

        public float Duration => stops[stops.Count - 1].Time;

        public (Vector2 Position, bool FacingLeft, BeachMove Move) At(float seconds)
        {
            var next = 1;
            while (next < stops.Count - 1 && stops[next].Time < seconds)
                next++;
            var from = stops[next - 1];
            var to = stops[next];
            var x = Mathf.Lerp(from.X, to.X, Mathf.InverseLerp(from.Time, to.Time, seconds));
            return (beach.OnSand(x), to.X < from.X, to.Move);
        }

        void Go(float x, float speed, BeachMove move)
        {
            var last = stops[stops.Count - 1];
            stops.Add(new Stop(x, last.Time + Mathf.Abs(x - last.X) / speed, move));
        }
    }
}
