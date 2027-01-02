using System;

namespace PocketPlanet.Planet
{
    [Serializable]
    public class TransitSettings
    {
        public float Speed = 6f;
        public float StopSeconds = 6f;
        public float StairSeconds = 1.6f;
        public int Trains = 2;
        public int Carriages = 2;
        public int WindowsPerCarriage = 3;

        public int LoadsPerWaitingRoom = 2;

        public int Windows => Carriages * WindowsPerCarriage;
        public int WaitingPlaces => LoadsPerWaitingRoom * Windows;
    }
}
