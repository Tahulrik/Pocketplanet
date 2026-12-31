using System;

namespace PocketPlanet.Planet
{
    /// <summary>Keeps one drag on its own side of the surface, so the way out of the ground always stops at the street.</summary>
    public sealed class SurfaceStop
    {
        const float AtSurface = .02f;
        const float DeadZone = .06f;
        const float SidewaysStretch = .3f;
        int side;
        float upwards;
        float sideways;

        public void BeginDrag()
        {
            side = 0;
            upwards = sideways = 0f;
        }

        /// <summary>The height after a step of the drag. At the street it only leaves once the drag is clearly up or down.</summary>
        public float Move(float from, float rise, float slide)
        {
            if (side == 0)
                side = Math.Abs(from) > AtSurface ? Math.Sign(from) : ChosenSide(rise, slide);
            return side < 0 ? Math.Min(from + rise, 0f) : side > 0 ? Math.Max(from + rise, 0f) : from;
        }

        // Judged over short stretches, so a long sideways drag can still turn up or down.
        int ChosenSide(float rise, float slide)
        {
            upwards += rise;
            sideways += Math.Abs(slide);
            if (Math.Abs(upwards) > DeadZone && Math.Abs(upwards) > sideways)
                return Math.Sign(upwards);
            if (sideways > SidewaysStretch)
                upwards = sideways = 0f;
            return 0;
        }
    }
}
