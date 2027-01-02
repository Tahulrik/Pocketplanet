using System;
using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    /// <summary>Lets the planet turn on after a quick swipe to the side, slower and slower until it rests or is stopped.</summary>
    public sealed class SpinGlide
    {
        const float Window = .1f;
        const float QuickSwipe = .8f;
        const float SlowDownSeconds = .8f;
        const float Fastest = 240f;
        const float AtRest = 1.5f;

        readonly Queue<(float degrees, float across, float along, float seconds)> recent = new();
        float speed;

        public bool Moving => speed != 0f;

        /// <summary>Notes one frame of a drag. <paramref name="across"/> and <paramref name="along"/> are shares of the screen's width.</summary>
        public void Track(float degrees, float across, float along, float seconds)
        {
            recent.Enqueue((degrees, across, along, seconds));
            while (Total(step => step.seconds) - recent.Peek().seconds >= Window)
                recent.Dequeue();
        }

        /// <summary>Lets go. Only a drag that was still quick, and more sideways than up or down, keeps turning.</summary>
        public void Release()
        {
            float seconds = Total(step => step.seconds);
            float across = Math.Abs(Total(step => step.across));
            bool sideways = across > Math.Abs(Total(step => step.along));
            speed = seconds > 0f && sideways && across / seconds > QuickSwipe
                ? Math.Clamp(Total(step => step.degrees) / seconds, -Fastest, Fastest) : 0f;
            recent.Clear();
        }

        /// <summary>The degrees to turn in the next moment.</summary>
        public float Advance(float seconds)
        {
            float left = speed * MathF.Exp(-seconds / SlowDownSeconds);
            float turned = (speed - left) * SlowDownSeconds;
            speed = Math.Abs(left) < AtRest ? 0f : left;
            return turned;
        }

        public void Stop()
        {
            speed = 0f;
            recent.Clear();
        }

        float Total(Func<(float degrees, float across, float along, float seconds), float> part)
        {
            float sum = 0f;
            foreach (var step in recent)
                sum += part(step);
            return sum;
        }
    }
}
