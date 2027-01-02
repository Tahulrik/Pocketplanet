namespace PocketPlanet.Planet
{
    // A place at a station, usually a habitation wing, kept for one spaceplane until it is back home.
    public sealed class Berth
    {
        internal Berth(int dock) => Dock = dock;

        public int Dock { get; }
        public bool Lost { get; private set; }
        public int Visitors { get; set; }

        internal void Lose() => Lost = true;
    }
}
