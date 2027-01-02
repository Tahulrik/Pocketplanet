using System.Collections.Generic;

namespace PocketPlanet.Planet
{
    public class TransitStop
    {
        internal readonly List<TransitTrip> Waiting = new List<TransitTrip>();

        internal TransitStop(float arc, float street, int places)
        {
            Arc = arc;
            Street = street;
            Room = new WaitingRoom(places);
        }

        /// <summary>The place along the line.</summary>
        public float Arc { get; }
        /// <summary>Where on the planet people come and go.</summary>
        public float Street { get; }
        /// <summary>Holds everyone on the way in or waiting, until they board.</summary>
        public WaitingRoom Room { get; }
        public IReadOnlyList<TransitTrip> Queue => Waiting;
        /// <summary>How long it takes from the street to the platform, or back.</summary>
        public float StairSeconds { get; set; }
    }
}
