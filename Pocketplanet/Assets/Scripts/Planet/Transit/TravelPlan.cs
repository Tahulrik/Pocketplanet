namespace PocketPlanet.Planet
{
    /// <summary>How long the whole way takes, and the first ride on it. Further rides are planned after getting off.</summary>
    public readonly struct TravelPlan
    {
        TravelPlan(float seconds, TransitNetwork network, TransitStop board, TransitStop exit)
        {
            Seconds = seconds;
            Network = network;
            Board = board;
            Exit = exit;
        }

        public float Seconds { get; }
        public TransitNetwork Network { get; }
        public TransitStop Board { get; }
        public TransitStop Exit { get; }
        public bool Rides => Board != null;
        public bool Possible => !float.IsPositiveInfinity(Seconds);

        public static TravelPlan Walk(float seconds) => new TravelPlan(seconds, null, null, null);
        public static TravelPlan Ride(TransitNetwork network, TransitStop board, TransitStop exit, float seconds) =>
            new TravelPlan(seconds, network, board, exit);
    }
}
