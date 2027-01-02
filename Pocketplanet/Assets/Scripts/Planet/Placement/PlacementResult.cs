namespace PocketPlanet.Planet
{
    public readonly struct PlacementResult
    {
        public PlacementResult(PlacementReason reason, SurfaceRow row, ArcRange range, bool deepFoundation = false,
            bool onMountain = false, bool overlaps = false)
        {
            Overlaps = overlaps;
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
        // Shares its ground with what stands there, and takes none of it.
        public bool Overlaps { get; }
    }
}
