using System;
using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    /// <summary>Which continents are joined by some way to travel, also when it takes several rides.</summary>
    public sealed class LandGroups
    {
        readonly Func<float, int> landAt;
        readonly Dictionary<int, int> joined = new Dictionary<int, int>();

        public LandGroups(Func<float, int> landAt) => this.landAt = landAt;

        public bool Connected(float from, float to) => GroupOf(landAt(from)) == GroupOf(landAt(to));

        public void Rebuild(IReadOnlyList<TransitNetwork> networks)
        {
            joined.Clear();
            for (int i = 0; i < networks.Count; i++)
                for (int j = 1; j < networks[i].Stops.Count; j++)
                    Join(landAt(networks[i].Stops[0].Street), landAt(networks[i].Stops[j].Street));
        }

        void Join(int a, int b)
        {
            var first = GroupOf(a);
            var second = GroupOf(b);
            if (first != second)
                joined[second] = first;
        }

        int GroupOf(int place)
        {
            while (joined.TryGetValue(place, out var parent))
                place = parent;
            return place;
        }
    }
}
