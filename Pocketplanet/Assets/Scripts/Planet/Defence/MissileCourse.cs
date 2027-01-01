using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>How a missile flies: straight up at first, then to where its target will be, around the planet when that is in the way.</summary>
    public sealed class MissileCourse
    {
        public const float Countdown = 2f;
        public const float Climb = .6f;
        public const float StartSpeed = 1f;
        public const float TopSpeed = 16f;
        public const float Acceleration = 10f;
        const float DegreesPerSecond = 240f;
        const float GroundClearance = 1.5f;
        const float LowestHit = 1.5f;
        const float SlowestPlanned = 5f;
        const float OutwardLean = .3f;
        const float LongestFlight = 10f;
        const int AimRounds = 4;

        readonly PlanetFrame frame;
        float flown;

        public Vector2 Position { get; private set; }
        public Vector2 Heading { get; private set; }
        public float Speed { get; private set; } = StartSpeed;
        public bool IsHoming => flown >= Climb;

        public MissileCourse(PlanetFrame frame, Vector2 start, Vector2 heading)
        {
            this.frame = frame;
            Position = start;
            Heading = heading.normalized;
        }

        public void Coast(float seconds)
        {
            Position += Heading * (Speed * seconds);
            Speed = Mathf.Min(TopSpeed, Speed + Acceleration * seconds);
            flown += seconds;
        }

        public void Chase(Vector2 target, Vector2 velocity, float seconds)
        {
            if (IsHoming)
                Heading = Vector3.RotateTowards(Heading, Bearing(Lead(target, velocity)), DegreesPerSecond * Mathf.Deg2Rad * seconds, 0f);
            Coast(seconds);
        }

        /// <summary>Whether a missile that starts its countdown now hits the target before that reaches the roofs.</summary>
        public static bool Reaches(PlanetFrame frame, Vector2 start, Vector2 heading, Vector2 target, Vector2 velocity, float reach, float step)
        {
            var course = new MissileCourse(frame, start, heading);
            target += velocity * Countdown;
            for (float time = 0f; time < LongestFlight && HeightOf(frame, target) > LowestHit; time += step)
            {
                course.Chase(target, velocity, step);
                target += velocity * step;
                if ((target - course.Position).sqrMagnitude <= reach * reach)
                    return true;
            }
            return false;
        }

        static float HeightOf(PlanetFrame frame, Vector2 point) => (point - frame.Center).magnitude - frame.Radius;

        // Each round takes the flight time to the last guess, which settles quickly because a missile is much faster than a meteor.
        Vector2 Lead(Vector2 target, Vector2 velocity)
        {
            var meeting = target;
            for (int round = 0; round < AimRounds; round++)
                meeting = target + velocity * ((meeting - Position).magnitude / Mathf.Max(Speed, SlowestPlanned));
            if (HeightOf(frame, meeting) >= LowestHit)
                return meeting;
            return frame.Center + (target - frame.Center).normalized * (frame.Radius + LowestHit);
        }

        Vector2 Bearing(Vector2 goal)
        {
            var fromCentre = Position - frame.Center;
            var way = goal - Position;
            float clear = frame.Radius + GroundClearance;
            float passed = Mathf.Clamp01(-Vector2.Dot(fromCentre, way) / Mathf.Max(way.sqrMagnitude, 1e-6f));
            if ((fromCentre + way * passed).magnitude >= clear - .001f)
                return way.normalized;

            // The goal is behind the horizon: follow the tangent on the side where it lies.
            float side = fromCentre.x * way.y - fromCentre.y * way.x >= 0f ? 1f : -1f;
            float distance = fromCentre.magnitude;
            float angle = distance > clear ? Mathf.Asin(clear / distance) : Mathf.PI / 2f + OutwardLean;
            return Quaternion.Euler(0f, 0f, -side * angle * Mathf.Rad2Deg) * -fromCentre.normalized;
        }
    }
}
