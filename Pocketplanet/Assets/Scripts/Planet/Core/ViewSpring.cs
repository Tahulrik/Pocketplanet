using System;

namespace PocketPlanet.Planet
{
    /// <summary>How far the view is drawn from where it rests. It follows a pull and springs back once that is over.</summary>
    public sealed class ViewSpring
    {
        const float Sharpness = 12f;
        const float AtRest = .001f;

        public float Offset { get; private set; }

        public void Step(float wanted, float seconds)
        {
            Offset = wanted + (Offset - wanted) * MathF.Exp(-Sharpness * seconds);
            if (wanted == 0f && Math.Abs(Offset) < AtRest)
                Offset = 0f;
        }

        /// <summary>The resting place jumps this far; the view stays where it is and comes after it.</summary>
        public void RestMoved(float by) => Offset -= by;

        public void Clear() => Offset = 0f;
    }
}
