using System;

namespace PocketPlanet.Planet
{
    /// <summary>Keeps a drag on its own side of the surface. Between the street and the ground below it takes a firm pull to get through.</summary>
    public sealed class SurfaceStop
    {
        /// <summary>The highest the view rests while it shows the underground.</summary>
        public const float Ceiling = -.6f;
        /// <summary>How far a pull draws the view towards the other side before it breaks through.</summary>
        public const float Give = .3f;
        /// <summary>How much of the view's height a pull takes to break through.</summary>
        public const float BreakShare = .25f;

        const float AtSurface = .02f;
        const float DeadZone = .06f;
        const float SidewaysStretch = .3f;
        int side;
        bool arrived;
        float pulled;
        float needed = 1f;
        float upwards;
        float sideways;

        /// <summary>How far the pull draws the view from where it rests: every step less far than the one before.</summary>
        public float Stretch
        {
            get
            {
                float left = 1f - Math.Min(Math.Abs(pulled) / needed, 1f);
                return Math.Sign(pulled) * Give * (1f - left * left);
            }
        }

        /// <summary>Whether the last step of the drag came through to the other side.</summary>
        public bool BrokeThrough { get; private set; }

        public void BeginDrag()
        {
            side = 0;
            arrived = false;
            pulled = upwards = sideways = 0f;
        }

        /// <summary>The height the view rests at after a step of the drag, in a view this tall.</summary>
        public float Move(float from, float rise, float slide, float viewHeight)
        {
            needed = viewHeight * BreakShare;
            BrokeThrough = false;
            if (arrived)
                return from;
            if (pulled != 0f)
                return Pull(from, rise);
            if (side == 0)
                side = Math.Abs(from) > AtSurface ? Math.Sign(from) : ChosenSide(rise, slide);
            if (side > 0)
                return Math.Max(from + rise, 0f);
            if (side == 0)
                return from;
            return from > -AtSurface ? Pull(from, rise) : MoveBelow(from, rise);
        }

        float MoveBelow(float from, float rise)
        {
            float top = Math.Max(Ceiling, from);
            return from + rise <= top ? from + rise : Pull(top, from + rise - top);
        }

        float Pull(float rest, float rise)
        {
            bool fromStreet = rest > -AtSurface;
            pulled += rise;
            if (fromStreet ? pulled >= 0f : pulled <= 0f)
                return LetGo(rest, fromStreet);
            if (Math.Abs(pulled) < needed)
                return rest;
            pulled = 0f;
            BrokeThrough = true;
            side = fromStreet ? -1 : 1;
            arrived = !fromStreet;
            return fromStreet ? Ceiling : 0f;
        }

        // Pulled back to where it began: from the street the drag may choose again, below the ground it goes on down.
        float LetGo(float rest, bool fromStreet)
        {
            float beyond = pulled;
            pulled = 0f;
            if (!fromStreet)
                return rest + beyond;
            side = 0;
            upwards = sideways = 0f;
            return rest;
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
