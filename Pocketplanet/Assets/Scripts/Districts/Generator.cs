using System;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Powers the buildings around it for a while when the city has lost its power plant.</summary>
internal sealed partial class Generator : BuriedBuilding, ICoversBuildings
{
    internal const int Price = 2;

    protected override float BuildSeconds => WorkTimes.Generator;
    public override int ActionState => HashCode.Combine(Standing, Health < MaxHealth, Level, CanGrow);
    internal float Fuel { get; private set; } = LevelRules.At(BuriedRules.Fuel, 1);
    /// <summary>How many seconds its full tanks last.</summary>
    internal float Tank => LevelRules.At(BuriedRules.Fuel, Level);
    internal bool CanSupply => Standing && Fuel > 0;

    internal override string NextBenefit => $"Fuel for {LevelRules.At(BuriedRules.Fuel, Level + 1):0} seconds\nReaches further";

    internal ArcRange Around(float arc, float circumference) => Around(Level, arc, circumference);
    internal ArcRange? NextReach(float arc) => Around(Level + 1, arc, Citizens.Reach.Frame.Circumference);

    static ArcRange Around(int level, float arc, float circumference) =>
        ArcRange.Centered(arc, LevelRules.At(BuriedRules.GeneratorReach, level) * 2, circumference);

    string ICoversBuildings.Cover => "Backup power";
    bool ICoversBuildings.Covers(Building building) => BuildingNeeds.UsesUtilities(building);
    ArcRange IHasRange.ReachedFrom(float arc) => Around(arc, Citizens.Reach.Frame.Circumference);

    internal void AddFuel(float seconds)
    {
        if (Standing)
            Fuel = Mathf.Clamp(Fuel + seconds, 0, Tank);
    }

    protected override void LoseFurnishings() => Fuel = Tank;
}
