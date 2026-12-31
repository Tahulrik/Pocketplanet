namespace PocketPlanet.Planet
{
    public readonly struct PlacementResult
    {
        public PlacementResult(PlacementReason reason, SurfaceRow row, ArcRange range, bool deepFoundation = false,
            bool onMountain = false)
        {
            OnMountain = onMountain;
            DeepFoundation = deepFoundation;
            Reason = reason;
            Row = row;
            Range = range;
        }

        public PlacementReason Reason { get; }
        public SurfaceRow Row { get; }
        public ArcRange Range { get; }
        public bool IsValid => Reason == PlacementReason.None;
        public bool DeepFoundation { get; }
        public bool OnMountain { get; }
    }
}
