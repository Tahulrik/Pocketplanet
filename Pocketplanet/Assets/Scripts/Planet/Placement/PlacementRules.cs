namespace PocketPlanet.Planet
{
    public enum PlacementRuleKind
    {
        LandOnly,
        Coastal,
        Spanning,
        Mountain,
        MountainOrBeach,
        Beach,
        MountainBeachOrGrassland
    }

    public static class PlacementRules
    {
        public static IPlacementRule Create(PlacementRuleKind kind)
        {
            switch (kind)
            {
                case PlacementRuleKind.Coastal: return new CoastalRule();
                default: return new LandOnlyRule();
            }
        }
    }
}
