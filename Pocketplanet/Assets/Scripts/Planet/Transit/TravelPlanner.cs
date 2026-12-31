using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    /// <summary>Whether to walk or ride, and where to get on and off. A way may use several networks in turn.</summary>
    public class TravelPlanner
    {
        struct Node
        {
            public TransitNetwork Network;
            public TransitStop Stop;
            public TransitStop Exit;
            public float Seconds;
            public bool Settled;
        }

        readonly LandMap land;
        readonly IReadOnlyList<TransitNetwork> networks;
        Node[] nodes = new Node[8];
        int count;

        public TravelPlanner(LandMap land, params TransitNetwork[] networks) : this(land, (IReadOnlyList<TransitNetwork>)networks) { }

        public TravelPlanner(LandMap land, IReadOnlyList<TransitNetwork> networks)
        {
            this.land = land;
            this.networks = networks;
        }

        public TravelPlan Plan(float from, float to, float unitsPerSecond, bool mayRide)
        {
            var best = TravelPlan.Walk(land.Walk(from, to) / unitsPerSecond);
            if (!mayRide)
                return best;
            CollectStops(to, unitsPerSecond);
            SettleStops(unitsPerSecond);
            for (int i = 0; i < count; i++)
            {
                var node = nodes[i];
                if (node.Exit == null)
                    continue;
                var seconds = land.Walk(from, node.Stop.Street) / unitsPerSecond + node.Seconds;
                if (seconds < best.Seconds)
                    best = TravelPlan.Ride(node.Network, node.Stop, node.Exit, seconds);
            }
            return best;
        }

        // Every stop starts with the walk from there to the goal.
        void CollectStops(float to, float unitsPerSecond)
        {
            count = 0;
            for (int i = 0; i < networks.Count; i++)
                for (int j = 0; j < networks[i].Stops.Count; j++)
                {
                    if (count == nodes.Length)
                        System.Array.Resize(ref nodes, count * 2);
                    var stop = networks[i].Stops[j];
                    nodes[count++] = new Node
                    {
                        Network = networks[i], Stop = stop, Seconds = land.Walk(stop.Street, to) / unitsPerSecond
                    };
                }
        }

        // Shortest paths, worked out backwards from the goal.
        void SettleStops(float unitsPerSecond)
        {
            for (var nearest = Nearest(); nearest >= 0; nearest = Nearest())
            {
                nodes[nearest].Settled = true;
                for (int i = 0; i < count; i++)
                    if (!nodes[i].Settled)
                        Improve(ref nodes[i], nodes[nearest], unitsPerSecond);
            }
        }

        void Improve(ref Node node, Node next, float unitsPerSecond)
        {
            var rides = node.Network == next.Network;
            var way = rides
                ? node.Network.TripSeconds(node.Stop, next.Stop)
                : land.Walk(node.Stop.Street, next.Stop.Street) / unitsPerSecond;
            if (way + next.Seconds >= node.Seconds)
                return;
            node.Seconds = way + next.Seconds;
            node.Exit = rides ? next.Stop : null;
        }

        int Nearest()
        {
            var nearest = -1;
            for (int i = 0; i < count; i++)
                if (!nodes[i].Settled && !float.IsPositiveInfinity(nodes[i].Seconds)
                    && (nearest < 0 || nodes[i].Seconds < nodes[nearest].Seconds))
                    nearest = i;
            return nearest;
        }
    }
}
