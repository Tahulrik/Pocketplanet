using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    public sealed partial class StationPlan
    {
        /// <summary>The docks in use: those that are there in order of arrival, then those a rocket is bringing something to.</summary>
        public List<int> TakenDocks()
        {
            var docks = new List<int>();
            for (int dock = 0; dock < Places; dock++)
                if (stages[dock] is Stage.Docked or Stage.OnTheWay)
                    docks.Add(dock);
            docks.Sort((a, b) => Order(a).CompareTo(Order(b)));
            return docks;
        }

        int Order(int dock) => IsDocked(dock) ? arrivals[dock] : int.MaxValue - Places + dock;

        public void Restore(int dock, StationPart part)
        {
            parts[dock] = part;
            stages[dock] = Stage.Docked;
            arrivals[dock] = ++arrived;
        }
    }
}
