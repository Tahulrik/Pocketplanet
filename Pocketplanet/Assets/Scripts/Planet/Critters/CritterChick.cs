using UnityEngine;

namespace PocketPlanet.Planet
{
    // Keeps its own place in the line behind its parent, and hurries after when that gets away.
    public sealed class CritterChick
    {
        const float Gap = 0.09f;
        const float CatchUp = 1.5f;
        const float CatchUpWhenLeaving = 3f;
        const float Stride = 0.03f;

        readonly Critter parent;
        readonly int place;
        readonly float circumference;
        float travelled;

        internal CritterChick(Critter parent, int place, float circumference)
        {
            this.parent = parent;
            this.place = place;
            this.circumference = circumference;
            Heading = parent.Heading;
            Arc = ArcRange.Wrap(parent.Arc - Heading * Gap * place, circumference);
        }

        public float Arc { get; private set; }
        public int Heading { get; private set; }
        public CritterPose Pose => travelled == 0f ? CritterPose.Stand
            : Mathf.Repeat(travelled / Stride, 2f) < 1f ? CritterPose.StepOne : CritterPose.StepTwo;

        internal void Follow(float seconds)
        {
            float offset = ArcRange.SignedDelta(Arc, parent.Arc, circumference);
            float fastest = parent.Kind.Speed * (parent.IsLeaving ? CatchUpWhenLeaving : CatchUp) * seconds;
            float step = Mathf.Min(Mathf.Abs(offset) - Gap * place, fastest);
            if (step <= 0f)
            {
                travelled = 0f;
                return;
            }
            Heading = offset < 0f ? -1 : 1;
            Arc = ArcRange.Wrap(Arc + Heading * step, circumference);
            travelled += step;
        }
    }
}
