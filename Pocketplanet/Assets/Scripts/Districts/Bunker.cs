using System;
using System.Collections.Generic;
using Buildings;

internal sealed partial class Bunker : BuriedBuilding
{
    const int MaxLevel = 2;
    internal const int Price = 2;
    public override int ActionState => PlanetDistricts.Current is not { } city ? 0 : HashCode.Combine(Standing, Health < MaxHealth,
        Bunks, Stores, city.Emergency.Active, HashCode.Combine(city.Entrances.HasEntrance(this), city.Network.Shelters.Count, city.Network.Passages.Count));
    protected override float BuildSeconds => WorkTimes.Bunker;
    internal int Bunks { get; private set; }
    internal int Stores { get; private set; }
    internal int Capacity => 4 + 2 * Bunks;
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
