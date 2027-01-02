using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    public enum CritterPose { Stand, StepOne, StepTwo, HeadDown, WingsUp, WingsDown }

    // One animal: it arrives, strolls and rests on ground that suits it, and leaves again.
    // Walkers come and go behind the curve of the planet, or just fade on the pavement. Birds use the sky.
    public sealed class Critter
    {
        enum Doing { Resting, Strolling, Flying }

        const float Ceiling = 3f;
        const float FadeBelowCeiling = 0.9f;
        const float FlightSpeed = 1.3f;
        const float FlapsPerSecond = 5f;
        const float BurrowDepth = 0.2f;
        const float BurrowSeconds = 0.7f;
        const float LeavingHaste = 1.7f;
        const float FarewellSeconds = 1.6f;
        const float FlightChance = 0.18f;
        const int FlightTries = 6;

        readonly ICritterGround ground;
        readonly System.Random random;
        readonly CritterChick[] young;
        Doing doing;
        bool leaving;
        bool headDown;
        float shown;
        float left;
        float travelled;
        float flightFrom, flightLength, flightSeconds, flown, takeoff, landing, arch;

        public Critter(CritterKind kind, SurfaceRow? row, float arc, ICritterGround ground, System.Random random)
        {
            Kind = kind;
            Row = row;
            Arc = arc;
            this.ground = ground;
            this.random = random;
            Heading = random.Next(2) == 0 ? 1 : -1;
            young = new CritterChick[kind.Young];
            for (int i = 0; i < young.Length; i++)
                young[i] = new CritterChick(this, i + 1, ground.Circumference);
            if (kind.Flies)
                FlyIn();
            else
                Rest();
        }

        public CritterKind Kind { get; }
        /// <summary>None for those on the pavement, in front of all layers.</summary>
        public SurfaceRow? Row { get; }
        public float Arc { get; private set; }
        public float Altitude { get; private set; }
        public int Heading { get; private set; }
        public bool IsGone { get; private set; }
        public bool IsLeaving => leaving;
        public bool IsFlying => doing == Doing.Flying;
        public bool IsSwimming => !IsFlying && ground.IsWater(Arc);
        public IReadOnlyList<CritterChick> Young => young;

        public float Visibility => Kind.Flies ? Mathf.Clamp01((Ceiling - Altitude) / FadeBelowCeiling) : shown;
        public float Height => Kind.Flies ? Altitude : (Row.HasValue ? (shown - 1f) * BurrowDepth : 0f) + Hop;
        public float Lean => doing == Doing.Strolling && !IsSwimming ? Kind.Waddle * Mathf.Sin(Steps * Mathf.PI) : 0f;

        float Steps => travelled / Kind.Stride;
        float Hop => doing == Doing.Strolling && !IsSwimming ? Kind.Hop * Mathf.Abs(Mathf.Sin(Steps * Mathf.PI)) : 0f;

        public CritterPose Pose
        {
            get
            {
                if (IsFlying)
                    return Mathf.Repeat(flown * FlapsPerSecond, 1f) < 0.5f ? CritterPose.WingsUp : CritterPose.WingsDown;
                if (IsSwimming)
                    return headDown ? CritterPose.HeadDown : CritterPose.Stand;
                if (doing == Doing.Strolling)
                    return Kind.Hop > 0f
                        ? Hop > Kind.Hop * 0.35f ? CritterPose.StepOne : CritterPose.StepTwo
                        : Mathf.Repeat(Steps, 2f) < 1f ? CritterPose.StepOne : CritterPose.StepTwo;
                return headDown ? CritterPose.HeadDown : CritterPose.Stand;
            }
        }

        public void Leave()
        {
            if (leaving)
                return;
            leaving = true;
            if (Kind.Flies)
                FlyOff();
            else
                Stroll(FarewellSeconds);
        }

        public void Tick(float seconds)
        {
            if (IsGone)
                return;
            shown = Mathf.MoveTowards(shown, leaving && left <= BurrowSeconds ? 0f : 1f, seconds / BurrowSeconds);
            left -= seconds;
            if (doing == Doing.Flying)
                Fly(seconds);
            else if (!leaving && !ground.Suits(Kind, Row, Arc))
                Leave();
            else if (doing == Doing.Strolling)
                Walk(seconds);
            if (!IsGone && left <= 0f)
                DoNext();
            foreach (var chick in young)
                chick.Follow(seconds);
        }

        void DoNext()
        {
            if (leaving)
                IsGone = true;
            else if (doing != Doing.Resting)
                Rest();
            else if (!Kind.Flies || random.NextDouble() >= FlightChance || !FlyElsewhere())
                StrollAnywhere();
            else
                headDown = false;
        }

        void Rest()
        {
            doing = Doing.Resting;
            headDown = random.Next(5) < 2;
            left = Between(0.8f, 3.5f);
        }

        void StrollAnywhere()
        {
            if (random.Next(3) == 0)
                Heading = -Heading;
            Stroll(Between(1.5f, 6f));
        }

        void Stroll(float seconds)
        {
            doing = Doing.Strolling;
            headDown = false;
            left = seconds;
        }

        void Walk(float seconds)
        {
            float step = Kind.Speed * (leaving ? LeavingHaste : 1f) * seconds;
            float next = ArcRange.Wrap(Arc + Heading * step, ground.Circumference);
            if (ground.Suits(Kind, Row, next))
            {
                Arc = next;
                travelled += step;
                return;
            }
            if (leaving)
            {
                left = Mathf.Min(left, BurrowSeconds);
                return;
            }
            Heading = -Heading;
            Rest();
        }

        void FlyIn()
        {
            float distance = Between(2f, 3.5f);
            TakeOff(distance, Ceiling, 0f, 0f);
            flightFrom = ArcRange.Wrap(Arc - Heading * distance, ground.Circumference);
            Fly(0f);
        }

        void FlyOff() => TakeOff(Between(2.5f, 4f), Altitude, Ceiling, 0f);

        bool FlyElsewhere()
        {
            for (int i = 0; i < FlightTries; i++)
            {
                int side = random.Next(2) == 0 ? 1 : -1;
                float distance = Between(0.8f, 4f);
                if (!ground.Suits(Kind, Row, ArcRange.Wrap(Arc + side * distance, ground.Circumference)))
                    continue;
                Heading = side;
                TakeOff(distance, 0f, 0f, Between(0.5f, 1f));
                return true;
            }
            return false;
        }

        void TakeOff(float distance, float from, float to, float height)
        {
            doing = Doing.Flying;
            flightFrom = Arc;
            flightLength = distance;
            flightSeconds = left = distance / FlightSpeed;
            flown = 0f;
            takeoff = from;
            landing = to;
            arch = height;
        }

        void Fly(float seconds)
        {
            flown += seconds;
            float progress = Mathf.Clamp01(flown / flightSeconds);
            Arc = ArcRange.Wrap(flightFrom + Heading * flightLength * progress, ground.Circumference);
            Altitude = Mathf.SmoothStep(takeoff, landing, progress) + arch * Mathf.Sin(progress * Mathf.PI);
        }

        float Between(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
    }
}
