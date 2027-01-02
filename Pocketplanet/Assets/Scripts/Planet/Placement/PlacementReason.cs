namespace PocketPlanet.Planet
{
    public enum PlacementReason
    {
        None,
        Water,
        BiomeNotBuildable,
        MissingBiomeTag,
        ForbiddenBiomeTag,
        Occupied,
        RuleViolation,
        RowNotAllowed,
        NoMountain,
        NoMountainOrBeach,
        NoBeach,
        NoSea,
        AlreadyBridged,
        NoResortGround,
        NoSnow,
        NoCountryside,
        BridgeAtHarbor,
        HarborAtLanding,
        BridgeNeedsFront,
        NoDesertMountain
    }
}
