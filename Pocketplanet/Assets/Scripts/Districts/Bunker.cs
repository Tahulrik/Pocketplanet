using System;
using System.Collections.Generic;
using Buildings;

internal sealed partial class Bunker : BuriedBuilding
{
    const int MaxLevel = 2;
    internal const int Price = 2;
    public override int ActionState => PlanetDistricts.Current is not { } city ? 0 : HashCode.Combine(Standing, Health < MaxHealth,
        Bunks, Stores, city.Emergency.Active, HashCode.Combine(city.Entrances.HasEntrance(this), city.Network.Shelters.Count, city.Network.Passages.Count, Level, CanGrow));
    protected override float BuildSeconds => WorkTimes.Bunker;
    internal int Bunks { get; private set; }
    internal int Stores { get; private set; }
    /// <summary>The beds in the room itself. The others are on the floors below.</summary>
    internal int RoomBeds => LevelRules.At(BuriedRules.Beds, 1) + 2 * Bunks;
    internal int Capacity => LevelRules.At(BuriedRules.Beds, Level) + 2 * Bunks;
    internal override string NextBenefit => $"{LevelRules.At(BuriedRules.Beds, Level + 1) - LevelRules.At(BuriedRules.Beds, Level)} more beds on a new floor";
    internal bool HasRoom => Standing && Beds.Count < Capacity;
    internal readonly List<SeekShelter> Beds = new();

    internal bool CanImprove(bool storage) => Standing && (storage ? Stores : Bunks) < MaxLevel;

    internal bool Improve(bool storage)
    {
        if (!CanImprove(storage))
            return false;
        if (storage) Stores++;
        else Bunks++;
        return true;
    }

    protected override void LoseFurnishings() => Stores = Bunks = 0;
}
