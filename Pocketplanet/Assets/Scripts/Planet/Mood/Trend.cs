using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    public enum TrendDirection { Falling, Steady, Rising }

    /// <summary>Tells whether a value went up or down over the last seconds. Changes below the threshold don't count.</summary>
    public sealed class Trend
    {
        readonly Queue<(float Time, float Value)> samples = new Queue<(float, float)>();
        readonly float seconds;
        readonly float threshold;

        public Trend(float seconds, float threshold)
        {
            this.seconds = seconds;
            this.threshold = threshold;
        }

        public TrendDirection Direction { get; private set; } = TrendDirection.Steady;

        public void Add(float time, float value)
        {
            samples.Enqueue((time, value));
            while (samples.Peek().Time < time - seconds)
                samples.Dequeue();
            float change = value - samples.Peek().Value;
            Direction = change >= threshold ? TrendDirection.Rising
                : change <= -threshold ? TrendDirection.Falling
                : TrendDirection.Steady;
        }
    }
}
