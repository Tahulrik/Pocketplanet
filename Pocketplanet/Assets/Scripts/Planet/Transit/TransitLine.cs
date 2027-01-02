using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    /// <summary>The stops around the planet and which way the tunnels between them run.</summary>
    class TransitLine
    {
        const float MinimumSpacing = 0.1f;

        readonly List<TransitStop> stops = new List<TransitStop>();

        public TransitLine(float circumference) => Circumference = circumference;

        public float Circumference { get; }
        public IReadOnlyList<TransitStop> Stops => stops;
        public bool IsOpen => stops.Count >= 2;
        public bool IsLoop => stops.Count >= 3;

        public bool Contains(TransitStop stop) => stop != null && stops.Contains(stop);

        /// <summary>Null when another stop is already there: trains couldn't tell them apart.</summary>
        public TransitStop Add(float arc, float? street, int places)
        {
            foreach (var other in stops)
                if (ArcRange.Distance(other.Arc, arc, Circumference) < MinimumSpacing)
                    return null;
            var stop = new TransitStop(ArcRange.Wrap(arc, Circumference), street ?? ArcRange.Wrap(arc, Circumference), places);
            var index = stops.FindIndex(s => s.Arc > stop.Arc);
            stops.Insert(index < 0 ? stops.Count : index, stop);
            return stop;
        }

        public bool Remove(TransitStop stop) => stops.Remove(stop);

        public float Ahead(float from, float to, int direction) =>
            ArcRange.Wrap((to - from) * direction, Circumference);

        public int DirectionTo(TransitStop from, TransitStop to)
        {
            // Measured from the lower arc, so stops exactly opposite each other still share one tunnel.
            var forwards = from.Arc <= to.Arc;
            var delta = forwards
                ? ArcRange.SignedDelta(from.Arc, to.Arc, Circumference)
                : -ArcRange.SignedDelta(to.Arc, from.Arc, Circumference);
            return delta >= 0f ? 1 : -1;
        }

        public TransitStop Other(TransitStop stop) => stops[0] == stop ? stops[1] : stops[0];

        public int StopsBetween(TransitStop from, TransitStop to)
        {
            var direction = DirectionTo(from, to);
            var whole = Ahead(from.Arc, to.Arc, direction);
            var count = 0;
            foreach (var stop in stops)
                if (stop != from && stop != to && Ahead(from.Arc, stop.Arc, direction) < whole)
                    count++;
            return count;
        }
    }
}
